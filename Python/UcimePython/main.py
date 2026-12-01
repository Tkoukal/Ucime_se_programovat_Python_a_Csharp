"""
Učíme se Python – vstupní bod aplikace.

Ve Visual Studiu: F5 = spustit s debuggerem, Ctrl+F5 = bez debuggeru.
Parametry (pravým na projekt → Properties → Debug → Script Arguments):
    kontrola          ... zkontroluje všechna cvičení a skončí
    kontrola 3        ... zkontroluje jen cvičení 3
    overit-lekce      ... načte všechny lekce, přehraje ukázky a ohlásí chyby
    --reseni          ... kontroly běží proti vzorovému řešení (složka reseni)
"""
import os
import subprocess
import sys
from pathlib import Path

ZAKLAD = Path(__file__).resolve().parent
sys.path.insert(0, str(ZAKLAD))          # aby šly importy odkudkoli (i z jiné pracovní složky)

from ucime import konzole as k                    # noqa: E402
from ucime import kucharka, kviz, lekcovnik       # noqa: E402
from ucime.parser import nacti_vse                # noqa: E402
from ucime.postup import Postup                   # noqa: E402
from ucime.prehravac import trasuj, _oddel_vysvetleni  # noqa: E402
from kontroly import spoustec                     # noqa: E402
from kontroly.kontroly import KONTROLY            # noqa: E402
from projekty import katalog                      # noqa: E402

LOGO = r"""
   _   _      _                                 ____        _   _
  | | | | ___(_)_ __ ___   ___   ___  ___     |  _ \ _   _| |_| |__   ___  _ __
  | | | |/ __| | '_ ` _ \ / _ \ / __|/ _ \    | |_) | | | | __| '_ \ / _ \| '_ \
  | |_| | (__| | | | | | |  __/ \__ \  __/    |  __/| |_| | |_| | | | (_) | | | |
   \___/ \___|_|_| |_| |_|\___| |___/\___|    |_|    \__, |\__|_| |_|\___/|_| |_|
                                                      |___/"""


def main() -> int:
    argumenty = [a for a in sys.argv[1:] if a != "--reseni"]
    if os.name == "nt":
        os.system("title Učíme se Python")
    if argumenty:
        return prikaz(argumenty)

    lekce = nacti_vse(ZAKLAD / "lekce")
    postup = Postup.nacti()
    postup.uloz()
    while True:
        hlavni_menu(lekce, postup)
        volba = k.vstup("  Volba: ").upper()
        if volba == "1":
            vyber_lekce(lekce, postup)
        elif volba == "2":
            dalsi = next((l for l in lekce if l.cislo == postup.posledni_lekce), lekce[0] if lekce else None)
            if dalsi:
                lekcovnik.otevri(dalsi, postup, lambda n: spoustec.spust_jednu(n, postup))
        elif volba == "3":
            kviz.opakovani(lekce, postup)
        elif volba == "4":
            spoustec.menu(postup)
        elif volba == "5":
            kucharka.spust(ZAKLAD / "kucharka.txt", lekcovnik.vypis_text)
        elif volba == "6":
            katalog.menu()
        elif volba == "7":
            spust_gui()
        elif volba == "8":
            statistiky(lekce, postup)
        elif volba in ("0", "Q"):
            k.radek("  Měj se a programuj! 👋", "azurova")
            return 0


def hlavni_menu(lekce, postup) -> None:
    k.smaz()
    k.radek(LOGO, "azurova")
    print()
    hotovo = sum(1 for c in postup.dokoncene_lekce if any(l.cislo == c for l in lekce))
    radek = "  Postup kurzem: " + k.progress_bar(hotovo, len(lekce)) + k.barva(f"   ({hotovo}/{len(lekce)} lekcí)", "tmavoseda")
    serie = postup.serie_dni()
    if serie > 1:
        radek += k.barva(f"   🔥 {serie} dní v řadě", "zluta")
    print(radek)
    k_opakovani = sum(1 for l in lekce if l.cislo in postup.proctena_teorie
                      for o in l.otazky if postup.otazka(o.id).je_k_opakovani())
    print()
    posledni = next((l for l in lekce if l.cislo == postup.posledni_lekce), None)
    polozka("1", "Lekce", "osnova kurzu")
    polozka("2", "Pokračovat", f"lekce {posledni.cislo}: {posledni.nazev}" if posledni else "")
    polozka("3", "Opakování", f"k zopakování čeká: {k_opakovani}" if k_opakovani else "vše zopakováno ✔")
    polozka("4", "Kontrola cvičení", "zkontroluje kód, který napíšeš ve složce cviceni")
    polozka("5", "Kuchařka", '"co potřebuji?" – CSV, XML, soubory, Windows, GUI…')
    polozka("6", "Projekty", "hotové konzolové programy na vyzkoušení a čtení")
    polozka("7", "GUI programy", "okenní aplikace v tkinteru (otevře se nové okno)")
    polozka("8", "Statistiky", "")
    polozka("0", "Konec", "")
    print()


def polozka(klavesa: str, nazev: str, popis: str) -> None:
    print(k.barva(f"   {klavesa}) ", "bila") + k.barva(f"{nazev:<18}", "zluta") + k.barva(popis, "tmavoseda"))


