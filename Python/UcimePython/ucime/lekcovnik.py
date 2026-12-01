"""Zobrazení lekce: teorie → ukázky → kvíz → cvičení."""
from . import konzole as k
from . import kviz
from .prehravac import prehraj, _oddel_vysvetleni
from .zvyraznovac import vypis_blok


def vypis_text(radky: list[str]) -> None:
    kod, v_kodu = [], False
    for r in radky:
        if r == "```":
            if v_kodu:
                vypis_blok(kod, -1, "  ")
                kod = []
            v_kodu = not v_kodu
            continue
        if v_kodu:
            kod.append(r)
        elif r.startswith("# "):
            print()
            k.radek("  " + r[2:].upper(), "azurova")
        elif r.startswith("- "):
            k.odrazka(r[2:])
        elif r.startswith("! "):
            k.formatovany_radek("⚠ " + r[2:], "cervena", "  ")
        else:
            k.formatovany_radek(r, "seda", "  ")
    if kod:
        vypis_blok(kod, -1, "  ")


IKONY = {"TEORIE": ("📖", "seda", "Teorie"), "TIP": ("💡", "oranzova", "Tip pro Visual Studio"),
         "UKAZKA": ("▶ ", "zelena", "Ukázka"), "KVIZ": ("❓", "fialova", "Kvíz"), "CVICENI": ("✍ ", "zluta", "Cvičení")}


def otevri(lekce, postup, spust_kontrolu) -> None:
    postup.posledni_lekce = lekce.cislo
    if lekce.cislo not in postup.proctena_teorie:
        postup.proctena_teorie.append(lekce.cislo)
    postup.uloz()

    while True:
        k.smaz()
        k.nadpis(f"Lekce {lekce.cislo}: {lekce.nazev}")
        if lekce.popis:
            k.formatovany_radek(lekce.popis, "tmavoazurova", "  ")
        print()
        for i, s in enumerate(lekce.sekce, start=1):
            ikona, barva, typ = IKONY[s.typ]
            if s.typ == "KVIZ":
                typ = f"Kvíz ({len(s.otazky)} otázek)"
            print(k.barva(f"  {i:2}) ", "bila") + k.barva(f"{ikona} {typ:<22}", barva) + s.nadpis)
        print()
        k.radek("   P) Projít celou lekci postupně     K) Kontrola cvičení     H) Hotovo (označit lekci)     0) Zpět",
                "tmavoseda")
        print()
        volba = k.vstup("  Volba: ").upper()
        if volba in ("0", "Q", ""):
            return
        if volba == "P":
            for i, s in enumerate(lekce.sekce):
                if not _zobraz_sekci(lekce, s, postup, spust_kontrolu):
                    break
        elif volba == "K" and lekce.kontrola:
            spust_kontrolu(lekce.kontrola)
        elif volba == "H":
            if lekce.cislo not in postup.dokoncene_lekce:
                postup.dokoncene_lekce.append(lekce.cislo)
            postup.uloz()
            k.uspech("Lekce označena jako hotová.")
            k.pokracuj()
            return
        elif volba.isdigit() and 1 <= int(volba) <= len(lekce.sekce):
            _zobraz_sekci(lekce, lekce.sekce[int(volba) - 1], postup, spust_kontrolu)


def _dalsi() -> bool:
    print()
    k.radek("  [Enter] pokračovat   [Esc] zpět na přehled lekce", "tmavoseda")
    return k.klavesa() != "esc"


def _zobraz_sekci(lekce, s, postup, spust_kontrolu) -> bool:
    if s.typ in ("TEORIE", "TIP"):
        k.smaz()
        k.nadpis(f"{lekce.nazev} › {'💡 ' if s.typ == 'TIP' else ''}{s.nadpis}",
                 "oranzova" if s.typ == "TIP" else "azurova")
        print()
        vypis_text(s.radky)
        return _dalsi()
    if s.typ == "UKAZKA":
        k.smaz()
        k.nadpis(f"{lekce.nazev} › Ukázka: {s.nadpis}", "zelena")
        print()
        vypis_blok(_oddel_vysvetleni(s.kod)[0])
        print()
        k.radek("  [Enter] přehrát krok za krokem   [S] přeskočit   [Esc] ukončit lekci", "tmavoseda")
        klavesa = k.klavesa()
        if klavesa == "esc":
            return False
        if klavesa != "s":
            prehraj(s, lekce.nazev)
        return True
    if s.typ == "KVIZ":
        kviz.spust(lekce, postup)
        return True
    if s.typ == "CVICENI":
        k.smaz()
        k.nadpis(f"{lekce.nazev} › Cvičení: {s.nadpis}", "zluta")
        print()
        vypis_text(s.radky)
        if s.soubor:
            print()
            print(k.barva("  📂 Soubor ve Visual Studiu: ", "tmavoseda") + k.barva(s.soubor, "bila"))
            k.radek("     (Solution Explorer → UcimePython → " + s.soubor.replace("/", "\\") + ")", "tmavoseda")
        if s.kontrola:
            print()
            k.radek("  [K] zkontrolovat cvičení teď   [Enter] pokračovat   [Esc] ukončit lekci", "tmavoseda")
            klavesa = k.klavesa()
            if klavesa == "k":
                spust_kontrolu(s.kontrola)
            return klavesa != "esc"
        return _dalsi()
    return True
