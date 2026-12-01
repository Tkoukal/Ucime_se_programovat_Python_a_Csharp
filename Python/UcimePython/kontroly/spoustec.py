"""Menu kontrol a jejich spouštění. Modul se cvičením se pokaždé načte znovu (importlib.reload),
takže stačí soubor ve Visual Studiu uložit (Ctrl+S) a spustit kontrolu znovu – bez restartu aplikace."""
import importlib
import os
import sys
import traceback

from ucime import konzole as k
from ucime.postup import StavCviceni
from ucime.tester import Tester, bezi_debugger

from .kontroly import KONTROLY

# Při spuštění s parametrem --reseni (nebo UCIME_RESENI=1) se kontroluje vzorové řešení.
RESENI = "--reseni" in sys.argv or os.environ.get("UCIME_RESENI") == "1"
stav = {"debugger": False}


def nacti_modul(nazev: str):
    balicek = "reseni" if RESENI else "cviceni"
    jmeno = f"{balicek}.{nazev}"
    if jmeno in sys.modules:
        return importlib.reload(sys.modules[jmeno])
    return importlib.import_module(jmeno)


def menu(postup) -> None:
    while True:
        k.smaz()
        k.nadpis("Kontrola cvičení", "zluta")
        if RESENI:
            k.radek("  ⚠ Spuštěno s --reseni – kontroluje se vzorové řešení, ne tvůj kód!", "cervena")
        print()
        for cislo, nazev, modul, _ in KONTROLY:
            s = postup.cviceni.get(str(cislo))
            radek = k.barva(f"  {cislo:2}) ", "bila") + k.barva(f"{nazev:<30}", "seda")
            if s is None:
                print(radek + k.barva("nezkoušeno", "tmavoseda"))
            else:
                hotovo = k.barva("  ✔ hotovo", "zelena") if s.hotovo else k.barva(f"  {s.splneno}/{s.celkem}", "zluta")
                print(radek + k.progress_bar(s.splneno, s.celkem, 15) + hotovo)
        print()
        k.radek("   V) Zkontrolovat všechno")
        k.radek("   D) Zastavovat v debuggeru před každým testem: " + ("ZAPNUTO" if stav["debugger"] else "vypnuto")
                + ("" if bezi_debugger() else "  (funguje jen při spuštění přes F5)"))
        k.radek("   0) Zpět")
        print()
        k.tip("Cvičení piš ve Visual Studiu do složky `cviceni`, ulož (Ctrl+S) a spusť kontrolu znovu. "
              "Restart aplikace není potřeba – modul se načte znovu.")
        print()
        volba = k.vstup("  Volba: ").upper()
        if volba in ("0", "", "Q"):
            return
        if volba == "D":
            stav["debugger"] = not stav["debugger"]
        elif volba == "V":
            k.smaz()
            for kontrola in KONTROLY:
                spust(kontrola, postup, pauza=False)
            k.pokracuj()
        elif volba.isdigit():
            spust_jednu(int(volba), postup)


def spust_jednu(cislo: int, postup) -> None:
    for kontrola in KONTROLY:
        if kontrola[0] == cislo:
            k.smaz()
            spust(kontrola, postup, pauza=True)
            return


def spust(kontrola, postup, pauza: bool, tichy: bool = False) -> Tester:
    cislo, nazev, modul, funkce = kontrola
    t = Tester(zastavit_v_debuggeru=stav["debugger"], tichy=tichy)
    k.nadpis(f"Kontrola {cislo}: {nazev}", "zluta")
    k.radek(f"  soubor: {'reseni' if RESENI else 'cviceni'}/{modul}.py", "tmavoseda")
    try:
        cv = nacti_modul(modul)
    except Exception as ex:   # noqa: BLE001 – syntaktická chyba ve cvičení nesmí shodit aplikaci
        k.chyba(f"Soubor se cvičením nejde načíst: {type(ex).__name__}: {ex}")
        if isinstance(ex, SyntaxError):
            k.radek(f"     řádek {ex.lineno}: {(ex.text or '').strip()}", "zluta")
            k.tip("Syntaktická chyba = Python nerozumí zápisu. Visual Studio ji podtrhne červeně – najeď na ni myší.")
        else:
            k.radek("     " + traceback.format_exc().strip().splitlines()[-1], "tmavoseda")
        if pauza:
            k.pokracuj()
        return t
    funkce(t, cv)

    print()
    print("  Splněno: " + k.progress_bar(t.uspesne, t.celkem, 20) + f"  ({t.uspesne}/{t.celkem})")
    if t.uspesne == t.celkem:
        k.uspech("Všechno funguje! 🎉")
    elif t.neuspesne > 0:
        k.tip("Nefunguje to? Polož breakpoint (F9) na první řádek své funkce a spusť aplikaci přes F5. "
              "Pak krokuj F10/F11 a sleduj okno Locals.")
    print()
    if postup is not None:
        postup.cviceni[str(cislo)] = StavCviceni(splneno=t.uspesne, celkem=t.celkem)
        postup.uloz()
    if pauza:
        k.pokracuj()
    return t
