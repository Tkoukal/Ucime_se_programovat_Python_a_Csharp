"""
G01 – Pozdrav. Nejjednodušší okno: Label, Entry, Button a obsluha události.
Co si tu všimnout:
  - okno je TŘÍDA odvozená od tk.Toplevel (okno), komponenty jsou atributy self.…
  - command=self.pozdrav  → BEZ závorek! Předáváme funkci, tkinter ji zavolá po kliknutí.
  - bind("<Return>") → Enter v poli udělá totéž co tlačítko
"""
import tkinter as tk
from tkinter import ttk

try:
    from gui.zaklad import spust_samostatne
except ModuleNotFoundError:          # spuštění souboru napřímo (F5 na tomto souboru)
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import spust_samostatne


class Okno(tk.Toplevel):
    def __init__(self, rodic):
        super().__init__(rodic)
        self.title("G01 – Pozdrav")
        self.geometry("360x200")
        self.resizable(False, False)

        ttk.Label(self, text="Jak se jmenuješ?", style="Nadpis.TLabel").pack(pady=(15, 5))
        self.pole = ttk.Entry(self, width=30)
        self.pole.pack()
        self.pole.focus_set()
        self.pole.bind("<Return>", lambda udalost: self.pozdrav())

        ttk.Button(self, text="Pozdravit", command=self.pozdrav).pack(pady=10)
        self.vysledek = ttk.Label(self, text="")
        self.vysledek.pack()

    def pozdrav(self):
        jmeno = self.pole.get().strip()
        if not jmeno:
            self.vysledek.config(text="Nejdřív napiš jméno.", style="Chyba.TLabel")
            return
        self.vysledek.config(text=f"Ahoj, {jmeno}! 👋", style="Ok.TLabel")


if __name__ == "__main__":
    spust_samostatne(Okno)
