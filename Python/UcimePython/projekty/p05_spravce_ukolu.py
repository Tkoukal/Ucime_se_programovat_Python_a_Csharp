"""Projekt 5 – Správce úkolů. Procvičí: dataclass, seznam objektů, menu, JSON, výjimky."""
import json
from dataclasses import asdict, dataclass, field
from datetime import datetime
from pathlib import Path

SOUBOR = Path.home() / "UcimePython_ukoly.json"


@dataclass
class Ukol:
    text: str
    hotovo: bool = False
    vytvoreno: str = field(default_factory=lambda: datetime.now().isoformat(timespec="minutes"))


def nacti() -> list[Ukol]:
    try:
        return [Ukol(**u) for u in json.loads(SOUBOR.read_text(encoding="utf-8"))]
    except FileNotFoundError:
        return []
    except (json.JSONDecodeError, TypeError):
        print("Soubor s úkoly je poškozený – začínám s prázdným seznamem.")
        return []


def uloz(ukoly: list[Ukol]) -> None:
    SOUBOR.write_text(json.dumps([asdict(u) for u in ukoly], ensure_ascii=False, indent=2), encoding="utf-8")


def vyber_index(ukoly: list[Ukol], vyzva: str) -> int | None:
    try:
        i = int(input(vyzva)) - 1
        if 0 <= i < len(ukoly):
            return i
    except ValueError:
        pass
    print("Takový úkol není.")
    return None


def main() -> None:
    ukoly = nacti()
    while True:
        print(f"\n=== ÚKOLY ===  (hotovo {sum(u.hotovo for u in ukoly)}/{len(ukoly)}, soubor {SOUBOR})")
        for i, u in enumerate(ukoly, start=1):
            print(f" {i:2}. [{'x' if u.hotovo else ' '}] {u.text}   ({u.vytvoreno.replace('T', ' ')})")
        print("\n a) přidat   h) hotovo   s) smazat   u) smazat hotové   0) uložit a konec")
        volba = input("> ").strip().lower()
        if volba == "a":
            text = input("Text úkolu: ").strip()
            if text:
                ukoly.append(Ukol(text))
        elif volba == "h":
            if (i := vyber_index(ukoly, "Číslo úkolu: ")) is not None:
                ukoly[i].hotovo = not ukoly[i].hotovo
        elif volba == "s":
            if (i := vyber_index(ukoly, "Smazat úkol číslo: ")) is not None:
                print(f"Smazáno: {ukoly.pop(i).text}")
        elif volba == "u":
            ukoly = [u for u in ukoly if not u.hotovo]
        elif volba in ("0", "q"):
            uloz(ukoly)
            print("Uloženo.")
            return


if __name__ == "__main__":
    main()
