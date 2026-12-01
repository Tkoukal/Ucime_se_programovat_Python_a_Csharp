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
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def cena_z_textu(text: str) -> float:
    """Pomocná funkce (hotová): "4,90" → 4.9"""
    return float(text.replace(",", "."))


def nacti_csv(cesta: str) -> list[Produkt]:
    """
    Načti CSV se sloupci Nazev;Kategorie;Cena;Skladem (hlavičku přeskoč).
    csv.reader(f, delimiter=";"), cena přes cena_z_textu, prázdné řádky přeskoč.
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def uloz_csv(cesta: str, produkty: list[Produkt]) -> None:
    """Ulož produkty ve STEJNÉM formátu (hlavička "Nazev;Kategorie;Cena;Skladem", cena s čárkou "4,90")."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def pridej_do_logu(cesta: str, kdy: date, zprava: str) -> None:
    """Připiš na konec souboru řádek "[2026-01-05] zprava" (soubor nemusí existovat). Režim "a" = append."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def na_json(produkt: Produkt) -> str:
    """Převeď produkt na JSON text. dataclasses.asdict + json.dumps(..., ensure_ascii=False)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def z_json(text: str) -> Produkt:
    """Převeď JSON text zpět na produkt: json.loads → dict → Produkt(**slovnik)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def pocet_chybnych_radku(cesta: str) -> int:
    """
    Projdi CSV a vrať počet řádků, které NEJDOU převést (špatná cena / počet / jiný počet sloupců).
    Hlavičku nepočítej. data/produkty_chybne.csv obsahuje schválně pokažené řádky.
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
