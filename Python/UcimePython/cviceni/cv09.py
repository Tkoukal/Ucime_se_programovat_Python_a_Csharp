"""
Cvičení 9 – Třídy a objekty (konstruktor __init__, vlastnosti @property, dědičnost, polymorfismus).
Ve skutečném projektu by každá větší třída měla svůj modul (ucet.py, tvary.py…).
"""
import math
from abc import ABC, abstractmethod


class Ucet:
    """Bankovní účet."""

    def __init__(self, majitel: str):
        """Nastav majitele (self._majitel), zůstatek 0 a prázdnou historii. Prázdné jméno → ValueError."""
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód

    @property
    def majitel(self) -> str:
        """Jméno majitele – jen ke čtení (nemá setter)."""
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód

    @property
    def zustatek(self):
        """Zůstatek – zvenku jen čtení, měnit ho smí jen metody vloz/vyber."""
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód

    def vloz(self, castka) -> None:
        """Vlož částku. Částka ≤ 0 → ValueError. Do historie přidej "+částka" (např. "+100")."""
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód

    def vyber(self, castka) -> None:
        """Vyber částku. Částka ≤ 0 → ValueError. Nedostatek peněz → RuntimeError. Do historie "-částka"."""
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód

    def __str__(self) -> str:
        """Text ve tvaru "Jan: 100 Kč" – zavolá se při print(ucet) nebo str(ucet)."""
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


class Tvar(ABC):
    """Tvar – abstraktní základní třída. Potomci MUSÍ umět spočítat obsah. (Hotové.)"""

    @abstractmethod
    def obsah(self) -> float: ...

    def popis(self) -> str:
        return f"{type(self).__name__} s obsahem {self.obsah():.2f}"


class Obdelnik(Tvar):
    def __init__(self, sirka: float, vyska: float):
        self.sirka = sirka
        self.vyska = vyska

    @property
    def je_ctverec(self) -> bool:
        """Je to čtverec? (šířka == výška)"""
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód

    def obsah(self) -> float:
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód

    def obvod(self) -> float:
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


class Kruh(Tvar):
    def __init__(self, polomer: float):
        self.polomer = polomer

    def obsah(self) -> float:
        raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def celkovy_obsah(tvary: list[Tvar]) -> float:
    """Sečti obsahy všech tvarů (polymorfismus: každý tvar ví, jak spočítat svůj obsah)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
