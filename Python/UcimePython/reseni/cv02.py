"""Cvičení 2 – Podmínky (if / elif / else, match, logické operátory and / or / not)."""


def je_sude(n: int) -> bool:
    """Vrať True, pokud je číslo sudé. Nápověda: operátor % (zbytek po dělení)."""
    # ▼ řešení
    return n % 2 == 0
    # ▲


def znamka(body: int) -> str:
    """
    Převeď body z testu (0–100) na známku jako text:
    90 a víc → "1", 75 a víc → "2", 60 a víc → "3", 45 a víc → "4", jinak "5".
    Body mimo rozsah 0–100 → "neplatné".
    """
    # ▼ řešení
    if body < 0 or body > 100:
        return "neplatné"
    if body >= 90:
        return "1"
    if body >= 75:
        return "2"
    if body >= 60:
        return "3"
    if body >= 45:
        return "4"
    return "5"
    # ▲


def max3(a: int, b: int, c: int) -> int:
    """Vrať největší ze tří čísel – BEZ funkce max(), použij if."""
    # ▼ řešení
    nejvetsi = a
    if b > nejvetsi:
        nejvetsi = b
    if c > nejvetsi:
        nejvetsi = c
    return nejvetsi
    # ▲


def je_prestupny(rok: int) -> bool:
    """
    Přestupný rok: dělitelný 4, ALE ne 100, VÝJIMKA: dělitelný 400 je přestupný.
    (2024 ano, 1900 ne, 2000 ano)
    """
    # ▼ řešení
    return (rok % 4 == 0 and rok % 100 != 0) or rok % 400 == 0
    # ▲


def den_v_tydnu(cislo: int) -> str:
    """Číslo dne 1–7 → "pondělí" … "neděle". Jiné číslo → "neplatný den". Použij match."""
    # ▼ řešení
    match cislo:
        case 1: return "pondělí"
        case 2: return "úterý"
        case 3: return "středa"
        case 4: return "čtvrtek"
        case 5: return "pátek"
        case 6: return "sobota"
        case 7: return "neděle"
        case _: return "neplatný den"
    # ▲


def cena_vstupenky(vek: int, je_student: bool) -> int:
    """
    Cena vstupenky: děti do 6 let (včetně) zdarma = 0, do 18 let (včetně) 80,
    senioři od 65 let 100, ostatní 150. Student ve věku 19–26 platí 100.
    """
    # ▼ řešení
    if vek <= 6:
        return 0
    if vek <= 18:
        return 80
    if vek >= 65:
        return 100
    if je_student and vek <= 26:
        return 100
    return 150
    # ▲
