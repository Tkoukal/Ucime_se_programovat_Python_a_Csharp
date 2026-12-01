"""
TVOJE TESTY pro cvičení gui/g08_cviceni_bmi.py.
Dokud funkce nedoplníš, testy se přeskočí (žlutě). Pak musí být zelené.
Přidej si další testy – třeba pro hranici 25.0 nebo pro nulovou výšku.
"""
import pytest

from gui import g08_cviceni_bmi as bmi


def _nebo_preskoc(funkce, *argumenty):
    try:
        return funkce(*argumenty)
    except NotImplementedError:
        pytest.skip("Cvičení ještě není doplněné.")


def test_bmi_70kg_175cm():
    assert _nebo_preskoc(bmi.spocitej_bmi, 70, 175) == pytest.approx(22.86, abs=0.01)


@pytest.mark.parametrize("hodnota, ocekavano", [(17.0, "podváha"), (22.0, "norma"), (27.5, "nadváha"), (31.0, "obezita")])
def test_kategorie(hodnota, ocekavano):
    assert _nebo_preskoc(bmi.kategorie, hodnota) == ocekavano
