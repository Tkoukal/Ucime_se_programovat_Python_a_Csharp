"""
G03 – Převodník měn. Combobox, Spinbox, StringVar + trace_add (přepočet při psaní), ErrorProvider-like hláška.
Cvičení z lekce 14: přidej měnu, tlačítko "Prohodit" a automatický přepočet.
"""
import tkinter as tk
from tkinter import ttk

try:
    from gui.zaklad import spust_samostatne
except ModuleNotFoundError:
    import sys, pathlib; sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))  # noqa: E401
    from gui.zaklad import spust_samostatne

# Kurz = kolik Kč stojí 1 jednotka měny (ukázková čísla, ne aktuální kurzy).
KURZY = {"CZK": 1.0, "EUR": 25.0, "USD": 23.0, "GBP": 29.5}


def preved(castka: float, z: str, do: str) -> float:
    return castka * KURZY[z] / KURZY[do]


class Okno(tk.Toplevel):
    def __init__(self, rodic):
        super().__init__(rodic)
        self.title("G03 – Převodník měn")
        self.resizable(False, False)
        ramec = ttk.Frame(self, padding=12)
        ramec.pack()

        self.castka = tk.StringVar(value="100")
        self.z = tk.StringVar(value="EUR")
        self.do = tk.StringVar(value="CZK")

        ttk.Label(ramec, text="Částka:").grid(row=0, column=0, sticky="w", pady=3)
        ttk.Entry(ramec, textvariable=self.castka, width=14).grid(row=0, column=1, sticky="ew")
        ttk.Label(ramec, text="Z měny:").grid(row=1, column=0, sticky="w", pady=3)
        ttk.Combobox(ramec, textvariable=self.z, values=list(KURZY), state="readonly", width=12).grid(row=1, column=1)
        ttk.Label(ramec, text="Do měny:").grid(row=2, column=0, sticky="w", pady=3)
        ttk.Combobox(ramec, textvariable=self.do, values=list(KURZY), state="readonly", width=12).grid(row=2, column=1)

        ttk.Button(ramec, text="Převést", command=self.prevod).grid(row=3, column=0, columnspan=2, pady=8, sticky="ew")
        self.vysledek = ttk.Label(ramec, text="", style="Nadpis.TLabel")
        self.vysledek.grid(row=4, column=0, columnspan=2)
        self.prevod()

    def prevod(self):
        try:
            castka = float(self.castka.get().replace(",", ".").replace(" ", ""))
        except ValueError:
            self.vysledek.config(text="⚠ Zadej číslo", style="Chyba.TLabel")
            return
        vysledek = preved(castka, self.z.get(), self.do.get())
        self.vysledek.config(text=f"{vysledek:,.2f} {self.do.get()}".replace(",", " ").replace(".", ","),
                             style="Nadpis.TLabel")


if __name__ == "__main__":
    spust_samostatne(Okno)
