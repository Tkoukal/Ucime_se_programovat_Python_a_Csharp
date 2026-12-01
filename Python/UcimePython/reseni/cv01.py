"""
Cvičení 1 – Proměnné, typy, výpis do konzole.

Každá funkce má popis, co má dělat. Smaž řádek "raise NotImplementedError"
a napiš místo něj svůj kód. Pak spusť aplikaci (F5) → 4) Kontrola cvičení → 1.
"""


def soucet(a: int, b: int) -> int:
    """Vrať součet čísel a a b."""
    # ▼ řešení
    return a + b
    # ▲


def prumer_tri(a: float, b: float, c: float) -> float:
    """Vrať průměr tří čísel."""
    # ▼ řešení
    return (a + b + c) / 3
    # ▲


def pozdrav(jmeno: str) -> str:
    """Vrať pozdrav ve tvaru "Ahoj, Petře!" pro jmeno = "Petře". Použij f-string: f"...{jmeno}..."."""
    # ▼ řešení
    return f"Ahoj, {jmeno}!"
    # ▲


def na_cislo(text: str) -> int:
    """Převeď text na celé číslo ("42" → 42). Použij int(...)."""
    # ▼ řešení
    return int(text)
    # ▲


def celsius_na_fahrenheit(celsius: float) -> float:
    """Převeď stupně Celsia na Fahrenheity: F = C * 9 / 5 + 32."""
    # ▼ řešení
    return celsius * 9 / 5 + 32
    # ▲


def vypis_vizitku(jmeno: str, vek: int) -> None:
    """
    Vypiš (print) DVA řádky:
        Jméno: {jmeno}
        Věk: {vek}
    """
    # ▼ řešení
    print(f"Jméno: {jmeno}")
    print(f"Věk: {vek}")
    # ▲


def deleni_se_zbytkem(a: int, b: int) -> str:
    """Vrať text "17 / 5 = 3 zbytek 2". Celočíselné dělení je //, zbytek je %."""
    # ▼ řešení
    return f"{a} / {b} = {a // b} zbytek {a % b}"
    # ▲
