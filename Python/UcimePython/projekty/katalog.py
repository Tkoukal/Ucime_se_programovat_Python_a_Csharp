"""
Mini-projekty od nejlehčího po nejtěžší. Každý procvičí to, co ses naučil v lekcích.
Postup: přečti si zadání → zkus program napsat SÁM (nový soubor → Set as Startup File → F5)
→ teprve potom se podívej na vzorové řešení v této složce a spusť ho pro porovnání.
Každý projekt jde spustit i samostatně: pravým na soubor → Set as Startup File → F5.
"""
import importlib

from ucime import konzole as k

# (název, po lekci, obtížnost 1–5, zadání, modul)
SEZNAM = [
    ("Kalkulačka", "1–2", 1, [
        "Program se zeptá na dvě čísla a operaci (+ - * /) a vypíše výsledek.",
        "- načítání vstupu: `input()`, převod `float(...)`",
        "- rozhodování podle operace: `match` nebo `if / elif`",
        "- dělení nulou ošetři hláškou",
        'Bonus: opakuj výpočty, dokud uživatel nenapíše "konec".'], "p01_kalkulacka"),
    ("Hádání čísla", "3", 1, [
        'Počítač si myslí číslo 1–100, ty hádáš. Po každém pokusu řekne "víc" nebo "míň".',
        "- náhodné číslo: `random.randint(1, 100)`",
        "- cyklus `while`, dokud neuhodneš; počítej pokusy",
        "Bonus: obtížnost (1–10 / 1–100 / 1–1000) a nejlepší skóre."], "p02_hadani_cisla"),
    ("Převodník jednotek", "5", 2, [
        "Menu s převody: km↔míle, °C↔°F, kg↔libry. Každý převod = vlastní funkce.",
        "- funkce s parametry a návratovou hodnotou",
        "- funkce `nacti_cislo(vyzva)`, která se ptá, dokud nedostane číslo (try/except)",
        "- převody ve slovníku: přidání nového = jeden řádek"], "p03_prevodnik"),
    ("Šibenice", "4 + 6", 2, [
        "Hra se slovy: program vybere slovo, ty hádáš písmena, máš 7 životů.",
        "- seznam slov, `set` uhodnutých písmen",
        "- vykreslení slova jako `k _ č _ a`",
        "- práce s řetězci: `lower`, `in`, `join`"], "p04_sibenice"),
    ("Správce úkolů (TODO list)", "4 + 9", 3, [
        "Konzolový seznam úkolů: přidat, vypsat, označit hotové, smazat.",
        "- `@dataclass Ukol` (text, hotovo, vytvoreno) a seznam úkolů",
        "- menu v cyklu, ošetření špatného čísla",
        "- uložení do JSON při ukončení a načtení při startu"], "p05_spravce_ukolu"),
    ("Evidence výdajů (CSV + statistiky)", "10 + 11", 4, [
        "Načti data/vydaje.csv, vypiš tabulku, součty podle kategorií a měsíců, přidej nový výdaj a ulož.",
        "- čtení/zápis CSV s českým formátem čísel",
        "- `defaultdict`, `sorted(key=…)`, `sum`",
        "- validace vstupu (datum `datetime.strptime`, částka)",
        "- export přehledu do JSON"], "p06_evidence_vydaju"),
    ("Knihovna v XML", "12", 4, [
        "Správa knih uložených v XML: výpis, hledání podle autora/názvu, přidání a smazání knihy.",
        "- `ElementTree`: `parse`, `iter`, `findtext`, `SubElement`, `remove`, `write`",
        "- hledání bez ohledu na velikost písmen a diakritiku",
        "- soubor se ukládá do domovské složky (originál v data/ zůstane netknutý)"], "p07_knihovna_xml"),
    ("Průzkumník složek", "13", 5, [
        'Konzolový "Total Commander": procházení složek, velikosti, hledání souborů, otevření souboru.',
        "- `pathlib`: `iterdir`, `rglob`, `stat`",
        "- výpočet velikosti složky, ošetření `PermissionError`",
        "- otevření souboru výchozí aplikací Windows: `os.startfile(cesta)`"], "p08_pruzkumnik"),
]


def menu() -> None:
    from ucime.lekcovnik import vypis_text
    while True:
        k.smaz()
        k.nadpis("Projekty – od nejlehčího po nejtěžší", "zelena")
        k.radek("  Každý projekt si nejdřív zkus napsat SÁM. Pak spusť vzorové řešení a porovnej.", "tmavoseda")
        print()
        for i, (nazev, po_lekci, obtiznost, _, _) in enumerate(SEZNAM, start=1):
            print(k.barva(f"  {i}) ", "bila") + k.barva(f"{nazev:<36}", "zluta")
                  + k.barva("★" * obtiznost + "☆" * (5 - obtiznost), "oranzova")
                  + k.barva(f"   po lekci {po_lekci}", "tmavoseda"))
        print()
        k.radek("  Okenní (GUI) programy najdeš v hlavním menu pod volbou 7.", "tmavoseda")
        print()
        volba = k.vstup("  Číslo projektu (Enter = zpět): ")
        if not volba.isdigit() or not 1 <= int(volba) <= len(SEZNAM):
            return
        nazev, _, _, zadani, modul = SEZNAM[int(volba) - 1]
        k.smaz()
        k.nadpis(f"Projekt: {nazev}", "zelena")
        print()
        vypis_text(zadani)
        print()
        k.radek(f"  Vzorové řešení: projekty/{modul}.py", "tmavoseda")
        print()
        k.radek("  [S] spustit vzorové řešení   [Enter] zpět", "tmavoseda")
        if k.klavesa() != "s":
            continue
        k.smaz()
        try:
            importlib.import_module(f"projekty.{modul}").main()
        except (EOFError, KeyboardInterrupt):
            print()
        except Exception as ex:    # noqa: BLE001 – pojistka: výuková aplikace poběží dál
            k.chyba(f"Projekt spadl: {type(ex).__name__}: {ex}")
        k.pokracuj("Projekt skončil. Pokračuj libovolnou klávesou…")


def nacti_cislo(vyzva: str) -> float:
    """Společná pomůcka pro projekty: ptá se, dokud uživatel nezadá platné číslo (přijme i čárku)."""
    while True:
        text = input(vyzva).strip().replace(",", ".")
        try:
            return float(text)
        except ValueError:
            print("To není číslo, zkus to znovu.")
