"""
Cvičení 11 – Soubory, CSV a JSON (moduly csv a json, with open(...)).
Ukázková data: data/produkty.csv (oddělovač ';', desetinná ČÁRKA, první řádek = hlavička).
Soubory vždy otevírej s encoding="utf-8", u CSV ještě newline="".
"""
import csv
import json
from dataclasses import asdict
from datetime import date

from spolecne import Produkt


def pocet_radku(cesta: str) -> int:
    """Počet NEPRÁZDNÝCH řádků v textovém souboru."""
    # ▼ řešení
    with open(cesta, encoding="utf-8") as f:
        return sum(1 for radek in f if radek.strip())
    # ▲


def cena_z_textu(text: str) -> float:
    """Pomocná funkce (hotová): "4,90" → 4.9"""
    return float(text.replace(",", "."))


def nacti_csv(cesta: str) -> list[Produkt]:
    """
    Načti CSV se sloupci Nazev;Kategorie;Cena;Skladem (hlavičku přeskoč).
    csv.reader(f, delimiter=";"), cena přes cena_z_textu, prázdné řádky přeskoč.
    """
    # ▼ řešení
    produkty = []
    with open(cesta, encoding="utf-8", newline="") as f:
        reader = csv.reader(f, delimiter=";")
        next(reader)                               # hlavička
        for radek in reader:
            if not radek:
                continue
            nazev, kategorie, cena, skladem = radek
            produkty.append(Produkt(nazev.strip(), kategorie.strip(), cena_z_textu(cena), int(skladem)))
    return produkty
    # ▲


def uloz_csv(cesta: str, produkty: list[Produkt]) -> None:
    """Ulož produkty ve STEJNÉM formátu (hlavička "Nazev;Kategorie;Cena;Skladem", cena s čárkou "4,90")."""
    # ▼ řešení
    with open(cesta, "w", encoding="utf-8", newline="") as f:
        writer = csv.writer(f, delimiter=";")
        writer.writerow(["Nazev", "Kategorie", "Cena", "Skladem"])
        for p in produkty:
            writer.writerow([p.nazev, p.kategorie, f"{p.cena:.2f}".replace(".", ","), p.skladem])
    # ▲


def pridej_do_logu(cesta: str, kdy: date, zprava: str) -> None:
    """Připiš na konec souboru řádek "[2026-01-05] zprava" (soubor nemusí existovat). Režim "a" = append."""
    # ▼ řešení
    with open(cesta, "a", encoding="utf-8") as f:
        f.write(f"[{kdy:%Y-%m-%d}] {zprava}\n")
    # ▲


def na_json(produkt: Produkt) -> str:
    """Převeď produkt na JSON text. dataclasses.asdict + json.dumps(..., ensure_ascii=False)."""
    # ▼ řešení
    return json.dumps(asdict(produkt), ensure_ascii=False)
    # ▲


def z_json(text: str) -> Produkt:
    """Převeď JSON text zpět na produkt: json.loads → dict → Produkt(**slovnik)."""
    # ▼ řešení
    return Produkt(**json.loads(text))
    # ▲


def pocet_chybnych_radku(cesta: str) -> int:
    """
    Projdi CSV a vrať počet řádků, které NEJDOU převést (špatná cena / počet / jiný počet sloupců).
    Hlavičku nepočítej. data/produkty_chybne.csv obsahuje schválně pokažené řádky.
    """
    # ▼ řešení
    chyb = 0
    with open(cesta, encoding="utf-8", newline="") as f:
        reader = csv.reader(f, delimiter=";")
        next(reader)
        for radek in reader:
            if not radek:
                continue
            try:
                if len(radek) != 4:
                    raise ValueError("špatný počet sloupců")
                cena_z_textu(radek[2])
                int(radek[3])
            except ValueError:
                chyb += 1
    return chyb
    # ▲
