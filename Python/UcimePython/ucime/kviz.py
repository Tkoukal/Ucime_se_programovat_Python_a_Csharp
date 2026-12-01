"""Kvízy a opakování metodou Leitnerových krabiček."""
import random

from . import konzole as k
from .zvyraznovac import vypis_blok


def vypis_zadani(zadani: list[str]) -> None:
    kod, v_kodu = [], False
    for r in zadani:
        if r == "```":
            if v_kodu:
                vypis_blok(kod, -1, "   ")
                kod = []
            v_kodu = not v_kodu
            continue
        if v_kodu:
            kod.append(r)
        else:
            k.formatovany_radek(r, "bila", "  ")
    if kod:
        vypis_blok(kod, -1, "   ")


def poloz(otazka, postup, kontext: str, poradi: int, celkem: int):
    """Vrací True/False, nebo None při Esc."""
    k.smaz()
    k.nadpis(f"Kvíz › {kontext}   ({poradi}/{celkem})", "fialova")
    print()
    vypis_zadani(otazka.zadani)
    print()
    moznosti = random.sample(otazka.moznosti, len(otazka.moznosti))   # zamíchat
    for i, (text, _) in enumerate(moznosti):
        print(k.barva(f"   {chr(65 + i)}) ", "bila") + k.formatuj(text))
    print()
    k.radek("Odpověz písmenem (Esc = konec kvízu)", "tmavoseda")
    while True:
        klavesa = k.klavesa()
        if klavesa == "esc":
            return None
        if len(klavesa) == 1 and 0 <= ord(klavesa.upper()) - 65 < len(moznosti):
            volba = ord(klavesa.upper()) - 65
            break

    spravne = moznosti[volba][1]
    postup.otazka(otazka.id).zaznamenej(spravne)
    postup.uloz()
    print()
    if spravne:
        k.uspech("Správně!")
    else:
        idx = next(i for i, m in enumerate(moznosti) if m[1])
        k.chyba(f"Špatně. Správná odpověď je {chr(65 + idx)}) {moznosti[idx][0]}")
    if otazka.vysvetleni:
        print()
        k.formatovany_radek("📘 " + otazka.vysvetleni, "seda", "   ")
    k.pokracuj()
    return spravne


def spust(lekce, postup) -> None:
    if lekce.otazky:
        _vyhodnot([(o, lekce.nazev) for o in lekce.otazky], postup)


def opakovani(lekce_seznam, postup) -> None:
    kandidati = [(o, l.nazev) for l in lekce_seznam if l.cislo in postup.proctena_teorie for o in l.otazky]
    if not kandidati:
        k.smaz()
        k.info("Opakovat se dá jen z lekcí, které už máš otevřené. Nejdřív si projdi aspoň jednu lekci.")
        k.pokracuj()
        return
    vyber = [x for x in kandidati if postup.otazka(x[0].id).je_k_opakovani()]
    random.shuffle(vyber)
    vyber.sort(key=lambda x: (postup.otazka(x[0].id).krabicka, -postup.otazka(x[0].id).spatne))
    vyber = vyber[:10]
    if not vyber:
        k.smaz()
        k.uspech("Pro dnešek máš všechno zopakované! 🎉")
        k.info("Chceš přesto procvičovat? [Enter] ano, [Esc] ne")
        if k.klavesa() == "esc":
            return
        vyber = random.sample(kandidati, min(10, len(kandidati)))
    _vyhodnot(vyber, postup)


def _vyhodnot(otazky, postup) -> None:
    spravne = polozeno = 0
    chybne = []
    for i, (otazka, nazev) in enumerate(otazky, start=1):
        vysledek = poloz(otazka, postup, nazev, i, len(otazky))
        if vysledek is None:
            break
        polozeno += 1
        if vysledek:
            spravne += 1
        else:
            chybne.append(nazev)
    if polozeno == 0:
        return
    k.smaz()
    k.nadpis("Výsledek kvízu", "fialova")
    print()
    print("  Správně: " + k.progress_bar(spravne, polozeno) + f"  ({spravne}/{polozeno})")
    print()
    if spravne == polozeno:
        k.uspech("Perfektní! 🏆")
    else:
        k.info("Na tyhle lekce se ještě podívej:")
        for nazev in dict.fromkeys(chybne):
            k.radek("   • " + nazev, "zluta")
        k.tip("Chybné otázky se ti v Opakování ukážou znovu dřív než ty, které umíš.")
    k.pokracuj()
