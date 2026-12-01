"""Barevný výpis do konzole a čtení kláves (Windows i Linux/macOS)."""
import os
import shutil
import sys
import textwrap
import unicodedata

# --- Windows: zapnout ANSI barvy a UTF-8 -------------------------------------
if os.name == "nt":
    os.system("")  # trik: zapne zpracování ANSI sekvencí v konzoli Windows 10+
try:
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stdin.reconfigure(encoding="utf-8")
except (AttributeError, ValueError):
    pass

RESET = "\033[0m"
BARVY = {
    "seda": "\033[37m", "tmavoseda": "\033[90m", "bila": "\033[97m",
    "cervena": "\033[91m", "zelena": "\033[92m", "zluta": "\033[93m",
    "modra": "\033[94m", "fialova": "\033[95m", "azurova": "\033[96m",
    "tmavozelena": "\033[32m", "oranzova": "\033[33m", "tmavoazurova": "\033[36m",
}
POZADI_RADKU = "\033[44m"


def barva(text: str, jaka: str = "seda") -> str:
    return f"{BARVY.get(jaka, '')}{text}{RESET}"


def sirka() -> int:
    return max(60, min(120, shutil.get_terminal_size((100, 30)).columns - 1))


def pis(text: str = "", jaka: str = "seda", konec: str = "") -> None:
    print(barva(text, jaka), end=konec, flush=True)


def radek(text: str = "", jaka: str = "seda") -> None:
    print(barva(text, jaka))


def smaz() -> None:
    if sys.stdout.isatty():
        os.system("cls" if os.name == "nt" else "clear")
    else:
        print()


def nadpis(text: str, jaka: str = "azurova") -> None:
    obsah = f" {text} "
    radek("═══" + obsah + "═" * max(2, sirka() - len(obsah) - 3), jaka)


def oddelovac(popisek: str = "", jaka: str = "tmavoseda") -> None:
    if popisek:
        radek("── " + popisek + " " + "─" * max(2, sirka() - len(popisek) - 4), jaka)
    else:
        radek("─" * sirka(), jaka)


def formatuj(text: str, zakladni: str = "seda") -> str:
    """`kód` → žlutě, **tučně** → bíle."""
    vysledek, i = [], 0
    while i < len(text):
        if text[i] == "`":
            konec = text.find("`", i + 1)
            if konec > i:
                vysledek.append(barva(text[i + 1:konec], "zluta"))
                i = konec + 1
                continue
        if text.startswith("**", i):
            konec = text.find("**", i + 2)
            if konec > i:
                vysledek.append(barva(text[i + 2:konec], "bila"))
                i = konec + 2
                continue
        j = i
        while j < len(text) and text[j] != "`" and not text.startswith("**", j):
            j += 1
        if j == i:
            j += 1
        vysledek.append(barva(text[i:j], zakladni))
        i = j
    return "".join(vysledek)


def formatovany_radek(text: str, zakladni: str = "seda", odsazeni: str = "") -> None:
    if not text:
        print()
        return
    for kus in textwrap.wrap(text, sirka() - len(odsazeni) - 1, break_on_hyphens=False) or [""]:
        print(odsazeni + formatuj(kus, zakladni))


def odrazka(text: str, odsazeni: str = "   ") -> None:
    kusy = textwrap.wrap(text, sirka() - len(odsazeni) - 3, break_on_hyphens=False) or [""]
    for i, kus in enumerate(kusy):
        print(odsazeni + barva("• " if i == 0 else "  ", "azurova") + formatuj(kus))


def progress_bar(hotovo: int, celkem: int, delka: int = 30) -> str:
    podil = 0 if celkem == 0 else hotovo / celkem
    plne = round(podil * delka)
    return (barva("[", "tmavoseda") + barva("█" * plne, "zelena") + barva("░" * (delka - plne), "tmavoseda")
            + barva("] ", "tmavoseda") + barva(f"{podil:.0%}", "bila"))


def uspech(text: str) -> None:
    radek("✔ " + text, "zelena")


def chyba(text: str) -> None:
    radek("✘ " + text, "cervena")


def info(text: str) -> None:
    radek("ℹ " + text, "azurova")


def tip(text: str) -> None:
    formatovany_radek("💡 " + text, "oranzova")


def bez_diakritiky(text: str) -> str:
    """'Příliš' → 'prilis' – pro vyhledávání."""
    rozlozeny = unicodedata.normalize("NFD", text)
    return "".join(z for z in rozlozeny if unicodedata.category(z) != "Mn").lower()


# --- Čtení kláves ------------------------------------------------------------
# Vrací název klávesy: "enter", "esc", "left", "right", "home", "end", "f10", nebo znak.

def klavesa() -> str:
    if not sys.stdin.isatty():
        z = sys.stdin.read(1)
        if z == "":
            return "esc"
        return {"\r": "enter", "\n": "enter", "\x1b": "esc"}.get(z, z.lower())

    if os.name == "nt":
        import msvcrt
        z = msvcrt.getwch()
        if z in ("\x00", "\xe0"):
            kod = msvcrt.getwch()
            return {"K": "left", "M": "right", "H": "up", "P": "down", "G": "home", "O": "end", "D": "f10"}.get(kod, "")
        return {"\r": "enter", "\x1b": "esc", "\x08": "backspace", " ": "space"}.get(z, z.lower())

    import termios
    import tty
    fd = sys.stdin.fileno()
    puvodni = termios.tcgetattr(fd)
    try:
        tty.setraw(fd)
        z = sys.stdin.read(1)
        if z == "\x1b":
            dalsi = sys.stdin.read(2)
            return {"[D": "left", "[C": "right", "[A": "up", "[B": "down", "[H": "home", "[F": "end"}.get(dalsi, "esc")
        return {"\r": "enter", "\n": "enter", "\x7f": "backspace", " ": "space", "\x03": "esc"}.get(z, z.lower())
    finally:
        termios.tcsetattr(fd, termios.TCSADRAIN, puvodni)


def klavesa_dostupna() -> bool:
    """Byla stisknuta klávesa? (pro automatické přehrávání)"""
    if os.name == "nt" and sys.stdin.isatty():
        import msvcrt
        return msvcrt.kbhit()
    return False


def pokracuj(text: str = "Pokračuj libovolnou klávesou…") -> None:
    print()
    radek(text, "tmavoseda")
    klavesa()


def vstup(vyzva: str) -> str:
    try:
        return input(barva(vyzva, "bila")).strip()
    except EOFError:
        return "q"
