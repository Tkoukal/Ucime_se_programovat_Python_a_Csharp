"""
Cvičení 10 – Comprehensions, sorted/min/max s key, collections. (Pythoní obdoba LINQ z C#.)
Řeš ideálně JEDNÍM výrazem. Produkt je dataclass: Produkt(nazev, kategorie, cena, skladem).
"""
from collections import Counter, defaultdict

from spolecne import Produkt


def nazvy_levnejsich_nez(produkty: list[Produkt], limit: float) -> list[str]:
    """Názvy produktů levnějších než limit, seřazené abecedně. [p.nazev for p in ... if ...]"""
    # ▼ řešení
    return sorted(p.nazev for p in produkty if p.cena < limit)
    # ▲


def hodnota_skladu(produkty: list[Produkt]) -> float:
    """Celková hodnota skladu = součet (cena * skladem). sum(...)"""
    # ▼ řešení
    return sum(p.cena * p.skladem for p in produkty)
    # ▲


def nejdrazsi_v(produkty: list[Produkt], kategorie: str) -> Produkt | None:
    """Nejdražší produkt v kategorii, nebo None. Nápověda: max(..., key=lambda p: p.cena, default=None)"""
    # ▼ řešení
    return max((p for p in produkty if p.kategorie == kategorie), key=lambda p: p.cena, default=None)
    # ▲


def pocet_podle_kategorie(produkty: list[Produkt]) -> dict[str, int]:
    """Kolik produktů je v které kategorii: {"Ovoce": 2, ...}. Nápověda: collections.Counter"""
    # ▼ řešení
    return dict(Counter(p.kategorie for p in produkty))
    # ▲


def druhe_mocniny_lichych(cisla: list[int]) -> list[int]:
    """Druhé mocniny lichých čísel: [1,2,3,4,5] → [1, 9, 25]."""
    # ▼ řešení
    return [c * c for c in cisla if c % 2 != 0]
    # ▲


def neco_vyprodano(produkty: list[Produkt]) -> bool:
    """Je některý produkt vyprodaný (skladem == 0)? Použij any(...)."""
    # ▼ řešení
    return any(p.skladem == 0 for p in produkty)
    # ▲


def prumerna_cena_podle_kategorie(produkty: list[Produkt]) -> dict[str, float]:
    """Průměrná cena v každé kategorii, zaokrouhlená na 2 místa (round). Nápověda: defaultdict(list)"""
    # ▼ řešení
    skupiny = defaultdict(list)
    for p in produkty:
        skupiny[p.kategorie].append(p.cena)
    return {k: round(sum(ceny) / len(ceny), 2) for k, ceny in skupiny.items()}
    # ▲


def stranka(produkty: list[Produkt], strana: int, na_stranu: int) -> list[str]:
    """Stránkování: názvy na stránce `strana` (od 1), `na_stranu` položek. Nápověda: slicing [od:do]"""
    # ▼ řešení
    od = (strana - 1) * na_stranu
    return [p.nazev for p in produkty[od:od + na_stranu]]
    # ▲


def slovnik_cen(produkty: list[Produkt]) -> dict[str, float]:
    """Dict comprehension: {nazev: cena} jen pro produkty, které jsou skladem."""
    # ▼ řešení
    return {p.nazev: p.cena for p in produkty if p.skladem > 0}
    # ▲