def vyber_lekce(lekce, postup) -> None:
    while True:
        k.smaz()
        k.nadpis("Osnova kurzu")
        uroven = None
        for l in lekce:
            if l.uroven != uroven:
                uroven = l.uroven
                print()
                k.radek("  " + uroven.upper(), "tmavoazurova")
            hotova = l.cislo in postup.dokoncene_lekce
            otevrena = l.cislo in postup.proctena_teorie
            znak, barva = ("  ✔ ", "zelena") if hotova else ("  ◐ ", "zluta") if otevrena else ("  ○ ", "tmavoseda")
            radek = k.barva(znak, barva) + k.barva(f"{l.cislo:2}) ", "bila") + k.barva(f"{l.nazev:<42}", "seda" if hotova else "bila")
            st = postup.cviceni.get(str(l.kontrola)) if l.kontrola else None
            if st:
                radek += k.barva(f" cvičení {st.splneno}/{st.celkem}", "zelena" if st.hotovo else "zluta")
            print(radek)
        print()
        volba = k.vstup("  Číslo lekce (Enter = zpět): ")
        if not volba.isdigit():
            return
        vybrana = next((l for l in lekce if l.cislo == int(volba)), None)
        if vybrana:
            lekcovnik.otevri(vybrana, postup, lambda n: spoustec.spust_jednu(n, postup))


def spust_gui() -> None:
    k.info("Otevírám okno s GUI programy… (konzole mezitím zůstane volná)")
    try:
        subprocess.Popen([sys.executable, "-m", "gui"], cwd=ZAKLAD)
    except OSError as ex:
        k.chyba(f"Nepodařilo se spustit: {ex}")
    k.tip("GUI můžeš spustit i samostatně: v Solution Exploreru pravým na `gui/__main__.py` → Set as Startup File → F5.")
    k.pokracuj()


def statistiky(lekce, postup) -> None:
    k.smaz()
    k.nadpis("Statistiky")
    print()
    vsech = sum(len(l.otazky) for l in lekce)
    zkousene = [s for s in postup.otazky.values() if s.spravne + s.spatne > 0]
    spravne = sum(s.spravne for s in postup.otazky.values())
    spatne = sum(s.spatne for s in postup.otazky.values())
    k.radek(f"  Lekce dokončené:         {len(postup.dokoncene_lekce)}/{len(lekce)}")
    k.radek(f"  Otázky vyzkoušené:       {len(zkousene)}/{vsech}")
    k.radek(f"  Odpovědi správně/špatně: {spravne}/{spatne}"
            + (f"  ({spravne / (spravne + spatne):.0%})" if spravne + spatne else ""))
    k.radek(f"  Cvičení hotová:          {sum(1 for s in postup.cviceni.values() if s.hotovo)}/{len(KONTROLY)}")
    k.radek(f"  Dní učení celkem:        {len(postup.dny_uceni)}   (série {postup.serie_dni()})")
    print()
    k.radek("  Krabičky opakování (0 = ještě nejde, 5 = umíš):", "azurova")
    for b in range(6):
        pocet = sum(1 for s in zkousene if s.krabicka == b)
        k.radek(f"   {b}: " + "■" * pocet + f" {pocet}", "cervena" if b == 0 else "zluta" if b < 3 else "zelena")
    nejhorsi = sorted(((i, s) for i, s in postup.otazky.items() if s.spatne), key=lambda x: -x[1].spatne)[:5]
    if nejhorsi:
        print()
        k.radek("  Nejčastěji chybované otázky:", "azurova")
        vsechny = {o.id: o for l in lekce for o in l.otazky}
        for i, s in nejhorsi:
            if i in vsechny:
                k.radek(f"   ✘ {s.spatne}× {vsechny[i].zadani[0]}", "zluta")
    print()
    k.radek(f"  Postup je uložen v: {Postup.cesta()}", "tmavoseda")
    k.radek("  (Smazáním souboru začneš od nuly.)", "tmavoseda")
    k.pokracuj()


def prikaz(argumenty: list[str]) -> int:
    if argumenty[0] == "kontrola":
        vyber = [x for x in KONTROLY if len(argumenty) < 2 or str(x[0]) == argumenty[1]]
        chyb = 0
        for kontrola in vyber:
            t = spoustec.spust(kontrola, None, pauza=False)
            chyb += t.celkem - t.uspesne
        return min(chyb, 255)
    if argumenty[0] == "overit-lekce":
        chyb = 0
        lekce = nacti_vse(ZAKLAD / "lekce")
        for l in lekce:
            ukazky = [s for s in l.sekce if s.typ == "UKAZKA"]
            kroku = 0
            for u in ukazky:
                kod, _ = _oddel_vysvetleni(u.kod)
                kroky = u.kroky or trasuj(kod)
                kroku += len(kroky)
                for kr in kroky:
                    if not 1 <= kr.radek <= len(kod):
                        k.chyba(f"Lekce {l.cislo}, ukázka '{u.nadpis}': krok na řádku {kr.radek} (kód má {len(kod)})")
                        chyb += 1
                if not kroky:
                    k.chyba(f"Lekce {l.cislo}, ukázka '{u.nadpis}': žádné kroky")
                    chyb += 1
                if any("víc než" in kr.vysvetleni for kr in kroky):
                    k.chyba(f"Lekce {l.cislo}, ukázka '{u.nadpis}': příliš mnoho kroků")
                    chyb += 1
            for o in l.otazky:
                if sum(1 for _, spravne in o.moznosti if spravne) != 1:
                    k.chyba(f"Lekce {l.cislo}, otázka {o.id}: musí mít přesně jednu správnou odpověď")
                    chyb += 1
            k.radek(f"{l.cislo:2} {l.nazev:<42} sekcí {len(l.sekce):2}, ukázek {len(ukazky)}, "
                    f"kroků {kroku:3}, otázek {len(l.otazky):2}")
        k.radek(f"Receptů v kuchařce: {len(kucharka.nacti(ZAKLAD / 'kucharka.txt'))}")
        return min(chyb, 255)
    k.chyba(f"Neznámý příkaz: {argumenty[0]}")
    return 1


if __name__ == "__main__":
    sys.exit(main())
