"""
Kontroly cvičení. Klidně si je přečti – je to dobrá ukázka, jak se kód testuje.
Každé t.over(...) zavolá tvoji funkci a porovná výsledek s očekávanou hodnotou.
Parametr cv je modul se cvičením (cviceni/cvNN.py, nebo reseni/cvNN.py při kontrole řešení).
"""
import math
import os
import shutil
import tempfile
import uuid
import xml.etree.ElementTree as ET
from datetime import date
from pathlib import Path

from spolecne import Produkt, data_cesta, SLOZKA_DAT


def kontrola01(t, cv):
    t.over("soucet(2, 3) = 5", lambda: cv.soucet(2, 3), 5)
    t.over("soucet(-4, 4) = 0", lambda: cv.soucet(-4, 4), 0)
    t.over("prumer_tri(1, 2, 4) = 2.333…", lambda: cv.prumer_tri(1, 2, 4), 7 / 3)
    t.over('pozdrav("Petře")', lambda: cv.pozdrav("Petře"), "Ahoj, Petře!")
    t.over('na_cislo("42") = 42', lambda: cv.na_cislo("42"), 42)
    t.over("celsius_na_fahrenheit(100) = 212", lambda: cv.celsius_na_fahrenheit(100), 212.0)
    t.over("celsius_na_fahrenheit(-40) = -40", lambda: cv.celsius_na_fahrenheit(-40), -40.0)
    t.over_vystup('vypis_vizitku("Eva", 30)', lambda: cv.vypis_vizitku("Eva", 30), "Jméno: Eva\nVěk: 30")
    t.over("deleni_se_zbytkem(17, 5)", lambda: cv.deleni_se_zbytkem(17, 5), "17 / 5 = 3 zbytek 2")


def kontrola02(t, cv):
    t.over("je_sude(4) = True", lambda: cv.je_sude(4), True)
    t.over("je_sude(7) = False", lambda: cv.je_sude(7), False)
    t.over("je_sude(-2) = True", lambda: cv.je_sude(-2), True)
    t.over('znamka(95) = "1"', lambda: cv.znamka(95), "1")
    t.over('znamka(75) = "2" (hranice!)', lambda: cv.znamka(75), "2")
    t.over('znamka(44) = "5"', lambda: cv.znamka(44), "5")
    t.over('znamka(101) = "neplatné"', lambda: cv.znamka(101), "neplatné")
    t.over("max3(1, 9, 3) = 9", lambda: cv.max3(1, 9, 3), 9)
    t.over("max3(-5, -2, -9) = -2", lambda: cv.max3(-5, -2, -9), -2)
    t.over("je_prestupny(2024) = True", lambda: cv.je_prestupny(2024), True)
    t.over("je_prestupny(1900) = False", lambda: cv.je_prestupny(1900), False)
    t.over("je_prestupny(2000) = True", lambda: cv.je_prestupny(2000), True)
    t.over('den_v_tydnu(3) = "středa"', lambda: cv.den_v_tydnu(3), "středa")
    t.over('den_v_tydnu(9) = "neplatný den"', lambda: cv.den_v_tydnu(9), "neplatný den")
    t.over("cena_vstupenky(6, False) = 0", lambda: cv.cena_vstupenky(6, False), 0)
    t.over("cena_vstupenky(15, False) = 80", lambda: cv.cena_vstupenky(15, False), 80)
    t.over("cena_vstupenky(22, True) = 100", lambda: cv.cena_vstupenky(22, True), 100)
    t.over("cena_vstupenky(30, True) = 150", lambda: cv.cena_vstupenky(30, True), 150)
    t.over("cena_vstupenky(70, False) = 100", lambda: cv.cena_vstupenky(70, False), 100)


