"""Projekt 6 – Evidence výdajů. Procvičí: CSV, dataclass, defaultdict, sorted, validace vstupu, JSON export."""
import csv
import json
import shutil
import sys
from collections import defaultdict
from dataclasses import dataclass
from datetime import date, datetime
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))   # aby šel soubor spustit i samostatně
from spolecne import data_cesta                                 # noqa: E402

# Pracujeme s kopií v domovské složce, aby se ukázková data nepřepsala.
SOUBOR = Path.home() / "UcimePython_vydaje.csv"


@dataclass
class Vydaj:
    datum: date
    kategorie: str
    popis: str
    castka: float


def cz(cislo: float) -> str:
    """1234.5 → '1 234,50'"""
    return f"{cislo:,.2f}".replace(",", " ").replace(".", ",")


def nacti(cesta: Path) -> list[Vydaj]:
    vydaje = []
    with open(cesta, encoding="utf-8", newline="") as f:
        for i, radek in enumerate(csv.DictReader(f, delimiter=";"), start=2):
            try:
                vydaje.append(Vydaj(date.fromisoformat(radek["Datum"]), radek["Kategorie"],
                                    radek["Popis"], float(radek["Castka"].replace(",", "."))))
            except (ValueError, KeyError, AttributeError) as ex:
                print(f"Řádek {i} přeskočen: {ex}")
    return vydaje


def uloz(cesta: Path, vydaje: list[Vydaj]) -> None:
    with open(cesta, "w", encoding="utf-8", newline="") as f:
        w = csv.writer(f, delimiter=";")
        w.writerow(["Datum", "Kategorie", "Popis", "Castka"])
        for v in sorted(vydaje, key=lambda v: v.datum):
            w.writerow([v.datum.isoformat(), v.kategorie, v.popis, f"{v.castka:.2f}".replace(".", ",")])


def soucty_podle(vydaje: list[Vydaj], klic) -> dict:
    soucty = defaultdict(float)
    for v in vydaje:
        soucty[klic(v)] += v.castka
    return dict(soucty)


def nacti_vydaj() -> Vydaj | None:
    try:
        datum = datetime.strptime(input("Datum (d.m.rrrr, Enter = dnes): ").strip() or date.today().strftime("%d.%m.%Y"),
                                  "%d.%m.%Y").date()
        kategorie = input("Kategorie: ").strip().capitalize() or "Ostatní"
        popis = input("Popis: ").strip()
        castka = float(input("Částka: ").strip().replace(",", "."))
        if castka <= 0:
            raise ValueError("částka musí být kladná")
        return Vydaj(datum, kategorie, popis, castka)
    except ValueError as ex:
        print(f"Neplatný údaj ({ex}), výdaj nepřidán.")
        return None


def main() -> None:
    if not SOUBOR.exists():
        shutil.copy(data_cesta("vydaje.csv"), SOUBOR)
    vydaje = nacti(SOUBOR)
    while True:
        print(f"\n=== EVIDENCE VÝDAJŮ ===  ({len(vydaje)} záznamů, soubor {SOUBOR})")
        print(" 1) Vypsat všechny   2) Součty podle kategorií   3) Součty podle měsíců")
        print(" 4) Přidat výdaj     5) Nejdražší 3 výdaje        6) Export do JSON   0) Uložit a konec")
        volba = input("> ").strip()
        if volba == "1":
            print(f"{'Datum':<12}{'Kategorie':<12}{'Popis':<20}{'Částka':>12}")
            print("-" * 56)
            for v in sorted(vydaje, key=lambda v: v.datum):
                print(f"{v.datum:%d.%m.%Y}  {v.kategorie:<12}{v.popis:<20}{cz(v.castka):>12}")
            print("-" * 56)
            print(f"{'CELKEM':<44}{cz(sum(v.castka for v in vydaje)):>12}")
        elif volba == "2":
            celkem = sum(v.castka for v in vydaje) or 1
            for kat, suma in sorted(soucty_podle(vydaje, lambda v: v.kategorie).items(), key=lambda kv: -kv[1]):
                print(f"{kat:<10} {cz(suma):>12} Kč  {'█' * int(suma / celkem * 40)}")
        elif volba == "3":
            for (rok, mesic), suma in sorted(soucty_podle(vydaje, lambda v: (v.datum.year, v.datum.month)).items()):
                print(f"{mesic:02}/{rok}  {cz(suma):>12} Kč")
        elif volba == "4":
            if novy := nacti_vydaj():
                vydaje.append(novy)
                print("Přidáno.")
        elif volba == "5":
            for v in sorted(vydaje, key=lambda v: v.castka, reverse=True)[:3]:
                print(f"  {cz(v.castka)} Kč – {v.popis} ({v.datum:%d.%m.%Y})")
        elif volba == "6":
            cil = SOUBOR.with_suffix(".json")
            prehled = {"celkem": round(sum(v.castka for v in vydaje), 2),
                       "podle_kategorii": {k: round(s, 2) for k, s in soucty_podle(vydaje, lambda v: v.kategorie).items()}}
            cil.write_text(json.dumps(prehled, ensure_ascii=False, indent=2), encoding="utf-8")
            print(f"Uloženo do {cil}")
        elif volba in ("0", "q"):
            uloz(SOUBOR, vydaje)
            print("Uloženo.")
            return


if __name__ == "__main__":
    main()
