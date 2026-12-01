"""Cvičení 3 – Cykly (for + range, while, break, continue)."""


def soucet_do(n: int) -> int:
    """Vrať součet 1 + 2 + … + n. Pro n < 1 vrať 0. (Použij cyklus, ne sum.)"""
    # ▼ řešení
    soucet = 0
    for i in range(1, n + 1):
        soucet += i
    return soucet
    # ▲


def faktorial(n: int) -> int:
    """Faktoriál: n! = 1 * 2 * … * n, 0! = 1. (Python má neomezeně velká celá čísla.)"""
    # ▼ řešení
    vysledek = 1
    for i in range(2, n + 1):
        vysledek *= i
    return vysledek
    # ▲


def pocet_delitelu(n: int) -> int:
    """Kolik dělitelů má číslo n? (12 → 1,2,3,4,6,12 → 6)"""
    # ▼ řešení
    pocet = 0
    for d in range(1, n + 1):
        if n % d == 0:
            pocet += 1
    return pocet
    # ▲


def odpocet(od: int) -> str:
    """Odpočet: odpocet(3) → "3 2 1 Start!". Použij while."""
    # ▼ řešení
    casti = []
    while od > 0:
        casti.append(str(od))
        od -= 1
    casti.append("Start!")
    return " ".join(casti)
    # ▲


def je_prvocislo(n: int) -> bool:
    """Je n prvočíslo? (dělitelné jen 1 a sebou samým; 0 a 1 nejsou prvočísla)"""
    # ▼ řešení
    if n < 2:
        return False
    d = 2
    while d * d <= n:
        if n % d == 0:
            return False
        d += 1
    return True
    # ▲


def trojuhelnik(vyska: int) -> str:
    """
    Trojúhelník z hvězdiček, řádky odděl znakem "\\n" (bez "\\n" na konci):
    trojuhelnik(3) → "*\\n**\\n***"      Nápověda: "*" * 3 == "***"
    """
    # ▼ řešení
    radky = []
    for i in range(1, vyska + 1):
        radky.append("*" * i)
    return "\n".join(radky)
    # ▲


def ciferny_soucet(n: int) -> int:
    """Ciferný součet: 1234 → 1+2+3+4 = 10. Nápověda: n % 10 a n // 10 v cyklu while."""
    # ▼ řešení
    n = abs(n)
    soucet = 0
    while n > 0:
        soucet += n % 10
        n //= 10
    return soucet
    # ▲


def soucet_s_preskakovanim(n: int) -> int:
    """
    Sečti čísla od 1 do n, ale přeskoč (continue) čísla dělitelná 3
    a skonči (break), jakmile součet přesáhne 50. Vrať součet.
    """
    # ▼ řešení
    soucet = 0
    for i in range(1, n + 1):
        if i % 3 == 0:
            continue
        soucet += i
        if soucet > 50:
            break
    return soucet
    # ▲
