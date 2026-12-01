"""
Cvičení 8 – DEBUGOVÁNÍ. Tady je kód už napsaný, ale KAŽDÁ funkce obsahuje chybu!

Postup (procvičíš si debugger Visual Studia):
  1) Spusť kontrolu 8 a podívej se, které testy padají a s jakou hodnotou.
  2) Klikni na šedý pruh vlevo od řádku (nebo F9) → červená tečka = breakpoint.
  3) Spusť aplikaci přes F5, v menu kontrol zapni volbu D a spusť kontrolu 8.
     Debugger se zastaví na tvém breakpointu.
  4) Krokuj F10 (další řádek) / F11 (dovnitř funkce) a sleduj okno Locals a Watch.
     Kde se hodnota začne lišit od tvého očekávání?
  5) Oprav, ulož (Ctrl+S), spusť znovu.
Chyby NEOPRAVUJ naslepo – nejdřív je v debuggeru najdi a pochop. Tak se to naučíš.
"""


def soucet_seznamu(cisla: list[int]) -> int:
    """Sečte všechna čísla. [1,2,3] → 6. (Padá na výjimce – proč?)"""
    soucet = 0
    for i in range(1, len(cisla) + 1):
        soucet += cisla[i]
    return soucet


def prumer(cisla: list[int]) -> float:
    """Průměr čísel. [1,2] → 1.5 (ale vrací 1 – proč?)"""
    soucet = 0
    for x in cisla:
        soucet += x
    return soucet // len(cisla)


def obrat_text(text: str) -> str:
    """Obrátí text: "abc" → "cba". (Schválně bez [::-1], ať je co krokovat.)"""
    vysledek = ""
    for i in range(len(text) - 1, 0, -1):
        vysledek += text[i]
    return vysledek


def najdi_index(seznam: list[str], hledany: str) -> int:
    """Index prvního výskytu slova (bez ohledu na velikost písmen), nebo -1."""
    for i in range(len(seznam)):
        if seznam[i].lower() == hledany.lower():
            return i
        else:
            return -1
    return -1


def pocet_vetsich_nez(cisla: list[int], hranice: int) -> int:
    """Kolik čísel je OSTŘE větších než hranice. ([1,5,7], 5) → 1."""
    pocet = 0
    for x in cisla:
        if x >= hranice:
            pocet += 1
    return pocet


def pridej_polozku(polozka: str, seznam: list[str] = []) -> list[str]:
    """Přidá položku do seznamu a vrátí ho. Bez druhého parametru začne s NOVÝM prázdným seznamem.
    (Klasická past Pythonu! Zavolej funkci 2× bez seznamu a sleduj, co se stane.)"""
    seznam.append(polozka)
    return seznam


def hodnoceni(body: int) -> str:
    """Slovní hodnocení: 90+ "výborně", 50+ "dobře", jinak "nedostatečně"."""
    vysledek = ""
    if body >= 90:
        vysledek = "výborně"
    if body >= 50:
        vysledek = "dobře"
    else:
        vysledek = "nedostatečně"
    return vysledek


def nejdelsi_slovo(veta: str) -> int:
    """Délka nejdelšího slova ve větě: "kočka leze dírou" → 5."""
    nejdelsi = 0
    slova = veta.split(" ")
    for i in range(len(slova)):
        if len(slova[i]) > nejdelsi:
            nejdelsi = i
    return nejdelsi
