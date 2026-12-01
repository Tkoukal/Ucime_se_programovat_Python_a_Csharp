"""Projekt 3 – Převodník jednotek. Procvičí: funkce, slovník funkcí, opakované čtení čísla."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))   # aby šel soubor spustit i samostatně
from projekty.katalog import nacti_cislo   # noqa: E402


def km_na_mile(km: float) -> float:
    return km * 0.621371


def mile_na_km(mile: float) -> float:
    return mile / 0.621371


def c_na_f(c: float) -> float:
    return c * 9 / 5 + 32


def f_na_c(f: float) -> float:
    return (f - 32) * 5 / 9


def kg_na_libry(kg: float) -> float:
    return kg * 2.20462


def libry_na_kg(lb: float) -> float:
    return lb / 2.20462


# Nový převod = jeden řádek ve slovníku. (Tomu se říká "otevřené pro rozšíření" – lekce 20.)
PREVODY = {
    "1": ("km → míle", "km", "mi", km_na_mile),
    "2": ("míle → km", "mi", "km", mile_na_km),
    "3": ("°C → °F", "°C", "°F", c_na_f),
    "4": ("°F → °C", "°F", "°C", f_na_c),
    "5": ("kg → libry", "kg", "lb", kg_na_libry),
    "6": ("libry → kg", "lb", "kg", libry_na_kg),
}


def main() -> None:
    while True:
        print("\n=== PŘEVODNÍK ===")
        for klic, (popis, *_ ) in PREVODY.items():
            print(f" {klic}) {popis}")
        print(" 0) Konec")
        volba = input("> ").strip()
        if volba == "0":
            return
        if volba not in PREVODY:
            print("Neznámá volba.")
            continue
        popis, z, na, funkce = PREVODY[volba]
        hodnota = nacti_cislo(f"Hodnota v {z}: ")
        print(f"{hodnota:g} {z} = {funkce(hodnota):.2f} {na}")


if __name__ == "__main__":
    main()
