"""Společné věci pro okenní ukázky: spuštění samostatně i z rozcestníku, jednotný vzhled."""
import sys
import tkinter as tk
from pathlib import Path
from tkinter import ttk

KOREN_PROJEKTU = Path(__file__).resolve().parents[1]
if str(KOREN_PROJEKTU) not in sys.path:
    sys.path.insert(0, str(KOREN_PROJEKTU))       # aby fungovalo "from spolecne import …"

PISMO = ("Segoe UI", 10)
PISMO_NADPIS = ("Segoe UI", 14, "bold")


def nastav_vzhled(koren: tk.Tk) -> None:
    styl = ttk.Style(koren)
    if "vista" in styl.theme_names():             # na Windows nativní vzhled
        styl.theme_use("vista")
    elif "clam" in styl.theme_names():
        styl.theme_use("clam")
    koren.option_add("*Font", PISMO)
    styl.configure("Nadpis.TLabel", font=PISMO_NADPIS)
    styl.configure("Chyba.TLabel", foreground="#c0392b")
    styl.configure("Ok.TLabel", foreground="#1e8449")


def spust_samostatne(trida_okna) -> None:
    """Spustí okno jako samostatnou aplikaci (Set as Startup File → F5)."""
    koren = tk.Tk()
    nastav_vzhled(koren)
    koren.withdraw()                                # hlavní okno skryjeme, ukážeme jen naše
    okno = trida_okna(koren)
    okno.protocol("WM_DELETE_WINDOW", koren.destroy)
    koren.mainloop()
