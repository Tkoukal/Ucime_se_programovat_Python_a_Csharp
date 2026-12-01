"""Jednoduché zvýraznění syntaxe Pythonu (podobné barvám ve Visual Studiu)."""
import io
import keyword
import tokenize

from .konzole import RESET, BARVY, POZADI_RADKU, sirka

VESTAVENE = {"print", "len", "range", "input", "int", "float", "str", "list", "dict", "set", "tuple",
             "sum", "min", "max", "sorted", "enumerate", "zip", "open", "round", "abs", "type", "isinstance",
             "bool", "map", "filter", "any", "all", "reversed", "super", "object", "Exception", "ValueError",
             "TypeError", "KeyError", "IndexError", "ZeroDivisionError", "FileNotFoundError", "self"}
KONTROLNI = {"if", "elif", "else", "for", "while", "break", "continue", "return", "try", "except",
             "finally", "raise", "with", "yield", "await", "match", "case", "in", "pass"}


def zvyrazni_radek(radek: str, pozadi: str = "") -> str:
    """Vrátí řádek s ANSI barvami. Používá tokenizér Pythonu, při chybě vrátí prostý text."""
    vysledek = []
    pozice = 0
    try:
        tokeny = list(tokenize.generate_tokens(io.StringIO(radek + "\n").readline))
    except (tokenize.TokenError, IndentationError, SyntaxError):
        return pozadi + radek + RESET

    for tok in tokeny:
        if tok.type in (tokenize.NEWLINE, tokenize.NL, tokenize.ENDMARKER, tokenize.INDENT, tokenize.DEDENT):
            continue
        (_, start), (_, konec) = tok.start, tok.end
        if start > pozice:
            vysledek.append(pozadi + radek[pozice:start])
        text = tok.string
        if tok.type == tokenize.COMMENT:
            b = BARVY["tmavozelena"]
        elif tok.type == tokenize.STRING or (hasattr(tokenize, "FSTRING_START") and tok.type in (
                tokenize.FSTRING_START, tokenize.FSTRING_MIDDLE, tokenize.FSTRING_END)):
            b = BARVY["oranzova"]
        elif tok.type == tokenize.NUMBER:
            b = BARVY["fialova"]
        elif tok.type == tokenize.NAME:
            if text in KONTROLNI:
                b = BARVY["fialova"]
            elif keyword.iskeyword(text):
                b = BARVY["modra"]
            elif text in VESTAVENE:
                b = BARVY["azurova"]
            elif text[:1].isupper():
                b = BARVY["azurova"]
            else:
                b = BARVY["seda"]
        else:
            b = BARVY["bila"]
        vysledek.append(pozadi + b + text)
        pozice = konec
    if pozice < len(radek):
        vysledek.append(pozadi + radek[pozice:])
    return "".join(vysledek) + RESET


def vypis_blok(radky, zvyrazneny: int = -1, odsazeni: str = "  ") -> None:
    for i, r in enumerate(radky, start=1):
        aktivni = i == zvyrazneny
        znak = "\033[92m▶" if aktivni else " "
        cislo = f"\033[92m{i:3} │ " if aktivni else f"\033[90m{i:3} │ "
        pozadi = POZADI_RADKU if aktivni else ""
        dopln = " " * max(0, sirka() - len(r) - len(odsazeni) - 8) if aktivni else ""
        print(odsazeni + znak + cislo + RESET + zvyrazni_radek(r, pozadi) + (pozadi + dopln + RESET if aktivni else ""))