def kontrola03(t, cv):
    t.over("soucet_do(5) = 15", lambda: cv.soucet_do(5), 15)
    t.over("soucet_do(0) = 0", lambda: cv.soucet_do(0), 0)
    t.over("faktorial(0) = 1", lambda: cv.faktorial(0), 1)
    t.over("faktorial(5) = 120", lambda: cv.faktorial(5), 120)
    t.over("faktorial(25)", lambda: cv.faktorial(25), 15511210043330985984000000)
    t.over("pocet_delitelu(12) = 6", lambda: cv.pocet_delitelu(12), 6)
    t.over("pocet_delitelu(7) = 2", lambda: cv.pocet_delitelu(7), 2)
    t.over("odpocet(3)", lambda: cv.odpocet(3), "3 2 1 Start!")
    t.over("odpocet(0)", lambda: cv.odpocet(0), "Start!")
    t.over("je_prvocislo(2) = True", lambda: cv.je_prvocislo(2), True)
    t.over("je_prvocislo(1) = False", lambda: cv.je_prvocislo(1), False)
    t.over("je_prvocislo(97) = True", lambda: cv.je_prvocislo(97), True)
    t.over("je_prvocislo(91) = False (7·13)", lambda: cv.je_prvocislo(91), False)
    t.over("trojuhelnik(3)", lambda: cv.trojuhelnik(3), "*\n**\n***")
    t.over("ciferny_soucet(1234) = 10", lambda: cv.ciferny_soucet(1234), 10)
    t.over("soucet_s_preskakovanim(5) = 12", lambda: cv.soucet_s_preskakovanim(5), 12)
    t.over("soucet_s_preskakovanim(100) = 61", lambda: cv.soucet_s_preskakovanim(100), 61)


def kontrola04(t, cv):
    t.over("najdi_max([3, 9, 2]) = 9", lambda: cv.najdi_max([3, 9, 2]), 9)
    t.over("najdi_max([-3, -1]) = -1", lambda: cv.najdi_max([-3, -1]), -1)
    t.over_vyjimku("najdi_max([]) vyhodí ValueError", ValueError, lambda: cv.najdi_max([]))
    t.over("obrat([1, 2, 3])", lambda: cv.obrat([1, 2, 3]), [3, 2, 1])

    def nemeni():
        p = [1, 2]
        cv.obrat(p)
        return p == [1, 2]
    t.over_plati("obrat nemění původní seznam", nemeni, "původní seznam se změnil")
    t.over("jen_suda([1..6])", lambda: cv.jen_suda([1, 2, 3, 4, 5, 6]), [2, 4, 6])
    t.over('pocet_znaku("aha")', lambda: cv.pocet_znaku("aha"), {"a": 2, "h": 1})
    t.over('pocet_znaku("a b a") – bez mezer', lambda: cv.pocet_znaku("a b a"), {"a": 2, "b": 1})
    t.over("prumer([1, 2, 3, 4]) = 2.5", lambda: cv.prumer([1, 2, 3, 4]), 2.5)
    t.over("prumer([]) = 0.0", lambda: cv.prumer([]), 0.0)
    zaznamy = ["Eva:777123456", "Petr:603000111"]
    t.over('najdi_telefon(…, "Petr")', lambda: cv.najdi_telefon(zaznamy, "Petr"), "603000111")
    t.over('najdi_telefon(…, "Karel")', lambda: cv.najdi_telefon(zaznamy, "Karel"), "neznámé")
    t.over("spoj_bez_duplicit", lambda: cv.spoj_bez_duplicit(["a", "b", "a"], ["c", "b"]), ["a", "b", "c"])
    t.over("min_max([4, -2, 9])", lambda: cv.min_max([4, -2, 9]), (-2, 9))


def kontrola05(t, cv):
    t.over("mocnina(2, 10) = 1024", lambda: cv.mocnina(2, 10), 1024)
    t.over("mocnina(5, 0) = 1", lambda: cv.mocnina(5, 0), 1)
    t.over("zkus_vydelit(10, 3) = (True, 3)", lambda: cv.zkus_vydelit(10, 3), (True, 3))
    t.over("zkus_vydelit(1, 0) = (False, 0)", lambda: cv.zkus_vydelit(1, 0), (False, 0))
    t.over("prohod(1, 2) = (2, 1)", lambda: cv.prohod(1, 2), (2, 1))
    t.over("fibonacci(0) = 0", lambda: cv.fibonacci(0), 0)
    t.over("fibonacci(10) = 55", lambda: cv.fibonacci(10), 55)
    t.over('opakuj("ab")', lambda: cv.opakuj("ab"), "abab")
    t.over('opakuj("ab", 3, "-")', lambda: cv.opakuj("ab", 3, "-"), "ab-ab-ab")
    t.over("secti_vse(1, 2, 3) = 6", lambda: cv.secti_vse(1, 2, 3), 6)
    t.over("secti_vse() = 0", lambda: cv.secti_vse(), 0)
    t.over("obsah(1) = π", lambda: cv.obsah(1), math.pi)
    t.over("obsah(3, 4) = 12", lambda: cv.obsah(3, 4), 12)


