"""Načítání lekcí z textových souborů (stejný formát jako C# verze)."""
from pathlib import Path

from .model import Krok, Lekce, Otazka, Sekce
from . import konzole as k


def nacti_vse(slozka: Path) -> list[Lekce]:
    lekce = []
    for soubor in sorted(slozka.glob("*.txt")):
        if soubor.name.startswith("_"):
            continue
        try:
            cislo = int(soubor.name.split("_")[0])
        except ValueError:
            continue
        try:
            lekce.append(nacti(cislo, soubor.read_text(encoding="utf-8").splitlines()))
        except Exception as ex:  # chybná lekce nesmí shodit celou aplikaci
            k.chyba(f"Lekci {soubor.name} se nepodařilo načíst: {ex}")
    return lekce


def _direktiva(radek: str) -> tuple[str, str]:
    klic, _, hodnota = radek[1:].partition(" ")
    return klic.lower(), hodnota.strip()


def _krok(text: str) -> Krok:
    casti = text.split("|", 3)
    if len(casti) < 4:
        raise ValueError(f"Krok musí mít 4 části oddělené '|': {text}")
    promenne = []
    for p in casti[1].split(";"):
        nazev, rovna, hodnota = p.partition("=")
        if rovna and nazev.strip():
            promenne.append((nazev.strip(), hodnota.strip()))
    return Krok(int(casti[0].strip()), promenne, casti[2].strip().replace("\\n", "\n"), casti[3].strip())


def nacti(cislo: int, radky: list[str]) -> Lekce:
    lekce = Lekce(cislo)
    sekce: Sekce | None = None
    otazka: Otazka | None = None
    v_kodu = False
    citac = 0

    for surovy in radky:
        radek = surovy.rstrip("\r")

        if v_kodu:
            if radek.strip() == "```":
                v_kodu = False
                if sekce.typ in ("TEORIE", "TIP", "CVICENI"):
                    sekce.radky.append("```")
                elif otazka:
                    otazka.zadani.append("```")
                continue
            if sekce.typ == "UKAZKA":
                sekce.kod.append(radek)
            elif sekce.typ == "KVIZ" and otazka:
                otazka.zadani.append(radek)
            else:
                sekce.radky.append(radek)
            continue

        if radek.strip().startswith("```"):
            v_kodu = True
            if sekce and sekce.typ in ("TEORIE", "TIP", "CVICENI"):
                sekce.radky.append("```")
            elif sekce and sekce.typ == "KVIZ" and otazka:
                otazka.zadani.append("```")
            continue

        if sekce is None and radek.startswith("@"):
            klic, hodnota = _direktiva(radek)
            if klic in ("nazev", "popis", "uroven"):
                setattr(lekce, klic, hodnota)
            continue

        if radek.startswith("==="):
            hlavicka = radek.strip("= ")
            typ, _, nadpis = hlavicka.partition(" ")
            typ = typ.upper()
            if typ not in ("TEORIE", "TIP", "UKAZKA", "KVIZ", "CVICENI"):
                raise ValueError(f"Neznámý typ sekce '{typ}'")
            sekce = Sekce(typ, nadpis.strip())
            lekce.sekce.append(sekce)
            otazka = None
            continue

        if sekce is None:
            continue
        if sekce.typ in ("TEORIE", "TIP"):
            sekce.radky.append(radek)
        elif sekce.typ == "UKAZKA":
            if radek.startswith(">"):
                sekce.kroky.append(_krok(radek[1:]))
        elif sekce.typ == "KVIZ":
            if radek.startswith("? "):
                citac += 1
                otazka = Otazka(f"{cislo:02}-{citac}", [radek[2:]])
                sekce.otazky.append(otazka)
            elif otazka and radek.startswith("+ "):
                otazka.moznosti.append((radek[2:], True))
            elif otazka and radek.startswith("- "):
                otazka.moznosti.append((radek[2:], False))
            elif otazka and radek.startswith("! "):
                otazka.vysvetleni = radek[2:]
            elif otazka and radek:
                otazka.zadani.append(radek)
        elif sekce.typ == "CVICENI":
            if radek.startswith("@"):
                klic, hodnota = _direktiva(radek)
                if klic == "soubor":
                    sekce.soubor = hodnota
                elif klic == "kontrola" and hodnota.isdigit():
                    sekce.kontrola = lekce.kontrola = int(hodnota)
            else:
                sekce.radky.append(radek)

    for s in lekce.sekce:
        while s.radky and not s.radky[-1].strip():
            s.radky.pop()
        while s.radky and not s.radky[0].strip():
            s.radky.pop(0)
    return lekce
