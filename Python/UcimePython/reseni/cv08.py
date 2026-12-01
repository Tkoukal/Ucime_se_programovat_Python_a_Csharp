"""Cvičení 8 – DEBUGOVÁNÍ: opravená verze. (Chyby jsou popsané v komentářích ★.)"""


def soucet_seznamu(cisla: list[int]) -> int:
    soucet = 0
    for i in range(len(cisla)):          # ★ indexy jdou od 0 do len-1
        soucet += cisla[i]
    return soucet


def prumer(cisla: list[int]) -> float:
    soucet = 0
    for x in cisla:
        soucet += x
    return soucet / len(cisla)           # ★ // je celočíselné dělení, / je normální


def obrat_text(text: str) -> str:
    vysledek = ""
    for i in range(len(text) - 1, -1, -1):   # ★ range nezahrnuje konec → musí být -1, aby se došlo k indexu 0
        vysledek += text[i]
    return vysledek


def najdi_index(seznam: list[str], hledany: str) -> int:
    for i in range(len(seznam)):
        if seznam[i].lower() == hledany.lower():
            return i
    return -1                            # ★ -1 až když cyklus prošel VŠECHNO


def pocet_vetsich_nez(cisla: list[int], hranice: int) -> int:
    pocet = 0
    for x in cisla:
        if x > hranice:                  # ★ ostře větší
            pocet += 1
    return pocet


def pridej_polozku(polozka: str, seznam: list[str] | None = None) -> list[str]:
    if seznam is None:                   # ★ výchozí [] se vytvoří jen JEDNOU a sdílí se mezi voláními
        seznam = []
    seznam.append(polozka)
    return seznam


def hodnoceni(body: int) -> str:
    if body >= 90:                       # ★ elif – jinak druhý if přepíše "výborně"
        return "výborně"
    elif body >= 50:
        return "dobře"
    return "nedostatečně"


def nejdelsi_slovo(veta: str) -> int:
    nejdelsi = 0
    for slovo in veta.split(" "):
        if len(slovo) > nejdelsi:
            nejdelsi = len(slovo)        # ★ délka, ne index
    return nejdelsi