def kontrola06(t, cv):
    t.over('pocet_samohlasek("Ahoj") = 2', lambda: cv.pocet_samohlasek("Ahoj"), 2)
    t.over('pocet_samohlasek("Příliš žluťoučký kůň") = 7', lambda: cv.pocet_samohlasek("Příliš žluťoučký kůň"), 7)
    t.over('je_palindrom("Jelenovi pivo nelej")', lambda: cv.je_palindrom("Jelenovi pivo nelej"), True)
    t.over('je_palindrom("ahoj") = False', lambda: cv.je_palindrom("ahoj"), False)
    t.over('inicialy("Jan Amos Komenský")', lambda: cv.inicialy("Jan Amos Komenský"), "J. A. K.")
    t.over('inicialy("eva  nová") – víc mezer, malá písmena', lambda: cv.inicialy("eva  nová"), "E. N.")
    t.over('obracena_slova("ahoj jak se máš")', lambda: cv.obracena_slova("ahoj jak se máš"), "máš se jak ahoj")
    t.over("cenzura", lambda: cv.cenzura("to je blbost a blbost", "blbost"), "to je ****** a ******")
    t.over("na_nazev_souboru", lambda: cv.na_nazev_souboru("  Moje Poznámky 2024 "), "moje-poznámky-2024")
    t.over('radek_tabulky("Chleba", 35)', lambda: cv.radek_tabulky("Chleba", 35), "Chleba        35")
    t.over("spoj_cisla(4)", lambda: cv.spoj_cisla(4), "1, 2, 3, 4")
    t.over("spoj_cisla(0)", lambda: cv.spoj_cisla(0), "")
    t.over('prostredni_znaky("[ahoj]")', lambda: cv.prostredni_znaky("[ahoj]"), "ahoj")


def kontrola07(t, cv):
    t.over('bezpecne_na_cislo("12", 0) = 12', lambda: cv.bezpecne_na_cislo("12", 0), 12)
    t.over('bezpecne_na_cislo("abc", -1) = -1', lambda: cv.bezpecne_na_cislo("abc", -1), -1)
    t.over("bezpecne_na_cislo(None, 5) = 5", lambda: cv.bezpecne_na_cislo(None, 5), 5)
    t.over("vydel(10, 4) = 2.5", lambda: cv.vydel(10, 4), 2.5)
    t.over_vyjimku("vydel(1, 0) vyhodí ZeroDivisionError", ZeroDivisionError, lambda: cv.vydel(1, 0))
    t.over("over_vek(30) = 30", lambda: cv.over_vek(30), 30)
    t.over_vyjimku("over_vek(-1) vyhodí ValueError", ValueError, lambda: cv.over_vek(-1))
    t.over_vyjimku("over_vek(200) vyhodí ValueError", ValueError, lambda: cv.over_vek(200))
    t.over("nacti_prvni_radek(uvod.txt)", lambda: cv.nacti_prvni_radek(data_cesta("uvod.txt")), "Ahoj!")
    t.over("nacti_prvni_radek(neexistuje.txt)", lambda: cv.nacti_prvni_radek(data_cesta("neexistuje.txt")),
           "SOUBOR NENALEZEN")
    t.over("nacti_prvni_radek(prazdny.txt)", lambda: cv.nacti_prvni_radek(data_cesta("prazdny.txt")), "")
    t.over_vyjimku("nacti_prvni_radek(složka místo souboru) – tuhle chybu NEchytej", OSError,
                   lambda: cv.nacti_prvni_radek(str(SLOZKA_DAT)))
    t.over('secti_platna(["1","x","2",""]) = 3', lambda: cv.secti_platna(["1", "x", "2", ""]), 3)
    log = []
    t.over("zkus_spustit(akce bez chyby)", lambda: cv.zkus_spustit(lambda: None, log), "OK")
    t.over('zkus_spustit(int("x"))', lambda: cv.zkus_spustit(lambda: int("x"), log), "ValueError")
    t.over_plati('finally: do logu se zapsalo 2× "hotovo"', lambda: log == ["hotovo", "hotovo"],
                 'log měl obsahovat 2× "hotovo"')
    t.over('objednej("rohlík", 3)', lambda: cv.objednej("rohlík", 3), "Objednáno: 3× rohlík")
    t.over_vyjimku('objednej("rohlík", 0) vyhodí NeplatnaObjednavkaError', cv.NeplatnaObjednavkaError,
                   lambda: cv.objednej("rohlík", 0))


