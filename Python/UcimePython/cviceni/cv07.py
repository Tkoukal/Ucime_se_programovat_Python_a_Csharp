"""Cvičení 7 – Výjimky (try / except / else / finally, raise, vlastní výjimky)."""


class NeplatnaObjednavkaError(Exception):
    """Vlastní výjimka = třída odvozená od Exception. (Tuhle už máš hotovou.)"""


def bezpecne_na_cislo(text: str | None, vychozi: int) -> int:
    """Převeď text na číslo. Když to nejde (None, "abc", ""), vrať vychozi. Chytej ValueError a TypeError."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def vydel(a: float, b: float) -> float:
    """Vyděl a / b. Pokud b == 0, VYHOĎ ZeroDivisionError se srozumitelnou zprávou (raise)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def over_vek(vek: int) -> int:
    """Ověř věk: pokud je < 0 nebo > 150, vyhoď ValueError. Jinak ho vrať."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def nacti_prvni_radek(cesta: str) -> str:
    """
    Vrať první řádek souboru (bez znaku konce řádku). Když soubor neexistuje (FileNotFoundError),
    vrať "SOUBOR NENALEZEN". Prázdný soubor → "". Zachyť JEN FileNotFoundError, nic jiného!
    Soubor otevři přes with open(cesta, encoding="utf-8") as f: ...
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def secti_platna(polozky: list[str]) -> int:
    """Sečti položky, které jsou platná celá čísla. Neplatné přeskoč: ["1","x","2"] → 3."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def zkus_spustit(akce, log: list[str]) -> str:
    """
    Zavolej akce() a vrať, jak dopadla: "OK", nebo název typu výjimky (např. "ValueError").
    Do seznamu log VŽDY (i při chybě!) přidej "hotovo" – použij finally.
    Nápověda: type(ex).__name__
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def objednej(zbozi: str, kusu: int) -> str:
    """Když je počet kusů ≤ 0, vyhoď NeplatnaObjednavkaError. Jinak vrať "Objednáno: 3× rohlík"."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
