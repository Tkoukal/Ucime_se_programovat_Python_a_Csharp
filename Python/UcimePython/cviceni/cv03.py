"""Cvičení 3 – Cykly (for + range, while, break, continue)."""


def soucet_do(n: int) -> int:
    """Vrať součet 1 + 2 + … + n. Pro n < 1 vrať 0. (Použij cyklus, ne sum.)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def faktorial(n: int) -> int:
    """Faktoriál: n! = 1 * 2 * … * n, 0! = 1. (Python má neomezeně velká celá čísla.)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def pocet_delitelu(n: int) -> int:
    """Kolik dělitelů má číslo n? (12 → 1,2,3,4,6,12 → 6)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def odpocet(od: int) -> str:
    """Odpočet: odpocet(3) → "3 2 1 Start!". Použij while."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def je_prvocislo(n: int) -> bool:
    """Je n prvočíslo? (dělitelné jen 1 a sebou samým; 0 a 1 nejsou prvočísla)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def trojuhelnik(vyska: int) -> str:
    """
    Trojúhelník z hvězdiček, řádky odděl znakem "\\n" (bez "\\n" na konci):
    trojuhelnik(3) → "*\\n**\\n***"      Nápověda: "*" * 3 == "***"
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def ciferny_soucet(n: int) -> int:
    """Ciferný součet: 1234 → 1+2+3+4 = 10. Nápověda: n % 10 a n // 10 v cyklu while."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def soucet_s_preskakovanim(n: int) -> int:
    """
    Sečti čísla od 1 do n, ale přeskoč (continue) čísla dělitelná 3
    a skonči (break), jakmile součet přesáhne 50. Vrať součet.
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