def kontrola08(t, cv):
    t.over("soucet_seznamu([1, 2, 3]) = 6", lambda: cv.soucet_seznamu([1, 2, 3]), 6)
    t.over("prumer([1, 2]) = 1.5", lambda: cv.prumer([1, 2]), 1.5)
    t.over('obrat_text("abc")', lambda: cv.obrat_text("abc"), "cba")
    t.over('najdi_index([a, B, c], "c") = 2', lambda: cv.najdi_index(["a", "B", "c"], "c"), 2)
    t.over('najdi_index([a, B, c], "b") = 1', lambda: cv.najdi_index(["a", "B", "c"], "b"), 1)
    t.over("pocet_vetsich_nez([1, 5, 7], 5) = 1", lambda: cv.pocet_vetsich_nez([1, 5, 7], 5), 1)

    def dvakrat():
        cv.pridej_polozku("a")
        return cv.pridej_polozku("b")
    t.over('pridej_polozku("a"); pridej_polozku("b") → ["b"]', dvakrat, ["b"])
    t.over('hodnoceni(95) = "výborně"', lambda: cv.hodnoceni(95), "výborně")
    t.over('hodnoceni(60) = "dobře"', lambda: cv.hodnoceni(60), "dobře")
    t.over('nejdelsi_slovo("kočka leze dírou") = 5', lambda: cv.nejdelsi_slovo("kočka leze dírou"), 5)


def kontrola09(t, cv):
    t.over('Ucet("Jan").majitel', lambda: cv.Ucet("Jan").majitel, "Jan")
    t.over_vyjimku('Ucet("") vyhodí ValueError', ValueError, lambda: cv.Ucet(""))

    def novy(*operace):
        u = cv.Ucet("Jan")
        for op, castka in operace:
            getattr(u, op)(castka)
        return u
    t.over("vloz(100) → zustatek 100", lambda: novy(("vloz", 100)).zustatek, 100)
    t.over_vyjimku("vloz(-5) vyhodí ValueError", ValueError, lambda: novy(("vloz", -5)))
    t.over("vloz(100), vyber(30) → 70", lambda: novy(("vloz", 100), ("vyber", 30)).zustatek, 70)
    t.over_vyjimku("vyber víc, než je na účtu → RuntimeError", RuntimeError, lambda: novy(("vloz", 10), ("vyber", 50)))
    t.over("historie", lambda: novy(("vloz", 100), ("vyber", 30)).historie, ["+100", "-30"])
    t.over("str(ucet)", lambda: str(novy(("vloz", 100))), "Jan: 100 Kč")

    def nejde_prepsat():
        u = cv.Ucet("Jan")
        try:
            u.zustatek = 1_000_000
        except AttributeError:
            return True
        return False
    t.over_plati("zustatek nejde zvenku přepsat (property bez setteru)", nejde_prepsat,
                 "u.zustatek = 1000000 prošlo – zustatek má být jen @property")
    t.over("Obdelnik(3, 4).obsah() = 12", lambda: cv.Obdelnik(3, 4).obsah(), 12)
    t.over("Obdelnik(3, 4).obvod() = 14", lambda: cv.Obdelnik(3, 4).obvod(), 14)
    t.over("Obdelnik(2, 2).je_ctverec", lambda: cv.Obdelnik(2, 2).je_ctverec, True)
    t.over("Kruh(2).obsah() = 4π", lambda: cv.Kruh(2).obsah(), 4 * math.pi)
    t.over("Kruh(1).popis() (zděděno z Tvar)", lambda: cv.Kruh(1).popis(), f"Kruh s obsahem {math.pi:.2f}")
    t.over("celkovy_obsah([Obdelnik 2×3, Kruh 1])",
           lambda: cv.celkovy_obsah([cv.Obdelnik(2, 3), cv.Kruh(1)]), 6 + math.pi)


def _vzorek():
    return [Produkt("Jablko", "Ovoce", 5, 10), Produkt("Banán", "Ovoce", 7, 0),
            Produkt("Rohlík", "Pečivo", 3, 100), Produkt("Chléb", "Pečivo", 40, 5),
            Produkt("Mléko", "Mléčné", 25, 8)]


