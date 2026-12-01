"""Cvičení 4 – list, dict, set, tuple. (Zatím bez comprehension – procvič si cykly!)"""


def najdi_max(cisla: list[int]) -> int:
    """Najdi největší číslo v seznamu (bez max()). Prázdný seznam → vyhoď ValueError."""
    # ▼ řešení
    if len(cisla) == 0:
        raise ValueError("Seznam je prázdný.")
    nejvetsi = cisla[0]
    for c in cisla:
        if c > nejvetsi:
            nejvetsi = c
    return nejvetsi
    # ▲


def obrat(seznam: list[int]) -> list[int]:
    """Vrať NOVÝ seznam v obráceném pořadí ([1,2,3] → [3,2,1]). Původní seznam neměň!"""
    # ▼ řešení
    vysledek = []
    for i in range(len(seznam) - 1, -1, -1):
        vysledek.append(seznam[i])
    return vysledek
    # ▲


def jen_suda(cisla: list[int]) -> list[int]:
    """Vrať nový seznam jen se sudými čísly (ve stejném pořadí)."""
    # ▼ řešení
    suda = []
    for c in cisla:
        if c % 2 == 0:
            suda.append(c)
    return suda
    # ▲


def pocet_znaku(text: str) -> dict[str, int]:
    """Kolikrát se v textu vyskytuje který znak (mezery ignoruj). "aha" → {"a": 2, "h": 1}"""
    # ▼ řešení
    pocty = {}
    for z in text:
        if z == " ":
            continue
        pocty[z] = pocty.get(z, 0) + 1
    return pocty
    # ▲


def prumer(hodnoty: list[float]) -> float:
    """Průměr hodnot v seznamu. Prázdný seznam → 0.0."""
    # ▼ řešení
    if not hodnoty:
        return 0.0
    soucet = 0.0
    for h in hodnoty:
        soucet += h
    return soucet / len(hodnoty)
    # ▲


def najdi_telefon(zaznamy: list[str], jmeno: str) -> str:
    """
    Telefonní seznam: dostaneš řádky "Jméno:číslo" a jméno.
    Vrať číslo daného člověka, nebo "neznámé". Nápověda: split(":") a slovník + .get().
    """
    # ▼ řešení
    seznam = {}
    for z in zaznamy:
        klic, hodnota = z.split(":")
        seznam[klic] = hodnota
    return seznam.get(jmeno, "neznámé")
    # ▲


def spoj_bez_duplicit(a: list[str], b: list[str]) -> list[str]:
    """Spoj dva seznamy bez duplicit (pořadí: nejdřív prvky z a, pak nové z b). Nápověda: set."""
    # ▼ řešení
    videno = set()
    vysledek = []
    for x in a + b:
        if x not in videno:
            videno.add(x)
            vysledek.append(x)
    return vysledek
    # ▲


def min_max(cisla: list[int]) -> tuple[int, int]:
    """Vrať najednou minimum i maximum jako n-tici (tuple): (min, max). Bez min()/max()."""
    # ▼ řešení
    nejmensi = nejvetsi = cisla[0]
    for c in cisla:
        if c < nejmensi:
            nejmensi = c
        if c > nejvetsi:
            nejvetsi = c
    return nejmensi, nejvetsi
    # ▲
