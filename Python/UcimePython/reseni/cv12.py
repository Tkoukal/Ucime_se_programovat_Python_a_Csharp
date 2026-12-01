"""
Cvičení 12 – XML pomocí xml.etree.ElementTree (standardní knihovna).
Ukázková data: data/knihovna.xml
  <knihovna>
    <kniha id="1" rok="1920"><nazev>R.U.R.</nazev><autor>Karel Čapek</autor><zanr>drama</zanr></kniha>
"""
import xml.etree.ElementTree as ET
from collections import Counter


def nazvy_knih(cesta: str) -> list[str]:
    """Seznam názvů všech knih (v pořadí souboru). ET.parse(cesta).getroot(), .iter("kniha"), .findtext("nazev")"""
    # ▼ řešení
    koren = ET.parse(cesta).getroot()
    return [k.findtext("nazev") for k in koren.iter("kniha")]
    # ▲


def knihy_autora(cesta: str, autor: str) -> list[str]:
    """Názvy knih daného autora."""
    # ▼ řešení
    koren = ET.parse(cesta).getroot()
    return [k.findtext("nazev") for k in koren.iter("kniha") if k.findtext("autor") == autor]
    # ▲


def nejstarsi_rok(cesta: str) -> int:
    """Rok vydání nejstarší knihy (atribut rok – kniha.get("rok") vrací TEXT!)."""
    # ▼ řešení
    koren = ET.parse(cesta).getroot()
    return min(int(k.get("rok")) for k in koren.iter("kniha"))
    # ▲


def vytvor_knihu(nazev: str, autor: str, rok: int) -> ET.Element:
    """Vytvoř element <kniha rok="2001"><nazev>…</nazev><autor>…</autor></kniha>. ET.Element, ET.SubElement"""
    # ▼ řešení
    kniha = ET.Element("kniha", rok=str(rok))
    ET.SubElement(kniha, "nazev").text = nazev
    ET.SubElement(kniha, "autor").text = autor
    return kniha
    # ▲


def pridej_knihu(cesta: str, nazev: str, autor: str, rok: int) -> None:
    """Načti soubor, přidej do kořene novou knihu (vytvor_knihu) a ulož: strom.write(cesta, encoding="utf-8")"""
    # ▼ řešení
    strom = ET.parse(cesta)
    strom.getroot().append(vytvor_knihu(nazev, autor, rok))
    strom.write(cesta, encoding="utf-8", xml_declaration=True)
    # ▲


def pocet_podle_zanru(cesta: str) -> dict[str, int]:
    """Počet knih podle žánru (element zanr): {"drama": 2, "román": 3}."""
    # ▼ řešení
    koren = ET.parse(cesta).getroot()
    return dict(Counter(k.findtext("zanr") for k in koren.iter("kniha")))
    # ▲
