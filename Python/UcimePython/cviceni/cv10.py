"""
Cvičení 10 – Comprehensions, sorted/min/max s key, collections. (Pythoní obdoba LINQ z C#.)
Řeš ideálně JEDNÍM výrazem. Produkt je dataclass: Produkt(nazev, kategorie, cena, skladem).
"""
from collections import Counter, defaultdict

from spolecne import Produkt


def nazvy_levnejsich_nez(produkty: list[Produkt], limit: float) -> list[str]:
    """Názvy produktů levnějších než limit, seřazené abecedně. [p.nazev for p in ... if ...]"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def hodnota_skladu(produkty: list[Produkt]) -> float:
    """Celková hodnota skladu = součet (cena * skladem). sum(...)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def nejdrazsi_v(produkty: list[Produkt], kategorie: str) -> Produkt | None:
    """Nejdražší produkt v kategorii, nebo None. Nápověda: max(..., key=lambda p: p.cena, default=None)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def pocet_podle_kategorie(produkty: list[Produkt]) -> dict[str, int]:
    """Kolik produktů je v které kategorii: {"Ovoce": 2, ...}. Nápověda: collections.Counter"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def druhe_mocniny_lichych(cisla: list[int]) -> list[int]:
    """Druhé mocniny lichých čísel: [1,2,3,4,5] → [1, 9, 25]."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def neco_vyprodano(produkty: list[Produkt]) -> bool:
    """Je některý produkt vyprodaný (skladem == 0)? Použij any(...)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def prumerna_cena_podle_kategorie(produkty: list[Produkt]) -> dict[str, float]:
    """Průměrná cena v každé kategorii, zaokrouhlená na 2 místa (round). Nápověda: defaultdict(list)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def stranka(produkty: list[Produkt], strana: int, na_stranu: int) -> list[str]:
    """Stránkování: názvy na stránce `strana` (od 1), `na_stranu` položek. Nápověda: slicing [od:do]"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def slovnik_cen(produkty: list[Produkt]) -> dict[str, float]:
    """Dict comprehension: {nazev: cena} jen pro produkty, které jsou skladem."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
