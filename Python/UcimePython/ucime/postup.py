"""Ukládání postupu do JSON (%APPDATA%/UcimePython/postup.json, na Linuxu ~/.config/UcimePython)."""
import json
import os
from dataclasses import asdict, dataclass, field
from datetime import date, datetime, timedelta
from pathlib import Path

INTERVALY_DNI = [0, 1, 3, 7, 14, 30]   # Leitnerovy krabičky


def slozka_dat() -> Path:
    zaklad = os.environ.get("APPDATA") or Path.home() / ".config"
    slozka = Path(zaklad) / "UcimePython"
    slozka.mkdir(parents=True, exist_ok=True)
    return slozka


@dataclass
class StavOtazky:
    krabicka: int = 0
    spravne: int = 0
    spatne: int = 0
    naposledy: str | None = None      # ISO datum a čas

    def je_k_opakovani(self) -> bool:
        if self.naposledy is None:
            return True
        interval = INTERVALY_DNI[min(self.krabicka, len(INTERVALY_DNI) - 1)]
        return datetime.fromisoformat(self.naposledy).date() + timedelta(days=interval) <= date.today()

    def zaznamenej(self, spravne: bool) -> None:
        self.naposledy = datetime.now().isoformat(timespec="seconds")
        if spravne:
            self.spravne += 1
            self.krabicka = min(self.krabicka + 1, len(INTERVALY_DNI) - 1)
        else:
            self.spatne += 1
            self.krabicka = 0


@dataclass
class StavCviceni:
    splneno: int = 0
    celkem: int = 0

    @property
    def hotovo(self) -> bool:
        return self.celkem > 0 and self.splneno == self.celkem


@dataclass
class Postup:
    proctena_teorie: list = field(default_factory=list)
    dokoncene_lekce: list = field(default_factory=list)
    posledni_lekce: int = 1
    otazky: dict = field(default_factory=dict)      # id -> StavOtazky
    cviceni: dict = field(default_factory=dict)     # "3" -> StavCviceni
    dny_uceni: list = field(default_factory=list)

    @staticmethod
    def cesta() -> Path:
        return slozka_dat() / "postup.json"

    @classmethod
    def nacti(cls) -> "Postup":
        try:
            data = json.loads(cls.cesta().read_text(encoding="utf-8"))
            p = cls(**{k: v for k, v in data.items() if k in cls.__dataclass_fields__})
            p.otazky = {k: StavOtazky(**v) for k, v in p.otazky.items()}
            p.cviceni = {k: StavCviceni(**v) for k, v in p.cviceni.items()}
            return p
        except FileNotFoundError:
            return cls()
        except (json.JSONDecodeError, TypeError):
            print("Soubor s postupem byl poškozený, začínám znovu.")
            return cls()

    def uloz(self) -> None:
        dnes = date.today().isoformat()
        if dnes not in self.dny_uceni:
            self.dny_uceni.append(dnes)
        data = asdict(self)
        self.cesta().write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")

    def otazka(self, id_: str) -> StavOtazky:
        return self.otazky.setdefault(id_, StavOtazky())

    def serie_dni(self) -> int:
        dny = set(self.dny_uceni)
        den = date.today()
        if den.isoformat() not in dny:
            den -= timedelta(days=1)
        serie = 0
        while den.isoformat() in dny:
            serie += 1
            den -= timedelta(days=1)
        return serie
