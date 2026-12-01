"""
Rozcestník okenních (GUI) ukázek v tkinteru – od nejjednodušší po nejsložitější.
Spuštění: hlavní menu aplikace → 7, nebo pravým na tento soubor → Set as Startup File → F5,
nebo v terminálu ve složce projektu:  python -m gui
"""
import importlib
import sys
import tkinter as tk
from pathlib import Path
from tkinter import messagebox, ttk

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from gui.zaklad import nastav_vzhled   # noqa: E402

UKAZKY = [
    ("g01_pozdrav", "Pozdrav", 1, "Label, Entry, Button, obsluha kliknutí a klávesy Enter."),
    ("g02_kalkulacka", "Kalkulačka", 1, "Rozložení grid, tlačítka vytvořená cyklem, lambda s parametrem, logika oddělená od okna."),
    ("g03_prevodnik", "Převodník měn", 2, "Combobox, StringVar, validace vstupu. Cvičení z lekce 14 navazuje sem."),
    ("g04_poznamkovy_blok", "Poznámkový blok", 3, "Menu a klávesové zkratky, Text, dialogy Otevřít/Uložit, hlídání neuložených změn."),
    ("g05_galerie_komponent", "Galerie komponent", 3, "Která komponenta co dělá – klikni na ni a uvidíš její vlastnosti (jako okno Properties)."),
    ("g06_spravce_ukolu", "Správce úkolů", 4, "Model oddělený od okna, Treeview, JSON, filtr, kontextové menu, barvy řádků."),
    ("g07_prohlizec_dat", "Prohlížeč dat", 5, "Strom složek, CSV/XML/JSON v tabulce, řazení, filtr, načítání ve vlákně, export."),
    ("g08_cviceni_bmi", "✍ Cvičení: BMI kalkulačka", 2, "Připravené okno – doplň logiku sám (zadání je v souboru gui/g08_cviceni_bmi.py)."),
]


class Rozcestnik(tk.Tk):
    def __init__(self):
        super().__init__()
        nastav_vzhled(self)
        self.title("Učíme se Python – okenní aplikace")
        self.geometry("640x420")
        ttk.Label(self, text="Okenní aplikace v tkinteru", style="Nadpis.TLabel").pack(pady=(12, 2))
        ttk.Label(self, text="Vyber ukázku a dej Spustit (nebo dvojklik). Zdrojový kód najdeš ve složce gui.",
                  foreground="gray").pack()

        self.seznam = ttk.Treeview(self, columns=("obtiznost",), height=8, selectmode="browse")
        self.seznam.heading("#0", text="Ukázka")
        self.seznam.heading("obtiznost", text="Obtížnost")
        self.seznam.column("obtiznost", width=110, anchor="center", stretch=False)
        for modul, nazev, obtiznost, _ in UKAZKY:
            self.seznam.insert("", "end", iid=modul, text=nazev, values=("★" * obtiznost + "☆" * (5 - obtiznost),))
        self.seznam.pack(fill="both", expand=True, padx=12, pady=8)
        self.seznam.bind("<<TreeviewSelect>>", self._vyber)
        self.seznam.bind("<Double-1>", lambda e: self.spust())

        self.popis = ttk.Label(self, text="", wraplength=600, justify="left")
        self.popis.pack(fill="x", padx=12)
        dole = ttk.Frame(self)
        dole.pack(fill="x", padx=12, pady=10)
        self.soubor = ttk.Label(dole, text="", foreground="gray")
        self.soubor.pack(side="left")
        ttk.Button(dole, text="Spustit", command=self.spust).pack(side="right")
        self.seznam.selection_set(UKAZKY[0][0])
        self.seznam.focus(UKAZKY[0][0])

    def _vyber(self, _=None):
        modul = self.seznam.selection()[0]
        popis = next(p for m, _, _, p in UKAZKY if m == modul)
        self.popis.config(text=popis)
        self.soubor.config(text=f"gui/{modul}.py")

    def spust(self):
        vyber = self.seznam.selection()
        if not vyber:
            return
        try:
            modul = importlib.reload(importlib.import_module(f"gui.{vyber[0]}"))   # reload → vidíš i čerstvé úpravy
            modul.Okno(self)
        except Exception as ex:                 # noqa: BLE001 – chyba v ukázce/cvičení nesmí shodit rozcestník
            messagebox.showerror("Ukázka spadla", f"{type(ex).__name__}: {ex}", parent=self)


if __name__ == "__main__":
    Rozcestnik().mainloop()
