"""Projekt 7 – Knihovna v XML. Procvičí: ElementTree (čtení, hledání, přidání, mazání, uložení)."""
import shutil
import sys
import unicodedata
import xml.etree.ElementTree as ET
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from spolecne import data_cesta   # noqa: E402

SOUBOR = Path.home() / "UcimePython_knihovna.xml"


def normalizuj(text: str) -> str:
    """Pro hledání: malá písmena a bez diakritiky ('Čapek' najde i 'capek')."""
    return "".join(z for z in unicodedata.normalize("NFD", text.lower()) if unicodedata.category(z) != "Mn")


def vypis(knihy) -> None:
    if not knihy:
        print("  (nic nenalezeno)")
    for k in knihy:
        print(f"  [{k.get('id'):>2}] {k.findtext('nazev', '?'):<32} {k.findtext('autor', '?'):<18} "
              f"{k.get('rok', '?'):>4}  {k.findtext('zanr', '')}")


def main() -> None:
    if not SOUBOR.exists():
        shutil.copy(data_cesta("knihovna.xml"), SOUBOR)
    strom = ET.parse(SOUBOR)
    koren = strom.getroot()
    while True:
        print(f"\n=== KNIHOVNA ===  ({len(koren.findall('kniha'))} knih, soubor {SOUBOR})")
        print(" 1) Vypsat   2) Hledat   3) Přidat   4) Smazat   0) Uložit a konec")
        volba = input("> ").strip()
        if volba == "1":
            vypis(sorted(koren.iter("kniha"), key=lambda k: int(k.get("rok", 0))))
        elif volba == "2":
            hledany = normalizuj(input("Hledaný text (název nebo autor): "))
            vypis([k for k in koren.iter("kniha")
                   if hledany in normalizuj(k.findtext("nazev", "") + " " + k.findtext("autor", ""))])
        elif volba == "3":
            nazev = input("Název: ").strip()
            autor = input("Autor: ").strip()
            rok = input("Rok: ").strip()
            if not nazev or not rok.isdigit():
                print("Název je povinný a rok musí být číslo.")
                continue
            nove_id = max((int(k.get("id", 0)) for k in koren.iter("kniha")), default=0) + 1
            kniha = ET.SubElement(koren, "kniha", id=str(nove_id), rok=rok)
            ET.SubElement(kniha, "nazev").text = nazev
            ET.SubElement(kniha, "autor").text = autor
            ET.SubElement(kniha, "zanr").text = input("Žánr: ").strip() or "neuvedeno"
            print(f"Přidáno s id {nove_id}.")
        elif volba == "4":
            id_ = input("Id knihy ke smazání: ").strip()
            kniha = koren.find(f"kniha[@id='{id_}']") if id_.isdigit() else None
            if kniha is None:
                print("Taková kniha není.")
            else:
                koren.remove(kniha)
                print(f"Smazáno: {kniha.findtext('nazev')}")
        elif volba in ("0", "q"):
            ET.indent(strom)
            strom.write(SOUBOR, encoding="utf-8", xml_declaration=True)
            print("Uloženo.")
            return


if __name__ == "__main__":
    main()
