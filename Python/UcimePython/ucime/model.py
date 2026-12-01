"""Datové třídy lekce. Formát souborů lekcí je stejný jako u C# verze – viz lekce/_FORMAT.txt."""
from dataclasses import dataclass, field


@dataclass
class Krok:
    radek: int
    promenne: list           # [(nazev, hodnota)]
    vystup: str = ""
    vysvetleni: str = ""


@dataclass
class Sekce:
    typ: str                 # TEORIE, TIP, UKAZKA, KVIZ, CVICENI
    nadpis: str = ""
    radky: list = field(default_factory=list)     # text (teorie, cvičení)
    kod: list = field(default_factory=list)       # kód ukázky
    kroky: list = field(default_factory=list)     # ručně zadané kroky ukázky
    otazky: list = field(default_factory=list)    # otázky kvízu
    soubor: str = ""
    kontrola: int | None = None


@dataclass
class Otazka:
    id: str
    zadani: list = field(default_factory=list)
    moznosti: list = field(default_factory=list)  # [(text, spravne)]
    vysvetleni: str = ""


@dataclass
class Lekce:
    cislo: int
    nazev: str = ""
    popis: str = ""
    uroven: str = ""
    sekce: list = field(default_factory=list)
    kontrola: int | None = None

    @property
    def otazky(self):
        return [o for s in self.sekce if s.typ == "KVIZ" for o in s.otazky]
