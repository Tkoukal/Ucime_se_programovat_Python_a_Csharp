"""Projekt 1 – Kalkulačka. Procvičí: input, převod na číslo, match, ošetření dělení nulou."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))   # aby šel soubor spustit i samostatně
from projekty.katalog import nacti_cislo   # noqa: E402


def vypocitej(a: float, operace: str, b: float) -> float:
    match operace:
        case "+":
            return a + b
        case "-":
            return a - b
        case "*":
            return a * b
        case "/":
            if b == 0:
                raise ZeroDivisionError("Nulou dělit nelze.")
            return a / b
        case _:
            raise ValueError(f"Neznámá operace '{operace}'.")


def main() -> None:
    print("=== KALKULAČKA ===  (operace + - * /, 'konec' = konec)")
    while True:
        a = nacti_cislo("První číslo: ")
        operace = input("Operace: ").strip()
        if operace.lower() == "konec":
            break
        b = nacti_cislo("Druhé číslo: ")
        try:
            vysledek = vypocitej(a, operace, b)
            print(f"{a:g} {operace} {b:g} = {vysledek:g}\n")
        except (ZeroDivisionError, ValueError) as ex:
            print(f"Chyba: {ex}\n")
        if input("Další výpočet? (a/n) ").strip().lower() != "a":
            break


if __name__ == "__main__":
    main()