def kontrola10(t, cv):
    t.over("nazvy_levnejsich_nez(10)", lambda: cv.nazvy_levnejsich_nez(_vzorek(), 10), ["Banán", "Jablko", "Rohlík"])
    t.over("hodnota_skladu = 750", lambda: cv.hodnota_skladu(_vzorek()), 750)
    t.over('nejdrazsi_v("Pečivo").nazev', lambda: cv.nejdrazsi_v(_vzorek(), "Pečivo").nazev, "Chléb")
    t.over('nejdrazsi_v("Maso") = None', lambda: cv.nejdrazsi_v(_vzorek(), "Maso"), None)
    t.over("pocet_podle_kategorie", lambda: cv.pocet_podle_kategorie(_vzorek()),
           {"Ovoce": 2, "Pečivo": 2, "Mléčné": 1})
    t.over("druhe_mocniny_lichych([1..5])", lambda: cv.druhe_mocniny_lichych([1, 2, 3, 4, 5]), [1, 9, 25])
    t.over("neco_vyprodano = True", lambda: cv.neco_vyprodano(_vzorek()), True)
    t.over("prumerna_cena_podle_kategorie", lambda: cv.prumerna_cena_podle_kategorie(_vzorek()),
           {"Ovoce": 6.0, "Pečivo": 21.5, "Mléčné": 25.0})
    t.over("stranka(2, 2)", lambda: cv.stranka(_vzorek(), 2, 2), ["Rohlík", "Chléb"])
    t.over("stranka(9, 2) – mimo rozsah", lambda: cv.stranka(_vzorek(), 9, 2), [])
    t.over("slovnik_cen", lambda: cv.slovnik_cen(_vzorek()[:2]), {"Jablko": 5})


def _docasny(pripona):
    return os.path.join(tempfile.gettempdir(), f"ucime_{uuid.uuid4().hex}{pripona}")


def kontrola11(t, cv):
    csv_soubor = data_cesta("produkty.csv")
    t.over("pocet_radku(uvod.txt) = 3", lambda: cv.pocet_radku(data_cesta("uvod.txt")), 3)
    t.over("nacti_csv – počet produktů = 8", lambda: len(cv.nacti_csv(csv_soubor)), 8)
    t.over("nacti_csv – první produkt", lambda: cv.nacti_csv(csv_soubor)[0], Produkt("Jablko", "Ovoce", 4.9, 120))
    t.over("nacti_csv – Sýr Eidam stojí 39,90", lambda: cv.nacti_csv(csv_soubor)[7].cena, 39.9)

    docasny = _docasny(".csv")
    try:
        puvodni = [Produkt("Káva", "Nápoje", 129.5, 3), Produkt("Čaj", "Nápoje", 59.0, 10)]

        def tam_a_zpet():
            cv.uloz_csv(docasny, puvodni)
            return cv.nacti_csv(docasny)
        t.over("uloz_csv + nacti_csv vrátí stejná data", tam_a_zpet, puvodni)

        def hlavicka():
            with open(docasny, encoding="utf-8") as f:
                return f.readline().strip() == "Nazev;Kategorie;Cena;Skladem"
        t.over_plati("uloz_csv zapíše hlavičku", hlavicka, "první řádek měl být Nazev;Kategorie;Cena;Skladem")
    finally:
        if os.path.exists(docasny):
            os.remove(docasny)

    log = _docasny(".txt")
    try:
        def dva_zapisy():
            cv.pridej_do_logu(log, date(2026, 1, 5), "start")
            cv.pridej_do_logu(log, date(2026, 1, 6), "konec")
            with open(log, encoding="utf-8") as f:
                return f.read().splitlines()
        t.over("pridej_do_logu 2× → 2 řádky", dva_zapisy, ["[2026-01-05] start", "[2026-01-06] konec"])
    finally:
        if os.path.exists(log):
            os.remove(log)

    p = Produkt("Sýr", "Mléčné", 39.9, 12)
    t.over_plati('na_json obsahuje "nazev": "Sýr"', lambda: '"nazev": "Sýr"' in cv.na_json(p),
                 'JSON měl obsahovat "nazev": "Sýr" (nezapomeň ensure_ascii=False)')
    t.over("z_json(na_json(p)) == p", lambda: cv.z_json(cv.na_json(p)), p)
    t.over("pocet_chybnych_radku(produkty_chybne.csv) = 4",
           lambda: cv.pocet_chybnych_radku(data_cesta("produkty_chybne.csv")), 4)


