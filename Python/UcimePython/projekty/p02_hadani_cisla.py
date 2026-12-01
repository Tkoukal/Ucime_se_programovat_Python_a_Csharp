"""Projekt 2 – Hádání čísla. Procvičí: random, while, počítání, podmínky."""
import random

OBTIZNOSTI = {"1": 10, "2": 100, "3": 1000}


def main() -> None:
    print("=== HÁDÁNÍ ČÍSLA ===")
    volba = input("Obtížnost: 1) 1–10  2) 1–100  3) 1–1000 : ").strip()
    maximum = OBTIZNOSTI.get(volba, 100)
    tajne = random.randint(1, maximum)
    pokusy = 0
    print(f"Myslím si číslo od 1 do {maximum}. Hádej!")
    while True:
        text = input("Tvůj tip: ").strip()
        if not text.isdigit():
            print("Zadej celé kladné číslo.")
            continue
        tip = int(text)
        pokusy += 1
        if tip < tajne:
            print("Víc ↑")
        elif tip > tajne:
            print("Míň ↓")
        else:
            print(f"🎉 Uhodl jsi to na {pokusy}. pokus!")
            break


if __name__ == "__main__":
    main()
