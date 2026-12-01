"""Cvičení 4 – list, dict, set, tuple. (Zatím bez comprehension – procvič si cykly!)"""


def najdi_max(cisla: list[int]) -> int:
    """Najdi největší číslo v seznamu (bez max()). Prázdný seznam → vyhoď ValueError."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def obrat(seznam: list[int]) -> list[int]:
    """Vrať NOVÝ seznam v obráceném pořadí ([1,2,3] → [3,2,1]). Původní seznam neměň!"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def jen_suda(cisla: list[int]) -> list[int]:
    """Vrať nový seznam jen se sudými čísly (ve stejném pořadí)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def pocet_znaku(text: str) -> dict[str, int]:
    """Kolikrát se v textu vyskytuje který znak (mezery ignoruj). "aha" → {"a": 2, "h": 1}"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def prumer(hodnoty: list[float]) -> float:
    """Průměr hodnot v seznamu. Prázdný seznam → 0.0."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def najdi_telefon(zaznamy: list[str], jmeno: str) -> str:
    """
    Telefonní seznam: dostaneš řádky "Jméno:číslo" a jméno.
    Vrať číslo daného člověka, nebo "neznámé". Nápověda: split(":") a slovník + .get().
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def spoj_bez_duplicit(a: list[str], b: list[str]) -> list[str]:
    """Spoj dva seznamy bez duplicit (pořadí: nejdřív prvky z a, pak nové z b). Nápověda: set."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def min_max(cisla: list[int]) -> tuple[int, int]:
    """Vrať najednou minimum i maximum jako n-tici (tuple): (min, max). Bez min()/max()."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