def kontrola12(t, cv):
    xml = data_cesta("knihovna.xml")
    t.over("nazvy_knih – počet 5", lambda: len(cv.nazvy_knih(xml)), 5)
    t.over("nazvy_knih – první", lambda: cv.nazvy_knih(xml)[0], "R.U.R.")
    t.over('knihy_autora("Karel Čapek")', lambda: cv.knihy_autora(xml, "Karel Čapek"),
           ["R.U.R.", "Válka s mloky", "Bílá nemoc"])
    t.over("nejstarsi_rok = 1855", lambda: cv.nejstarsi_rok(xml), 1855)

    def struktura():
        e = cv.vytvor_knihu("Krakatit", "Karel Čapek", 1924)
        return (e.tag == "kniha" and e.get("rok") == "1924"
                and e.findtext("nazev") == "Krakatit" and e.findtext("autor") == "Karel Čapek")
    t.over_plati("vytvor_knihu – struktura elementu", struktura,
                 'očekáván <kniha rok="1924"><nazev>Krakatit</nazev><autor>Karel Čapek</autor></kniha>')

    kopie = _docasny(".xml")
    try:
        shutil.copy(xml, kopie)

        def pridani():
            cv.pridej_knihu(kopie, "Krakatit", "Karel Čapek", 1924)
            nazvy = [k.findtext("nazev") for k in ET.parse(kopie).getroot().iter("kniha")]
            return len(nazvy) == 6 and nazvy[-1] == "Krakatit"
        t.over("pridej_knihu → 6 knih a poslední je Krakatit", pridani, True)
    finally:
        if os.path.exists(kopie):
            os.remove(kopie)
    t.over("pocet_podle_zanru", lambda: cv.pocet_podle_zanru(xml), {"drama": 2, "román": 3})


def kontrola13(t, cv):
    t.over("sloz_cestu", lambda: cv.sloz_cestu("slozka", "a.txt"), os.path.join("slozka", "a.txt"))
    t.over('pripona_bez_tecky("Foto/Dovolena.JPG")', lambda: cv.pripona_bez_tecky(os.path.join("Foto", "Dovolena.JPG")), "jpg")
    t.over('pripona_bez_tecky("README")', lambda: cv.pripona_bez_tecky("README"), "")

    slozka = Path(_docasny(""))
    try:
        (slozka / "pod").mkdir(parents=True)
        (slozka / "b.txt").write_text("12345", encoding="ascii")        # 5 B
        (slozka / "a.txt").write_text("123", encoding="ascii")          # 3 B
        (slozka / "c.log").write_text("1", encoding="ascii")            # 1 B
        (slozka / "pod" / "d.txt").write_text("1234", encoding="ascii")  # 4 B
        t.over("soubory_ve_slozce(*.txt)", lambda: cv.soubory_ve_slozce(str(slozka), "*.txt"), ["a.txt", "b.txt"])
        t.over("velikost_slozky = 13 B", lambda: cv.velikost_slozky(str(slozka)), 13)

        def zaloha():
            cil = Path(cv.zalohuj_texty(str(slozka), date(2026, 1, 2)))
            return cil.name == "Zaloha_20260102" and len(list(cil.iterdir())) == 2
        t.over("zalohuj_texty → složka Zaloha_20260102 se 2 soubory", zaloha, True)
    finally:
        shutil.rmtree(slozka, ignore_errors=True)

    t.over("dnu_mezi(1.1.2026, 1.3.2026) = 59", lambda: cv.dnu_mezi(date(2026, 1, 1), date(2026, 3, 1)), 59)
    t.over("je_vikend(sobota 5.12.2026)", lambda: cv.je_vikend(date(2026, 12, 5)), True)
    t.over("je_vikend(pondělí 7.12.2026)", lambda: cv.je_vikend(date(2026, 12, 7)), False)
    t.over("domovska_slozka", lambda: cv.domovska_slozka(), str(Path.home()))


# (číslo, název, modul cvičení, kontrolní funkce)
KONTROLY = [
    (1, "Proměnné a výpis", "cv01", kontrola01),
    (2, "Podmínky", "cv02", kontrola02),
    (3, "Cykly", "cv03", kontrola03),
    (4, "Kolekce", "cv04", kontrola04),
    (5, "Funkce", "cv05", kontrola05),
    (6, "Řetězce", "cv06", kontrola06),
    (7, "Výjimky", "cv07", kontrola07),
    (8, "Debugování – najdi chyby", "cv08", kontrola08),
    (9, "Třídy a objekty", "cv09", kontrola09),
    (10, "Comprehensions a collections", "cv10", kontrola10),
    (11, "Soubory, CSV, JSON", "cv11", kontrola11),
    (12, "XML", "cv12", kontrola12),
    (13, "Systém: cesty, složky, datum", "cv13", kontrola13),
]
