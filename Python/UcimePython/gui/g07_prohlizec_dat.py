"""
G07 – Prohlížeč dat. Nejpokročilejší ukázka:
  - vlevo strom složek načítaný "líně" (podsložky až při rozbalení)
  - vpravo tabulka s daty z CSV / XML / JSON, řazení kliknutím na záhlaví, filtr
  - načítání ve VLÁKNĚ + fronta + after() → okno nezamrzne
  - export vyfiltrovaných dat do CSV
"""
import csv
import json
import queue
import threading
import tkinter as tk
import xml.etree.ElementTree as ET
from pathlib import Path
from tkinter import filedialog, messagebox, ttk

try:
    from gui.zaklad import KOREN_PROJEKTU, spust_samostatne
except ModuleNotFoundError:
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import KOREN_PROJEKTU, spust_samostatne

PODPOROVANE = {".csv", ".xml", ".json", ".txt"}


# ---------- načítání dat (bez tkinteru – dá se testovat) ----------
def nacti_tabulku(cesta: Path) -> tuple[list[str], list[list[str]]]:
    """Vrátí (sloupce, řádky). Podporuje CSV (; nebo ,), XML (opakované elementy) a JSON (seznam objektů)."""
    pripona = cesta.suffix.lower()
    if pripona in (".csv", ".txt"):
        text = cesta.read_text(encoding="utf-8-sig")
        oddelovac = ";" if text.count(";") >= text.count(",") else ","
        radky = [r for r in csv.reader(text.splitlines(), delimiter=oddelovac) if any(h.strip() for h in r)]
        return (radky[0], radky[1:]) if radky else ([], [])
    if pripona == ".xml":
        koren = ET.parse(cesta).getroot()
        zaznamy = list(koren)
        sloupce: list[str] = []
        for z in zaznamy:
            for klic in [f"@{a}" for a in z.attrib] + [d.tag for d in z]:
                if klic not in sloupce:
                    sloupce.append(klic)
        radky = [[(z.get(s[1:]) if s.startswith("@") else z.findtext(s)) or "" for s in sloupce] for z in zaznamy]
        return sloupce, radky
    if pripona == ".json":
        data = json.loads(cesta.read_text(encoding="utf-8"))
        if isinstance(data, dict):
            data = [data]
        sloupce = list(dict.fromkeys(k for zaznam in data for k in zaznam))
        return sloupce, [[str(z.get(s, "")) for s in sloupce] for z in data]
    raise ValueError(f"Nepodporovaný typ souboru: {pripona}")


def je_cislo(text: str) -> bool:
    try:
        float(text.replace(",", ".").replace(" ", ""))
        return True
    except ValueError:
        return False


