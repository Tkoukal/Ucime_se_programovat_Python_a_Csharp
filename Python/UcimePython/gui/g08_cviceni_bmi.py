"""
G08 – CVIČENÍ: BMI kalkulačka. Okno je připravené, doplň logiku a obsluhu tlačítka.

Úkoly (od nejlehčího):
  1) Doplň funkci spocitej_bmi: BMI = váha (kg) / výška (m) na druhou. Výška se zadává v CENTIMETRECH!
  2) Doplň funkci kategorie: < 18.5 "podváha", < 25 "norma", < 30 "nadváha", jinak "obezita".
  3) Doplň metodu Okno.vypocitej: načti hodnoty z polí, spočítej, zobraz výsledek
     a obarvi ho podle kategorie (BARVY). Špatný vstup → červená hláška, NE pád programu.
  4) Bonus: přepočítávej automaticky při psaní (StringVar + trace_add) a přidej Scale pro výšku.

Funkce 1) a 2) jsou BEZ tkinteru – vyzkoušej je v Interactive Window nebo pytestem.
Spuštění: pravým na tento soubor → Set as Startup File → F5 (pak vrať startup na main.py).
"""
import tkinter as tk
from tkinter import ttk

try:
    from gui.zaklad import spust_samostatne
except ModuleNotFoundError:
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import spust_samostatne

BARVY = {"podváha": "#2e86c1", "norma": "#1e8449", "nadváha": "#d68910", "obezita": "#c0392b"}


def spocitej_bmi(vaha_kg: float, vyska_cm: float) -> float:
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def kategorie(bmi: float) -> str:
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


class Okno(tk.Toplevel):
    def __init__(self, rodic):
        super().__init__(rodic)
        self.title("G08 – Cvičení: BMI kalkulačka")
        self.resizable(False, False)
        ramec = ttk.Frame(self, padding=14)
        ramec.pack()
        self.vaha = tk.StringVar(value="70")
        self.vyska = tk.StringVar(value="175")
        ttk.Label(ramec, text="Váha (kg):").grid(row=0, column=0, sticky="w", pady=3)
        ttk.Entry(ramec, textvariable=self.vaha, width=10).grid(row=0, column=1)
        ttk.Label(ramec, text="Výška (cm):").grid(row=1, column=0, sticky="w", pady=3)
        ttk.Entry(ramec, textvariable=self.vyska, width=10).grid(row=1, column=1)
        ttk.Button(ramec, text="Spočítat", command=self.vypocitej).grid(row=2, column=0, columnspan=2, sticky="ew", pady=8)
        self.vysledek = tk.Label(ramec, text="", font=("Segoe UI", 14, "bold"))
        self.vysledek.grid(row=3, column=0, columnspan=2)

    def vypocitej(self):
        # TODO 3): načti self.vaha.get() a self.vyska.get() (pozor na desetinnou čárku),
        #          zavolej spocitej_bmi a kategorie a výsledek zobraz:
        #          self.vysledek.config(text=f"BMI {bmi:.1f} – {kat}", fg=BARVY[kat])
        #          Při chybě: self.vysledek.config(text="Zadej kladná čísla", fg="red")
        self.vysledek.config(text="Ještě není hotové – doplň metodu vypocitej 🙂", fg="gray")


if __name__ == "__main__":
    spust_samostatne(Okno)
