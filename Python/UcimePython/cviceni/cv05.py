"""Cvičení 5 – Funkce (parametry, výchozí hodnoty, více návratových hodnot, *args, rekurze)."""
import math


def mocnina(zaklad: int, exponent: int) -> int:
    """Mocnina pomocí cyklu (bez ** a pow): mocnina(2, 10) → 1024. exponent ≥ 0."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def zkus_vydelit(a: int, b: int) -> tuple[bool, int]:
    """
    Bezpečné dělení: když b == 0, vrať (False, 0). Jinak (True, a // b).
    Python vrací víc hodnot najednou jako tuple – volající si je rozbalí: ok, v = zkus_vydelit(10, 3)
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def prohod(a, b):
    """Prohoď dvě hodnoty: prohod(1, 2) → (2, 1). V Pythonu na to stačí jeden řádek."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def fibonacci(n: int) -> int:
    """Fibonacciho číslo REKURZÍ: F(0)=0, F(1)=1, F(n)=F(n-1)+F(n-2)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def opakuj(text: str, kolikrat: int = 2, oddelovac: str = "") -> str:
    """
    opakuj("ab") → "abab" (výchozí 2×), opakuj("ab", 3, "-") → "ab-ab-ab".
    Výchozí hodnoty parametrů už jsou nachystané v hlavičce funkce.
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def secti_vse(*cisla: float) -> float:
    """Libovolný počet argumentů (*args): secti_vse(1, 2, 3) → 6, secti_vse() → 0."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def obsah(a: float, b: float | None = None) -> float:
    """
    Jedna funkce, dva tvary (Python nemá přetěžování jako C#):
    obsah(r) → obsah kruhu math.pi * r * r,   obsah(a, b) → obsah obdélníku a * b.
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
