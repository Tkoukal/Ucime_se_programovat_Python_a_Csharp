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
        # ▼ řešení
        if not majitel or not majitel.strip():
            raise ValueError("Majitel musí mít jméno.")
        self._majitel = majitel
        self._zustatek = 0
        self.historie: list[str] = []
        # ▲

    @property
    def majitel(self) -> str:
        """Jméno majitele – jen ke čtení (nemá setter)."""
        # ▼ řešení
        return self._majitel
        # ▲

    @property
    def zustatek(self):
        """Zůstatek – zvenku jen čtení, měnit ho smí jen metody vloz/vyber."""
        # ▼ řešení
        return self._zustatek
        # ▲

    def vloz(self, castka) -> None:
        """Vlož částku. Částka ≤ 0 → ValueError. Do historie přidej "+částka" (např. "+100")."""
        # ▼ řešení
        if castka <= 0:
            raise ValueError("Vkládat lze jen kladnou částku.")
        self._zustatek += castka
        self.historie.append(f"+{castka}")
        # ▲

    def vyber(self, castka) -> None:
        """Vyber částku. Částka ≤ 0 → ValueError. Nedostatek peněz → RuntimeError. Do historie "-částka"."""
        # ▼ řešení
        if castka <= 0:
            raise ValueError("Vybírat lze jen kladnou částku.")
        if castka > self._zustatek:
            raise RuntimeError("Nedostatek peněz na účtu.")
        self._zustatek -= castka
        self.historie.append(f"-{castka}")
        # ▲

    def __str__(self) -> str:
        """Text ve tvaru "Jan: 100 Kč" – zavolá se při print(ucet) nebo str(ucet)."""
        # ▼ řešení
        return f"{self._majitel}: {self._zustatek} Kč"
        # ▲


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
        # ▼ řešení
        return self.sirka == self.vyska
        # ▲

    def obsah(self) -> float:
        # ▼ řešení
        return self.sirka * self.vyska
        # ▲

    def obvod(self) -> float:
        # ▼ řešení
        return 2 * (self.sirka + self.vyska)
        # ▲


class Kruh(Tvar):
    def __init__(self, polomer: float):
        self.polomer = polomer

    def obsah(self) -> float:
        # ▼ řešení
        return math.pi * self.polomer ** 2
        # ▲


def celkovy_obsah(tvary: list[Tvar]) -> float:
    """Sečti obsahy všech tvarů (polymorfismus: každý tvar ví, jak spočítat svůj obsah)."""
    # ▼ řešení
    return sum(t.obsah() for t in tvary)
    # ▲
