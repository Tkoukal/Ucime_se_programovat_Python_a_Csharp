"""Cvičení 6 – Práce s textem (metody str, slicing, f-stringy, join)."""


def pocet_samohlasek(text: str) -> int:
    """Počet samohlásek (a e i o u y + á é ě í ó ú ů ý), velikost písmen nehraje roli."""
    # ▼ řešení
    samohlasky = "aeiouyáéěíóúůý"
    pocet = 0
    for z in text.lower():
        if z in samohlasky:
            pocet += 1
    return pocet
    # ▲


def je_palindrom(text: str) -> bool:
    """Je text palindrom? Ignoruj mezery a velikost písmen ("Jelenovi pivo nelej" → True). Nápověda: [::-1]"""
    # ▼ řešení
    cisty = text.replace(" ", "").lower()
    return cisty == cisty[::-1]
    # ▲


def inicialy(cele_jmeno: str) -> str:
    """Iniciály: "Jan Amos Komenský" → "J. A. K." (split() bez parametru zvládne i víc mezer)."""
    # ▼ řešení
    return " ".join(slovo[0].upper() + "." for slovo in cele_jmeno.split())
    # ▲


def obracena_slova(veta: str) -> str:
    """Obrať pořadí slov: "ahoj jak se máš" → "máš se jak ahoj"."""
    # ▼ řešení
    return " ".join(reversed(veta.split()))
    # ▲


def cenzura(text: str, slovo: str) -> str:
    """Nahraď každý výskyt slova hvězdičkami stejné délky: ("to je blbost", "blbost") → "to je ******"."""
    # ▼ řešení
    return text.replace(slovo, "*" * len(slovo))
    # ▲


def na_nazev_souboru(nadpis: str) -> str:
    """Oříznout mezery na krajích, malá písmena, mezery → pomlčky: "  Moje Poznámky 2024 " → "moje-poznámky-2024"."""
    # ▼ řešení
    return nadpis.strip().lower().replace(" ", "-")
    # ▲


def radek_tabulky(nazev: str, cena: int) -> str:
    """Jméno zarovnané vlevo na 10 znaků, cena vpravo na 6: ("Chleba", 35) → "Chleba        35". f"{x:<10}{y:>6}" """
    # ▼ řešení
    return f"{nazev:<10}{cena:>6}"
    # ▲


def spoj_cisla(n: int) -> str:
    """Spoj čísla 1..n do textu "1, 2, 3". Nápověda: ", ".join(...) – ale join chce texty, ne čísla!"""
    # ▼ řešení
    return ", ".join(str(i) for i in range(1, n + 1))
    # ▲


def prostredni_znaky(text: str) -> str:
    """Slicing: vrať text bez prvního a posledního znaku: "[ahoj]" → "ahoj". Kratší než 2 znaky → ""."""
    # ▼ řešení
    return text[1:-1]
    # ▲
