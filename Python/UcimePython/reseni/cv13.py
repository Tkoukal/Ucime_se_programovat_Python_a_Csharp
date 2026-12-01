"""
Cvičení 13 – Práce se systémem: cesty, složky, soubory, datum a čas.
Moduly: pathlib (Path), os, shutil, datetime.
"""
import shutil
from datetime import date
from pathlib import Path


def sloz_cestu(slozka: str, soubor: str) -> str:
    """Spoj složku a soubor do cesty: str(Path(slozka) / soubor) – lomítko se doplní samo správně."""
    # ▼ řešení
    return str(Path(slozka) / soubor)
    # ▲


def pripona_bez_tecky(cesta: str) -> str:
    """Přípona bez tečky malými písmeny: "Foto/Dovolena.JPG" → "jpg". Bez přípony → "". (Path(...).suffix)"""
    # ▼ řešení
    return Path(cesta).suffix.lstrip(".").lower()
    # ▲


def soubory_ve_slozce(slozka: str, maska: str) -> list[str]:
    """Názvy souborů (BEZ cesty) odpovídající masce (např. "*.txt"), seřazené. Path(slozka).glob(maska), .name"""
    # ▼ řešení
    return sorted(p.name for p in Path(slozka).glob(maska) if p.is_file())
    # ▲


def velikost_slozky(slozka: str) -> int:
    """Celková velikost všech souborů VČETNĚ podsložek v bajtech. rglob("*") a p.stat().st_size"""
    # ▼ řešení
    return sum(p.stat().st_size for p in Path(slozka).rglob("*") if p.is_file())
    # ▲


def dnu_mezi(od: date, do: date) -> int:
    """Kolik dní je mezi daty (rozdíl dvou dat je timedelta, ta má .days)."""
    # ▼ řešení
    return (do - od).days
    # ▲


def je_vikend(datum: date) -> bool:
    """Je datum víkend? datum.weekday(): pondělí = 0 … neděle = 6."""
    # ▼ řešení
    return datum.weekday() >= 5
    # ▲


def domovska_slozka() -> str:
    """Cesta k domovské složce uživatele (C:\\Users\\Jmeno). Path.home()"""
    # ▼ řešení
    return str(Path.home())
    # ▲


def zalohuj_texty(zaklad: str, kdy: date) -> str:
    """
    Vytvoř ve složce `zaklad` podsložku "Zaloha_RRRRMMDD" (podle data kdy), zkopíruj do ní všechny
    soubory *.txt ze složky `zaklad` (shutil.copy2) a vrať plnou cestu k nové složce.
    """
    # ▼ řešení
    cil = Path(zaklad) / f"Zaloha_{kdy:%Y%m%d}"
    cil.mkdir(exist_ok=True)
    for soubor in Path(zaklad).glob("*.txt"):
        shutil.copy2(soubor, cil / soubor.name)
    return str(cil)
    # ▲
