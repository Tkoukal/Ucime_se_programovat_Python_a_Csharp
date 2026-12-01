"""
G02 – Kalkulačka. Rozložení grid (mřížka), tlačítka vytvořená v cyklu, lambda s parametrem.
Výpočet je v samostatné funkci BEZ tkinteru (vypocitej) – dá se otestovat pytestem.
"""
import tkinter as tk
from tkinter import ttk

try:
    from gui.zaklad import spust_samostatne
except ModuleNotFoundError:
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import spust_samostatne

POVOLENE_ZNAKY = set("0123456789+-*/.() ")


def vypocitej(vyraz: str) -> float:
    """Spočítá jednoduchý výraz. Logika bez GUI → jde testovat. Povolí jen čísla a + - * / ( )."""
    vyraz = vyraz.replace(",", ".").replace("×", "*").replace("÷", "/")
    if not vyraz or not set(vyraz) <= POVOLENE_ZNAKY:
        raise ValueError("Neplatný výraz")
    # eval je obecně NEBEZPEČNÝ (spustí libovolný kód)! Tady je bezpečný jen díky kontrole znaků výše.
    return float(eval(vyraz, {"__builtins__": {}}, {}))


class Okno(tk.Toplevel):
    TLACITKA = [
        ("7", "8", "9", "÷"),
        ("4", "5", "6", "×"),
        ("1", "2", "3", "-"),
        ("0", ",", "=", "+"),
    ]

    def __init__(self, rodic):
        super().__init__(rodic)
        self.title("G02 – Kalkulačka")
        self.resizable(False, False)
        self.displej = tk.StringVar(value="")
        displej = ttk.Entry(self, textvariable=self.displej, font=("Consolas", 18), justify="right", width=14)
        displej.grid(row=0, column=0, columnspan=4, padx=8, pady=8, sticky="ew")

        for r, radek in enumerate(self.TLACITKA, start=1):
            for s, znak in enumerate(radek):
                # lambda z=znak: …  → z si zapamatuje AKTUÁLNÍ znak. Bez "z=znak" by všechna tlačítka měla poslední znak!
                ttk.Button(self, text=znak, width=5, command=lambda z=znak: self.stisk(z)).grid(
                    row=r, column=s, padx=2, pady=2, ipady=6)
        ttk.Button(self, text="C", command=lambda: self.displej.set("")).grid(
            row=5, column=0, columnspan=4, sticky="ew", padx=2, pady=(2, 8))
        self.bind("<Return>", lambda e: self.stisk("="))
        self.bind("<Escape>", lambda e: self.displej.set(""))

    def stisk(self, znak: str):
        if znak != "=":
            if self.displej.get() == "Chyba":
                self.displej.set("")
            self.displej.set(self.displej.get() + znak)
            return
        try:
            vysledek = vypocitej(self.displej.get())
            self.displej.set(f"{vysledek:g}".replace(".", ","))
        except (ValueError, SyntaxError, ZeroDivisionError):
            self.displej.set("Chyba")


if __name__ == "__main__":
    spust_samostatne(Okno)
