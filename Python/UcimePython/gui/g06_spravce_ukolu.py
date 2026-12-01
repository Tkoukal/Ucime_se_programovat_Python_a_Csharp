"""
G06 – Správce úkolů. Ukázka správné architektury: MODEL (SeznamUkolu, bez tkinteru) + OKNO.
Ukládání do JSON, validace vstupu, Treeview se sloupci, dvojklik, Delete, filtr, kontextové menu.
"""
import json
import tkinter as tk
from dataclasses import asdict, dataclass, field
from datetime import date
from pathlib import Path
from tkinter import messagebox, ttk

try:
    from gui.zaklad import spust_samostatne
except ModuleNotFoundError:
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import spust_samostatne

SOUBOR = Path.home() / "UcimePython_gui_ukoly.json"
PRIORITY = ["nízká", "střední", "vysoká"]


# ============================ MODEL – žádný tkinter ============================
@dataclass
class Ukol:
    text: str
    priorita: str = "střední"
    termin: str = ""                 # ISO datum "2026-12-24" nebo ""
    hotovo: bool = False
    id: int = 0


@dataclass
class SeznamUkolu:
    ukoly: list[Ukol] = field(default_factory=list)

    def pridej(self, text: str, priorita: str, termin: str) -> Ukol:
        text = text.strip()
        if not text:
            raise ValueError("Úkol nesmí být prázdný.")
        if priorita not in PRIORITY:
            raise ValueError("Neznámá priorita.")
        if termin:
            date.fromisoformat(termin)          # vyhodí ValueError při špatném formátu
        ukol = Ukol(text, priorita, termin, id=max((u.id for u in self.ukoly), default=0) + 1)
        self.ukoly.append(ukol)
        return ukol

    def najdi(self, id_: int) -> Ukol:
        return next(u for u in self.ukoly if u.id == id_)

    def smaz(self, id_: int) -> None:
        self.ukoly = [u for u in self.ukoly if u.id != id_]

    def serazene(self, filtr: str = "") -> list[Ukol]:
        filtr = filtr.lower()
        vybrane = [u for u in self.ukoly if filtr in u.text.lower()]
        return sorted(vybrane, key=lambda u: (u.hotovo, -PRIORITY.index(u.priorita), u.termin or "9999"))

    def uloz(self, cesta: Path) -> None:
        cesta.write_text(json.dumps([asdict(u) for u in self.ukoly], ensure_ascii=False, indent=2), encoding="utf-8")

    @classmethod
    def nacti(cls, cesta: Path) -> "SeznamUkolu":
        if not cesta.exists():
            return cls()
        return cls([Ukol(**u) for u in json.loads(cesta.read_text(encoding="utf-8"))])


