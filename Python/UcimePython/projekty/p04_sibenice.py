"""Projekt 4 – Šibenice. Procvičí: řetězce, set, while, podmínky."""
import random

SLOVA = ["programátor", "proměnná", "výjimka", "debugger", "slovník", "funkce", "třída", "databáze"]
ZIVOTU = 7
OBRAZKY = ["", "  |", "  |\n  O", "  |\n  O\n  |", "  |\n  O\n /|", "  |\n  O\n /|\\",
           "  |\n  O\n /|\\\n /", "  |\n  O\n /|\\\n / \\"]


def zobraz(slovo: str, uhodnute: set[str]) -> str:
    return " ".join(z if z in uhodnute else "_" for z in slovo)


def main() -> None:
    slovo = random.choice(SLOVA)
    uhodnute: set[str] = set()
    spatne: set[str] = set()
    print("=== ŠIBENICE ===")
    while len(spatne) < ZIVOTU:
        print("\n" + OBRAZKY[len(spatne)])
        print(f"\nSlovo: {zobraz(slovo, uhodnute)}")
        print(f"Životy: {'♥' * (ZIVOTU - len(spatne))}   špatně: {' '.join(sorted(spatne))}")
        if all(z in uhodnute for z in slovo):
            print(f"🎉 Vyhrál jsi! Slovo bylo '{slovo}'.")
            return
        pismeno = input("Písmeno: ").strip().lower()
        if len(pismeno) != 1 or not pismeno.isalpha():
            print("Zadej jedno písmeno.")
        elif pismeno in uhodnute or pismeno in spatne:
            print("To už jsi zkoušel.")
        elif pismeno in slovo:
            uhodnute.add(pismeno)
        else:
            spatne.add(pismeno)
    print("\n" + OBRAZKY[-1])
    print(f"Prohrál jsi. Slovo bylo '{slovo}'.")


if __name__ == "__main__":
    main()
