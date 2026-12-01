"""Cvičení 7 – Výjimky (try / except / else / finally, raise, vlastní výjimky)."""


class NeplatnaObjednavkaError(Exception):
    """Vlastní výjimka = třída odvozená od Exception. (Tuhle už máš hotovou.)"""


def bezpecne_na_cislo(text: str | None, vychozi: int) -> int:
    """Převeď text na číslo. Když to nejde (None, "abc", ""), vrať vychozi. Chytej ValueError a TypeError."""
    # ▼ řešení
    try:
        return int(text)
    except (ValueError, TypeError):
        return vychozi
    # ▲


def vydel(a: float, b: float) -> float:
    """Vyděl a / b. Pokud b == 0, VYHOĎ ZeroDivisionError se srozumitelnou zprávou (raise)."""
    # ▼ řešení
    if b == 0:
        raise ZeroDivisionError("Dělitel nesmí být nula.")
    return a / b
    # ▲


def over_vek(vek: int) -> int:
    """Ověř věk: pokud je < 0 nebo > 150, vyhoď ValueError. Jinak ho vrať."""
    # ▼ řešení
    if vek < 0 or vek > 150:
        raise ValueError(f"Věk musí být 0–150, ne {vek}.")
    return vek
    # ▲


def nacti_prvni_radek(cesta: str) -> str:
    """
    Vrať první řádek souboru (bez znaku konce řádku). Když soubor neexistuje (FileNotFoundError),
    vrať "SOUBOR NENALEZEN". Prázdný soubor → "". Zachyť JEN FileNotFoundError, nic jiného!
    Soubor otevři přes with open(cesta, encoding="utf-8") as f: ...
    """
    # ▼ řešení
    try:
        with open(cesta, encoding="utf-8") as f:
            return f.readline().rstrip("\r\n")
    except FileNotFoundError:
        return "SOUBOR NENALEZEN"
    # ▲


def secti_platna(polozky: list[str]) -> int:
    """Sečti položky, které jsou platná celá čísla. Neplatné přeskoč: ["1","x","2"] → 3."""
    # ▼ řešení
    soucet = 0
    for p in polozky:
        try:
            soucet += int(p)
        except ValueError:
            pass
    return soucet
    # ▲


def zkus_spustit(akce, log: list[str]) -> str:
    """
    Zavolej akce() a vrať, jak dopadla: "OK", nebo název typu výjimky (např. "ValueError").
    Do seznamu log VŽDY (i při chybě!) přidej "hotovo" – použij finally.
    Nápověda: type(ex).__name__
    """
    # ▼ řešení
    try:
        akce()
        return "OK"
    except Exception as ex:
        return type(ex).__name__
    finally:
        log.append("hotovo")
    # ▲


def objednej(zbozi: str, kusu: int) -> str:
    """Když je počet kusů ≤ 0, vyhoď NeplatnaObjednavkaError. Jinak vrať "Objednáno: 3× rohlík"."""
    # ▼ řešení
    if kusu <= 0:
        raise NeplatnaObjednavkaError(f"Nelze objednat {kusu} ks zboží {zbozi}.")
    return f"Objednáno: {kusu}× {zbozi}"
    # ▲
