"""
Ukázkové unit testy (pytest) – lekce 18.
Spuštění: Test → Test Explorer → Run All, nebo v terminálu ve složce projektu:  python -m pytest
Testujeme LOGIKU bez oken: proto je výpočet v GUI ukázkách vždy v samostatné funkci/třídě.
"""
import math
from datetime import date
from pathlib import Path

import pytest

from gui.g02_kalkulacka import vypocitej
from gui.g03_prevodnik import preved
from gui.g06_spravce_ukolu import SeznamUkolu
from gui.g07_prohlizec_dat import nacti_tabulku
from reseni import cv03, cv09, cv13
from spolecne import SLOZKA_DAT


# --- jednoduchý test: Arrange – Act – Assert ---
def test_kalkulacka_secte_a_vynasobi():
    vysledek = vypocitej("12×3+4")
    assert vysledek == 40


def test_kalkulacka_odmitne_nebezpecny_vyraz():
    with pytest.raises(ValueError):
        vypocitej("__import__('os')")


def test_prevod_eur_na_czk():
    assert preved(100, "EUR", "CZK") == pytest.approx(2500)


# --- parametrize: víc případů jedním testem ---
@pytest.mark.parametrize("n, ocekavano", [(2, True), (1, False), (97, True), (91, False), (0, False)])
def test_prvocisla(n, ocekavano):
    assert cv03.je_prvocislo(n) == ocekavano


# --- fixture: připravený objekt pro víc testů ---
@pytest.fixture
def ucet():
    u = cv09.Ucet("Jan")
    u.vloz(100)
    return u


def test_vyber_snizi_zustatek(ucet):
    ucet.vyber(30)
    assert ucet.zustatek == 70


def test_vyber_vic_nez_zustatek_vyhodi_chybu(ucet):
    with pytest.raises(RuntimeError):
        ucet.vyber(1000)


def test_kruh_ma_obsah_pi_r_na_druhou():
    assert cv09.Kruh(2).obsah() == pytest.approx(4 * math.pi)


# --- model bez okna (G06) ---
def test_seznam_ukolu_odmitne_prazdny_text():
    with pytest.raises(ValueError):
        SeznamUkolu().pridej("   ", "střední", "")


def test_seznam_ukolu_radi_nehotove_a_dulezite_nahoru():
    s = SeznamUkolu()
    s.pridej("nízký", "nízká", "")
    s.pridej("vysoký", "vysoká", "")
    s.pridej("hotový", "vysoká", "")
    s.ukoly[2].hotovo = True
    assert [u.text for u in s.serazene()] == ["vysoký", "nízký", "hotový"]


def test_seznam_ukolu_ulozi_a_nacte(tmp_path: Path):       # tmp_path = dočasná složka od pytestu
    s = SeznamUkolu()
    s.pridej("Koupit dárky", "vysoká", "2026-12-24")
    s.uloz(tmp_path / "ukoly.json")
    assert SeznamUkolu.nacti(tmp_path / "ukoly.json") == s


# --- načítání souborů (G07) ---
def test_nacti_csv_preskoci_prazdne_radky():
    sloupce, radky = nacti_tabulku(SLOZKA_DAT / "produkty.csv")
    assert sloupce == ["Nazev", "Kategorie", "Cena", "Skladem"]
    assert len(radky) == 8


def test_nacti_xml_vezme_atributy_i_elementy():
    sloupce, radky = nacti_tabulku(SLOZKA_DAT / "knihovna.xml")
    assert "@rok" in sloupce and "nazev" in sloupce
    assert len(radky) == 5


def test_zaloha_vytvori_slozku_s_datem(tmp_path: Path):
    (tmp_path / "a.txt").write_text("x", encoding="utf-8")
    cil = Path(cv13.zalohuj_texty(str(tmp_path), date(2026, 1, 2)))
    assert cil.name == "Zaloha_20260102"
    assert (cil / "a.txt").exists()