# ============================ OKNO – jen zobrazuje ============================
class Okno(tk.Toplevel):
    def __init__(self, rodic):
        super().__init__(rodic)
        self.title("G06 – Správce úkolů")
        self.geometry("680x440")
        try:
            self.model = SeznamUkolu.nacti(SOUBOR)
        except (json.JSONDecodeError, TypeError):
            messagebox.showwarning("Pozor", "Soubor s úkoly je poškozený, začínám s prázdným seznamem.", parent=self)
            self.model = SeznamUkolu()

        formular = ttk.LabelFrame(self, text="Nový úkol", padding=8)
        formular.pack(fill="x", padx=8, pady=8)
        formular.columnconfigure(1, weight=1)
        self.text = tk.StringVar()
        self.priorita = tk.StringVar(value="střední")
        self.termin = tk.StringVar()
        ttk.Label(formular, text="Text:").grid(row=0, column=0, sticky="w")
        pole = ttk.Entry(formular, textvariable=self.text)
        pole.grid(row=0, column=1, columnspan=3, sticky="ew", padx=4)
        pole.bind("<Return>", lambda e: self.pridej())
        ttk.Label(formular, text="Priorita:").grid(row=1, column=0, sticky="w", pady=(6, 0))
        ttk.Combobox(formular, textvariable=self.priorita, values=PRIORITY, state="readonly", width=10).grid(
            row=1, column=1, sticky="w", padx=4, pady=(6, 0))
        ttk.Label(formular, text="Termín (RRRR-MM-DD):").grid(row=1, column=2, sticky="e", pady=(6, 0))
        ttk.Entry(formular, textvariable=self.termin, width=12).grid(row=1, column=3, sticky="w", padx=4, pady=(6, 0))
        ttk.Button(formular, text="Přidat", command=self.pridej).grid(row=0, column=4, rowspan=2, padx=(8, 0), sticky="ns")
        self.chyba = ttk.Label(formular, text="", style="Chyba.TLabel")
        self.chyba.grid(row=2, column=0, columnspan=5, sticky="w")

        horni = ttk.Frame(self)
        horni.pack(fill="x", padx=8)
        ttk.Label(horni, text="Hledat:").pack(side="left")
        self.filtr = tk.StringVar()
        self.filtr.trace_add("write", lambda *_: self.obnov())
        ttk.Entry(horni, textvariable=self.filtr, width=25).pack(side="left", padx=4)
        self.souhrn = ttk.Label(horni, text="")
        self.souhrn.pack(side="right")

        self.tabulka = ttk.Treeview(self, columns=("stav", "priorita", "termin"), selectmode="browse")
        for sloupec, nadpis, sirka in [("#0", "Úkol", 330), ("stav", "Stav", 70), ("priorita", "Priorita", 80), ("termin", "Termín", 100)]:
            self.tabulka.heading(sloupec, text=nadpis)
            self.tabulka.column(sloupec, width=sirka, stretch=(sloupec == "#0"))
        self.tabulka.tag_configure("hotovo", foreground="gray")
        self.tabulka.tag_configure("vysoka", foreground="#c0392b")
        self.tabulka.tag_configure("po_terminu", background="#fdecea")
        self.tabulka.pack(fill="both", expand=True, padx=8, pady=8)
        self.tabulka.bind("<Double-1>", lambda e: self.prepni_hotovo())
        self.tabulka.bind("<Delete>", lambda e: self.smaz())
        self.tabulka.bind("<Button-3>", self._kontextove_menu)

        self.menu = tk.Menu(self, tearoff=False)
        self.menu.add_command(label="Hotovo / nehotovo", command=self.prepni_hotovo)
        self.menu.add_command(label="Smazat", command=self.smaz)

        ttk.Label(self, text="Dvojklik = hotovo   Delete = smazat   pravé tlačítko = menu   (ukládá se automaticky)",
                  foreground="gray").pack(pady=(0, 6))
        self.obnov()

    def _vybrane_id(self) -> int | None:
        vyber = self.tabulka.selection()
        return int(vyber[0]) if vyber else None

    def _kontextove_menu(self, udalost):
        radek = self.tabulka.identify_row(udalost.y)
        if radek:
            self.tabulka.selection_set(radek)
            self.menu.tk_popup(udalost.x_root, udalost.y_root)

    def obnov(self):
        self.tabulka.delete(*self.tabulka.get_children())
        dnes = date.today().isoformat()
        for u in self.model.serazene(self.filtr.get()):
            tagy = ["hotovo"] if u.hotovo else []
            if u.priorita == "vysoká" and not u.hotovo:
                tagy.append("vysoka")
            if u.termin and u.termin < dnes and not u.hotovo:
                tagy.append("po_terminu")
            self.tabulka.insert("", "end", iid=str(u.id), text=u.text, tags=tagy,
                                values=("✔ hotovo" if u.hotovo else "", u.priorita, u.termin))
        hotovych = sum(u.hotovo for u in self.model.ukoly)
        self.souhrn.config(text=f"Hotovo {hotovych} z {len(self.model.ukoly)}")

    def _uloz(self):
        try:
            self.model.uloz(SOUBOR)
        except OSError as ex:
            messagebox.showerror("Chyba", f"Nepodařilo se uložit: {ex}", parent=self)

    def pridej(self):
        try:
            self.model.pridej(self.text.get(), self.priorita.get(), self.termin.get().strip())
        except ValueError as ex:
            self.chyba.config(text=f"⚠ {ex}" if "Invalid isoformat" not in str(ex) else "⚠ Termín zadej jako RRRR-MM-DD.")
            return
        self.chyba.config(text="")
        self.text.set("")
        self.termin.set("")
        self._uloz()
        self.obnov()

    def prepni_hotovo(self):
        if (id_ := self._vybrane_id()) is not None:
            ukol = self.model.najdi(id_)
            ukol.hotovo = not ukol.hotovo
            self._uloz()
            self.obnov()

    def smaz(self):
        id_ = self._vybrane_id()
        if id_ is not None and messagebox.askyesno("Smazat", "Opravdu smazat vybraný úkol?", parent=self):
            self.model.smaz(id_)
            self._uloz()
            self.obnov()


if __name__ == "__main__":
    spust_samostatne(Okno)
