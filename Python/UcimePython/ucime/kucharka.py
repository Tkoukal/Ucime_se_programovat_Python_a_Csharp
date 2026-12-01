"""Kuchařka "Co potřebuji?" – hledání receptů ze souboru kucharka.txt."""
from pathlib import Path

from . import konzole as k


def nacti(cesta: Path) -> list[tuple[str, str, list[str]]]:
    recepty, nazev, klice, radky = [], None, "", []
    if not cesta.exists():
        return recepty
    for r in cesta.read_text(encoding="utf-8").splitlines():
        if r.startswith("## "):
            if nazev:
                recepty.append((nazev, klice, radky))
            nazev, klice, radky = r[3:].strip(), "", []
        elif r.startswith("@klice "):
            klice = r[7:]
        elif nazev:
            radky.append(r)
    if nazev:
        recepty.append((nazev, klice, radky))
    return recepty


def _skore(recept, slova) -> int:
    nazev, klice, radky = (k.bez_diakritiky(recept[0]), k.bez_diakritiky(recept[1]),
                           k.bez_diakritiky(" ".join(recept[2])))
    return sum((5 if s in nazev else 0) + (3 if s in klice else 0) + (1 if s in radky else 0) for s in slova)


def spust(cesta: Path, vypis_text) -> None:
    recepty = nacti(cesta)
    while True:
        k.smaz()
        k.nadpis("Kuchařka – co potřebuji?", "zelena")
        k.radek('  Napiš, co chceš udělat (např. "csv", "vybrat soubor", "spustit program", "čas").')
        k.radek('  Prázdný Enter = seznam všech receptů, "q" = zpět.', "tmavoseda")
        print()
        dotaz = k.vstup("  Hledat: ")
        if dotaz.lower() == "q":
            return
        slova = k.bez_diakritiky(dotaz).split()
        nalezene = sorted(((r, _skore(r, slova)) for r in recepty), key=lambda x: -x[1])
        nalezene = [r for r, s in nalezene if not slova or s > 0]
        if not nalezene:
            k.chyba("Nic jsem nenašel. Zkus jiné slovo (bez diakritiky to funguje taky).")
            k.pokracuj()
            continue
        print()
        for i, r in enumerate(nalezene, start=1):
            k.radek(f"  {i:2}) {r[0]}", "bila" if i == 1 and slova else "seda")
        print()
        volba = k.vstup("  Číslo receptu (Enter = zpět na hledání): ")
        if volba.isdigit() and 1 <= int(volba) <= len(nalezene):
            nazev, _, radky = nalezene[int(volba) - 1]
            k.smaz()
            k.nadpis(nazev, "zelena")
            print()
            vypis_text(radky)
            k.pokracuj()
