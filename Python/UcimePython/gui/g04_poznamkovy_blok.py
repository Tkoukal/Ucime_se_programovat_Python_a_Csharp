"""
G04 – Poznámkový blok. Menu s klávesovými zkratkami, Text se scrollbarem, dialogy pro otevření/uložení,
hlídání neuložených změn (hvězdička v titulku) a dotaz při zavírání.
"""
import tkinter as tk
from pathlib import Path
from tkinter import filedialog, messagebox, ttk

try:
    from gui.zaklad import spust_samostatne
except ModuleNotFoundError:
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import spust_samostatne

TYPY = [("Textové soubory", "*.txt"), ("Python", "*.py"), ("Všechny soubory", "*.*")]


class Okno(tk.Toplevel):
    def __init__(self, rodic):
        super().__init__(rodic)
        self.geometry("700x480")
        self.soubor: Path | None = None

        self._vytvor_menu()
        ramec = ttk.Frame(self)
        ramec.pack(fill="both", expand=True)
        self.text = tk.Text(ramec, wrap="word", undo=True, font=("Consolas", 11))
        posuvnik = ttk.Scrollbar(ramec, command=self.text.yview)
        self.text.configure(yscrollcommand=posuvnik.set)
        posuvnik.pack(side="right", fill="y")
        self.text.pack(side="left", fill="both", expand=True)

        self.stav = ttk.Label(self, text="", anchor="w", relief="sunken", padding=(6, 2))
        self.stav.pack(fill="x")

        self.text.bind("<<Modified>>", self._zmena)
        self.text.bind("<KeyRelease>", self._aktualizuj_stav)
        self.text.bind("<ButtonRelease>", self._aktualizuj_stav)
        self.protocol("WM_DELETE_WINDOW", self.konec)
        self._aktualizuj_titulek()
        self._aktualizuj_stav()

    def _vytvor_menu(self):
        menu = tk.Menu(self)
        soubor = tk.Menu(menu, tearoff=False)
        soubor.add_command(label="Nový", accelerator="Ctrl+N", command=self.novy)
        soubor.add_command(label="Otevřít…", accelerator="Ctrl+O", command=self.otevri)
        soubor.add_command(label="Uložit", accelerator="Ctrl+S", command=self.uloz)
        soubor.add_command(label="Uložit jako…", command=self.uloz_jako)
        soubor.add_separator()
        soubor.add_command(label="Konec", command=self.konec)
        menu.add_cascade(label="Soubor", menu=soubor)

        upravy = tk.Menu(menu, tearoff=False)
        upravy.add_command(label="Zpět", accelerator="Ctrl+Z", command=lambda: self.text.event_generate("<<Undo>>"))
        upravy.add_separator()
        upravy.add_command(label="Vyjmout", accelerator="Ctrl+X", command=lambda: self.text.event_generate("<<Cut>>"))
        upravy.add_command(label="Kopírovat", accelerator="Ctrl+C", command=lambda: self.text.event_generate("<<Copy>>"))
        upravy.add_command(label="Vložit", accelerator="Ctrl+V", command=lambda: self.text.event_generate("<<Paste>>"))
        upravy.add_command(label="Vybrat vše", accelerator="Ctrl+A", command=lambda: self.text.tag_add("sel", "1.0", "end"))
        menu.add_cascade(label="Úpravy", menu=upravy)

        self.zalamovat = tk.BooleanVar(value=True)
        zobrazeni = tk.Menu(menu, tearoff=False)
        zobrazeni.add_checkbutton(label="Zalamovat řádky", variable=self.zalamovat,
                                  command=lambda: self.text.config(wrap="word" if self.zalamovat.get() else "none"))
        menu.add_cascade(label="Zobrazení", menu=zobrazeni)
        self.config(menu=menu)

        self.bind("<Control-n>", lambda e: self.novy())
        self.bind("<Control-o>", lambda e: self.otevri())
        self.bind("<Control-s>", lambda e: self.uloz())

    # --- stav ----------------------------------------------------------------
    @property
    def zmeneno(self) -> bool:
        return bool(self.text.edit_modified())

    def _zmena(self, _=None):
        self._aktualizuj_titulek()

    def _aktualizuj_titulek(self):
        nazev = self.soubor.name if self.soubor else "Bez názvu"
        self.title(f"{'*' if self.zmeneno else ''}{nazev} – G04 Poznámkový blok")

    def _aktualizuj_stav(self, _=None):
        radek, sloupec = self.text.index("insert").split(".")
        obsah = self.text.get("1.0", "end-1c")
        self.stav.config(text=f"Řádek {radek}, sloupec {int(sloupec) + 1}    Znaků: {len(obsah)}    Slov: {len(obsah.split())}")

    def _muzu_zahodit(self) -> bool:
        if not self.zmeneno:
            return True
        odpoved = messagebox.askyesnocancel("Neuložené změny", "Uložit změny před pokračováním?", parent=self)
        if odpoved is None:
            return False                       # Storno
        return self.uloz() if odpoved else True

    # --- příkazy ---------------------------------------------------------------
    def novy(self):
        if self._muzu_zahodit():
            self.text.delete("1.0", "end")
            self.soubor = None
            self.text.edit_modified(False)
            self._aktualizuj_titulek()

    def otevri(self):
        if not self._muzu_zahodit():
            return
        cesta = filedialog.askopenfilename(parent=self, filetypes=TYPY)
        if not cesta:
            return                                 # uživatel dal Storno
        try:
            obsah = Path(cesta).read_text(encoding="utf-8")
        except UnicodeDecodeError:
            obsah = Path(cesta).read_text(encoding="cp1250")   # starší české soubory
        except OSError as ex:
            messagebox.showerror("Chyba", f"Soubor nejde otevřít:\n{ex}", parent=self)
            return
        self.text.delete("1.0", "end")
        self.text.insert("1.0", obsah)
        self.soubor = Path(cesta)
        self.text.edit_modified(False)
        self._aktualizuj_titulek()

    def uloz(self) -> bool:
        if self.soubor is None:
            return self.uloz_jako()
        try:
            self.soubor.write_text(self.text.get("1.0", "end-1c"), encoding="utf-8")
        except OSError as ex:
            messagebox.showerror("Chyba", f"Soubor nejde uložit:\n{ex}", parent=self)
            return False
        self.text.edit_modified(False)
        self._aktualizuj_titulek()
        return True

    def uloz_jako(self) -> bool:
        cesta = filedialog.asksaveasfilename(parent=self, defaultextension=".txt", filetypes=TYPY)
        if not cesta:
            return False
        self.soubor = Path(cesta)
        return self.uloz()

    def konec(self):
        if self._muzu_zahodit():
            self.destroy()


if __name__ == "__main__":
    spust_samostatne(Okno)
