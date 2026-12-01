"""
Přehrávač kódu krok za krokem.

Python umí něco, co C# ne: kód ukázky tu SKUTEČNĚ spustíme a pomocí sys.settrace
zaznamenáme každý provedený řádek, hodnoty proměnných a výstup. Uvidíš tedy přesně
to, co ve Visual Studiu v okně Locals při krokování klávesou F10.

Vysvětlení k řádku se píše do komentáře, který začíná "#>":
    soucet += i   #> Přičteme i k součtu.
"""
import contextlib
import io
import sys
import time
import types

from . import konzole as k
from .model import Krok, Sekce
from .zvyraznovac import vypis_blok

MAX_KROKU = 300
SOUBOR = "<ukazka>"


def _oddel_vysvetleni(kod: list[str]) -> tuple[list[str], dict[int, str]]:
    cisty, vysvetleni = [], {}
    for i, r in enumerate(kod, start=1):
        pozice = r.find("#>")
        if pozice >= 0:
            vysvetleni[i] = r[pozice + 2:].strip()
            r = r[:pozice].rstrip()
        cisty.append(r)
    return cisty, vysvetleni


def _hodnota(v) -> str:
    try:
        text = repr(v)
    except Exception:
        text = f"<{type(v).__name__}>"
    return text if len(text) <= 60 else text[:57] + "…"


def _promenne(frame) -> list[tuple[str, str]]:
    vysledek = []
    for nazev, v in frame.f_locals.items():
        if nazev.startswith("__") or isinstance(v, (types.ModuleType, types.FunctionType, type)):
            continue
        vysledek.append((nazev, _hodnota(v)))
    if frame.f_code.co_name != "<module>":
        vysledek.insert(0, ("(funkce)", frame.f_code.co_name + "()"))
    return vysledek


def trasuj(kod: list[str]) -> list[Krok]:
    """Spustí kód a vrátí seznam kroků (řádek, proměnné po jeho provedení, nový výstup)."""
    zdroj = "\n".join(kod)
    kroky: list[Krok] = []
    vystup = io.StringIO()
    stav = {"radek": None, "frame": None, "delka": 0}

    def zaznamenej(frame):
        if stav["radek"] is None:
            return
        text = vystup.getvalue()
        novy = text[stav["delka"]:]
        stav["delka"] = len(text)
        kroky.append(Krok(stav["radek"], _promenne(frame), novy.rstrip("\n"), ""))

    def tracer(frame, udalost, arg):
        if frame.f_code.co_filename != SOUBOR:
            return None
        if len(kroky) >= MAX_KROKU:
            raise RuntimeError(f"Ukázka má víc než {MAX_KROKU} kroků – zkrácena.")
        if udalost == "call":
            if frame.f_back is not None and frame.f_back.f_code.co_filename == SOUBOR:
                zaznamenej(frame.f_back)          # řádek, který funkci volá
            stav["radek"] = None
        elif udalost == "line":
            zaznamenej(frame)
            stav["radek"] = frame.f_lineno
        elif udalost == "return":
            zaznamenej(frame)
            stav["radek"] = None
            if frame.f_code.co_name != "<module>" and frame.f_back and frame.f_back.f_code.co_filename == SOUBOR:
                stav["radek"] = frame.f_back.f_lineno   # pokračujeme řádkem, který funkci volal
        elif udalost == "exception":
            vyjimka = arg[1]
            if isinstance(vyjimka, (StopIteration, StopAsyncIteration, GeneratorExit)):
                return tracer                         # interní signál konce cyklu/generátoru, ne chyba
            stav["radek"] = None
            videne = stav.setdefault("videne", [])
            if any(v is vyjimka for v in videne):     # stejná výjimka probublává další úrovní
                return tracer
            videne.append(vyjimka)
            kroky.append(Krok(frame.f_lineno, _promenne(frame), "",
                              f"💥 Vznikla výjimka **{type(vyjimka).__name__}**: {vyjimka}"))
        return tracer

    # Ukázky nečekají na klávesnici: hodnoty pro input() se zadají komentářem "# vstup: 25, Eva".
    hodnoty = []
    for r in kod:
        if r.strip().lower().startswith("# vstup:"):
            hodnoty += [h.strip() for h in r.split(":", 1)[1].split(",")]

    def falesny_input(vyzva=""):
        hodnota = hodnoty.pop(0) if hodnoty else ""
        print(f"{vyzva}{hodnota}")          # v konzoli by to napsal uživatel
        return hodnota

    globalni = {"__name__": "__main__", "input": falesny_input}
    try:
        kompilat = compile(zdroj, SOUBOR, "exec")
        with contextlib.redirect_stdout(vystup):
            sys.settrace(tracer)
            try:
                exec(kompilat, globalni)
            finally:
                sys.settrace(None)
    except Exception as ex:
        if not any("výjimka" in x.vysvetleni for x in kroky):
            kroky.append(Krok(kroky[-1].radek if kroky else 1, [], "",
                              f"💥 Program skončil výjimkou **{type(ex).__name__}**: {ex}"))
    return kroky


