"""Cvičení 2 – Podmínky (if / elif / else, match, logické operátory and / or / not)."""


def je_sude(n: int) -> bool:
    """Vrať True, pokud je číslo sudé. Nápověda: operátor % (zbytek po dělení)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def znamka(body: int) -> str:
    """
    Převeď body z testu (0–100) na známku jako text:
    90 a víc → "1", 75 a víc → "2", 60 a víc → "3", 45 a víc → "4", jinak "5".
    Body mimo rozsah 0–100 → "neplatné".
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def max3(a: int, b: int, c: int) -> int:
    """Vrať největší ze tří čísel – BEZ funkce max(), použij if."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def je_prestupny(rok: int) -> bool:
    """
    Přestupný rok: dělitelný 4, ALE ne 100, VÝJIMKA: dělitelný 400 je přestupný.
    (2024 ano, 1900 ne, 2000 ano)
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def den_v_tydnu(cislo: int) -> str:
    """Číslo dne 1–7 → "pondělí" … "neděle". Jiné číslo → "neplatný den". Použij match."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def cena_vstupenky(vek: int, je_student: bool) -> int:
    """
    Cena vstupenky: děti do 6 let (včetně) zdarma = 0, do 18 let (včetně) 80,
    senioři od 65 let 100, ostatní 150. Student ve věku 19–26 platí 100.
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
