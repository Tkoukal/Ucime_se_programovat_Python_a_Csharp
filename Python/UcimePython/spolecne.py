"""Věci sdílené cvičeními, kontrolami a projekty."""
from dataclasses import dataclass
from pathlib import Path

SLOZKA_DAT = Path(__file__).resolve().parent / "data"


def data_cesta(soubor: str) -> str:
    """Plná cesta k souboru ve složce data/ (funguje odkudkoli, i z Visual Studia)."""
    return str(SLOZKA_DAT / soubor)


@dataclass(frozen=True)
class Produkt:
    """Produkt v obchodě. frozen=True → nedá se změnit (jako record v C#)."""
    nazev: str
    kategorie: str
    cena: float
    skladem: int
