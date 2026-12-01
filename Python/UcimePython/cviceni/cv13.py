"""
Cvičení 13 – Práce se systémem: cesty, složky, soubory, datum a čas.
Moduly: pathlib (Path), os, shutil, datetime.
"""
import shutil
from datetime import date
from pathlib import Path


def sloz_cestu(slozka: str, soubor: str) -> str:
    """Spoj složku a soubor do cesty: str(Path(slozka) / soubor) – lomítko se doplní samo správně."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def pripona_bez_tecky(cesta: str) -> str:
    """Přípona bez tečky malými písmeny: "Foto/Dovolena.JPG" → "jpg". Bez přípony → "". (Path(...).suffix)"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def soubory_ve_slozce(slozka: str, maska: str) -> list[str]:
    """Názvy souborů (BEZ cesty) odpovídající masce (např. "*.txt"), seřazené. Path(slozka).glob(maska), .name"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def velikost_slozky(slozka: str) -> int:
    """Celková velikost všech souborů VČETNĚ podsložek v bajtech. rglob("*") a p.stat().st_size"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def dnu_mezi(od: date, do: date) -> int:
    """Kolik dní je mezi daty (rozdíl dvou dat je timedelta, ta má .days)."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def je_vikend(datum: date) -> bool:
    """Je datum víkend? datum.weekday(): pondělí = 0 … neděle = 6."""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def domovska_slozka() -> str:
    """Cesta k domovské složce uživatele (C:\\Users\\Jmeno). Path.home()"""
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód


def zalohuj_texty(zaklad: str, kdy: date) -> str:
    """
    Vytvoř ve složce `zaklad` podsložku "Zaloha_RRRRMMDD" (podle data kdy), zkopíruj do ní všechny
    soubory *.txt ze složky `zaklad` (shutil.copy2) a vrať plnou cestu k nové složce.
    """
    raise NotImplementedError  # TODO: smaž tento řádek a napiš svůj kód