def prehraj(ukazka: Sekce, nazev_lekce: str) -> None:
    kod, vysvetleni = _oddel_vysvetleni(ukazka.kod)
    if ukazka.kroky:                       # ručně zadané kroky mají přednost
        kroky = ukazka.kroky
    else:
        kroky = trasuj(kod)
        for krok in kroky:
            if not krok.vysvetleni:
                krok.vysvetleni = vysvetleni.get(krok.radek, "")
    if not kroky:
        k.smaz()
        k.nadpis(f"Ukázka: {ukazka.nadpis}")
        vypis_blok(kod)
        k.pokracuj()
        return

    i, automaticky = 0, False
    while True:
        _vykresli(ukazka.nadpis, nazev_lekce, kod, kroky, i, automaticky)
        if automaticky:
            konec = time.time() + 1.5
            stisknuto = False
            while time.time() < konec:
                if k.klavesa_dostupna():
                    k.klavesa()
                    stisknuto = True
                    break
                time.sleep(0.05)
            if stisknuto or i == len(kroky) - 1:
                automaticky = False
            else:
                i += 1
            continue

        klavesa = k.klavesa()
        if klavesa in ("right", "enter", "space", "f10"):
            if i < len(kroky) - 1:
                i += 1
            else:
                return
        elif klavesa in ("left", "backspace"):
            i = max(0, i - 1)
        elif klavesa in ("home", "r"):
            i = 0
        elif klavesa == "end":
            i = len(kroky) - 1
        elif klavesa == "a":
            automaticky = True
        elif klavesa in ("esc", "q"):
            return


def _vykresli(nadpis, nazev_lekce, kod, kroky, i, automaticky):
    krok = kroky[i]
    predchozi = dict(kroky[i - 1].promenne) if i > 0 else {}
    k.smaz()
    k.nadpis(f"{nazev_lekce} › Ukázka: {nadpis}")
    print(k.barva("  Krok ", "tmavoseda") + k.barva(f"{i + 1}/{len(kroky)}  ", "bila")
          + k.progress_bar(i + 1, len(kroky), 24) + (k.barva("   ▶ přehrávám…", "zelena") if automaticky else ""))
    print()
    vypis_blok(kod, krok.radek)
    print()
    k.oddelovac("Proměnné (ve VS okno Locals)")
    if not krok.promenne:
        k.radek("   (zatím žádné)", "tmavoseda")
    for nazev, hodnota in krok.promenne:
        stara = predchozi.get(nazev)
        zmena = stara != hodnota
        radek = k.barva(" * " if zmena else "   ", "zluta") + k.barva(f"{nazev:<14}", "azurova") \
            + k.barva(" = ", "tmavoseda") + k.barva(hodnota, "zluta" if zmena else "bila")
        if zmena and stara is not None:
            radek += k.barva(f"   (bylo {stara})", "tmavoseda")
        print(radek)

    k.oddelovac("Výstup konzole")
    vystup = "\n".join(x.vystup for x in kroky[:i + 1] if x.vystup)
    if not vystup:
        k.radek("   (nic)", "tmavoseda")
    for r in vystup.split("\n") if vystup else []:
        k.radek("   " + r, "bila")

    k.oddelovac("Co se právě děje")
    k.formatovany_radek(krok.vysvetleni or "(Sleduj, jak se mění proměnné.)", "seda", "   ")
    print()
    k.radek("[→/Enter] další krok   [←] zpět   [A] přehrát automaticky   [R] od začátku   [Esc] konec", "tmavoseda")
