"""Cvičení 6 – Práce s textem (metody str, slicing, f-stringy, join)."""


def pocet_samohlasek(text: str) -> int:
    """Počet samohlásek (a e i o u y + á é ě í ó ú ů ý), velikost písmen nehraje roli."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def je_palindrom(text: str) -> bool:
    """Je text palindrom? Ignoruj mezery a velikost písmen ("Jelenovi pivo nelej" → True). Nápověda: [::-1]"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def inicialy(cele_jmeno: str) -> str:
    """Iniciály: "Jan Amos Komenský" → "J. A. K." (split() bez parametru zvládne i víc mezer)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def obracena_slova(veta: str) -> str:
    """Obrať pořadí slov: "ahoj jak se máš" → "máš se jak ahoj"."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def cenzura(text: str, slovo: str) -> str:
    """Nahraď každý výskyt slova hvězdičkami stejné délky: ("to je blbost", "blbost") → "to je ******"."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def na_nazev_souboru(nadpis: str) -> str:
    """Oříznout mezery na krajích, malá písmena, mezery → pomlčky: "  Moje Poznámky 2024 " → "moje-poznámky-2024"."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def radek_tabulky(nazev: str, cena: int) -> str:
    """Jméno zarovnané vlevo na 10 znaků, cena vpravo na 6: ("Chleba", 35) → "Chleba        35". f"{x:<10}{y:>6}" """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def spoj_cisla(n: int) -> str:
    """Spoj čísla 1..n do textu "1, 2, 3". Nápověda: ", ".join(...) – ale join chce texty, ne čísla!"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def prostredni_znaky(text: str) -> str:
    """Slicing: vrať text bez prvního a posledního znaku: "[ahoj]" → "ahoj". Kratší než 2 znaky → ""."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