class Okno(tk.Toplevel):
    def __init__(self, rodic):
        super().__init__(rodic)
        self.title("G07 – Prohlížeč dat")
        self.geometry("1000x580")
        self.sloupce: list[str] = []
        self.radky: list[list[str]] = []
        self.razeni: tuple[str, bool] | None = None
        self.fronta: queue.Queue = queue.Queue()
        self.cesty: dict[str, Path] = {}                  # id uzlu ve stromu → cesta na disku

        self._vytvor_menu()
        panel = ttk.PanedWindow(self, orient="horizontal")
        panel.pack(fill="both", expand=True)

        # --- strom složek vlevo ---
        levy = ttk.Frame(panel)
        panel.add(levy, weight=1)
        self.strom = ttk.Treeview(levy, show="tree")
        self.strom.pack(fill="both", expand=True)
        self.strom.bind("<<TreeviewOpen>>", self._rozbal)
        self.strom.bind("<<TreeviewSelect>>", self._vybran_soubor)
        self._pridej_uzel("", KOREN_PROJEKTU / "data", otevrit=True)
        self._pridej_uzel("", Path.home())

        # --- tabulka vpravo ---
        pravy = ttk.Frame(panel, padding=(6, 0, 0, 0))
        panel.add(pravy, weight=3)
        horni = ttk.Frame(pravy)
        horni.pack(fill="x", pady=(0, 4))
        ttk.Label(horni, text="Filtr:").pack(side="left")
        self.filtr = tk.StringVar()
        self.filtr.trace_add("write", lambda *_: self._zobraz())
        ttk.Entry(horni, textvariable=self.filtr, width=30).pack(side="left", padx=4)
        ttk.Button(horni, text="Exportovat zobrazené…", command=self.exportuj).pack(side="right")

        ramec = ttk.Frame(pravy)
        ramec.pack(fill="both", expand=True)
        self.tabulka = ttk.Treeview(ramec, show="headings")
        svisly = ttk.Scrollbar(ramec, orient="vertical", command=self.tabulka.yview)
        vodorovny = ttk.Scrollbar(ramec, orient="horizontal", command=self.tabulka.xview)
        self.tabulka.configure(yscrollcommand=svisly.set, xscrollcommand=vodorovny.set)
        self.tabulka.grid(row=0, column=0, sticky="nsew")
        svisly.grid(row=0, column=1, sticky="ns")
        vodorovny.grid(row=1, column=0, sticky="ew")
        ramec.rowconfigure(0, weight=1)
        ramec.columnconfigure(0, weight=1)

        self.stav = ttk.Label(self, text="Vyber soubor vlevo (CSV, XML, JSON) nebo Soubor → Otevřít.",
                              relief="sunken", anchor="w", padding=(6, 2))
        self.stav.pack(fill="x")
        self.prubeh = ttk.Progressbar(self, mode="indeterminate")

    def _vytvor_menu(self):
        menu = tk.Menu(self)
        soubor = tk.Menu(menu, tearoff=False)
        soubor.add_command(label="Otevřít…", accelerator="Ctrl+O", command=self.otevri_dialogem)
        soubor.add_command(label="Exportovat zobrazené…", command=self.exportuj)
        soubor.add_separator()
        soubor.add_command(label="Zavřít", command=self.destroy)
        menu.add_cascade(label="Soubor", menu=soubor)
        self.config(menu=menu)
        self.bind("<Control-o>", lambda e: self.otevri_dialogem())

    # --- strom složek (líné načítání) ---
    def _pridej_uzel(self, rodic, cesta: Path, otevrit=False):
        uzel = self.strom.insert(rodic, "end", text=("📁 " if cesta.is_dir() else "📄 ") + (cesta.name or str(cesta)),
                                 open=otevrit)
        self.cesty[uzel] = cesta
        if cesta.is_dir():
            self.strom.insert(uzel, "end", text="…")      # zástupná položka → objeví se šipka
            if otevrit:
                self._nacti_obsah(uzel)
        return uzel

    def _nacti_obsah(self, uzel):
        deti = self.strom.get_children(uzel)
        if len(deti) != 1 or self.strom.item(deti[0], "text") != "…":
            return                                           # už načteno
        self.strom.delete(deti[0])
        cesta = self.cesty[uzel]
        try:
            polozky = sorted(cesta.iterdir(), key=lambda p: (not p.is_dir(), p.name.lower()))
        except PermissionError:
            self.strom.insert(uzel, "end", text="(nepřístupné)")
            return
        for p in polozky:
            if p.name.startswith(".") or (p.is_file() and p.suffix.lower() not in PODPOROVANE):
                continue
            self._pridej_uzel(uzel, p)

    def _rozbal(self, _):
        self._nacti_obsah(self.strom.focus())

    def _vybran_soubor(self, _):
        vyber = self.strom.selection()
        if vyber:
            cesta = self.cesty.get(vyber[0])
            if cesta and cesta.is_file():
                self.nacti(cesta)

    # --- načítání ve vlákně ---
    def otevri_dialogem(self):
        cesta = filedialog.askopenfilename(parent=self, filetypes=[("Data", "*.csv *.xml *.json *.txt"), ("Vše", "*.*")])
        if cesta:
            self.nacti(Path(cesta))

    def nacti(self, cesta: Path):
        self.stav.config(text=f"Načítám {cesta.name}…")
        self.prubeh.pack(fill="x")
        self.prubeh.start(10)

        def prace():                                          # běží ve vedlejším vlákně – NESAHÁ na widgety
            try:
                self.fronta.put(("ok", cesta, nacti_tabulku(cesta)))
            except Exception as ex:                           # noqa: BLE001 – chybu předáme do GUI
                self.fronta.put(("chyba", cesta, ex))

        threading.Thread(target=prace, daemon=True).start()
        self.after(50, self._zkontroluj_frontu)

    def _zkontroluj_frontu(self):
        try:
            vysledek, cesta, data = self.fronta.get_nowait()
        except queue.Empty:
            self.after(50, self._zkontroluj_frontu)
            return
        self.prubeh.stop()
        self.prubeh.pack_forget()
        if vysledek == "chyba":
            self.stav.config(text=f"Chyba: {data}")
            messagebox.showerror("Soubor nejde načíst", f"{cesta.name}\n\n{type(data).__name__}: {data}", parent=self)
            return
        self.sloupce, self.radky = data
        self.razeni = None
        self.tabulka.configure(columns=[str(i) for i in range(len(self.sloupce))])
        for i, nazev in enumerate(self.sloupce):
            self.tabulka.heading(str(i), text=nazev, command=lambda s=i: self._serad(s))
            self.tabulka.column(str(i), width=120, anchor="e" if self.radky and je_cislo(self.radky[0][i] if i < len(self.radky[0]) else "") else "w")
        self.title(f"G07 – Prohlížeč dat – {cesta.name}")
        self._zobraz()

    # --- zobrazení, filtr, řazení, export ---
    def _viditelne(self) -> list[list[str]]:
        hledany = self.filtr.get().lower()
        radky = [r for r in self.radky if not hledany or any(hledany in str(h).lower() for h in r)]
        if self.razeni:
            sloupec, sestupne = self.razeni
            hodnoty = [r[sloupec] if sloupec < len(r) else "" for r in radky]
            ciselne = all(je_cislo(h) for h in hodnoty if h)

            def klic(r):
                h = r[sloupec] if sloupec < len(r) else ""
                return float(h.replace(",", ".").replace(" ", "")) if ciselne and h else (h.lower() if not ciselne else 0)
            radky.sort(key=klic, reverse=sestupne)
        return radky

    def _zobraz(self):
        self.tabulka.delete(*self.tabulka.get_children())
        viditelne = self._viditelne()
        for r in viditelne:
            self.tabulka.insert("", "end", values=r)
        self.stav.config(text=f"Zobrazeno {len(viditelne)} z {len(self.radky)} řádků, {len(self.sloupce)} sloupců")

    def _serad(self, sloupec: int):
        sestupne = self.razeni == (sloupec, False)
        self.razeni = (sloupec, sestupne)
        for i, nazev in enumerate(self.sloupce):
            sipka = (" ▼" if sestupne else " ▲") if i == sloupec else ""
            self.tabulka.heading(str(i), text=nazev + sipka)
        self._zobraz()

    def exportuj(self):
        if not self.sloupce:
            messagebox.showinfo("Export", "Nejdřív načti nějaká data.", parent=self)
            return
        cesta = filedialog.asksaveasfilename(parent=self, defaultextension=".csv", filetypes=[("CSV", "*.csv")])
        if not cesta:
            return
        with open(cesta, "w", encoding="utf-8-sig", newline="") as f:
            zapis = csv.writer(f, delimiter=";")
            zapis.writerow(self.sloupce)
            zapis.writerows(self._viditelne())
        self.stav.config(text=f"Exportováno do {cesta}")


if __name__ == "__main__":
    spust_samostatne(Okno)
