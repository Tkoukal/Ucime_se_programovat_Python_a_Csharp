using UcimeCSharp.Engine;

namespace UcimeCSharp.Kontroly;

// Kontroly cvičení. Klidně si je přečti – je to dobrá ukázka, jak se kód testuje.
// Každé Over(...) zavolá tvoji metodu a porovná výsledek s očekávanou hodnotou.

public static class Kontrola01
{
    public static void Spust(Tester t)
    {
        t.Over("Soucet(2, 3) = 5", () => Cv01.Soucet(2, 3), 5);
        t.Over("Soucet(-4, 4) = 0", () => Cv01.Soucet(-4, 4), 0);
        t.Over("PrumerTri(1, 2, 4) = 2.333…", () => Cv01.PrumerTri(1, 2, 4), 7.0 / 3);
        t.Over("Pozdrav(\"Petře\")", () => Cv01.Pozdrav("Petře"), "Ahoj, Petře!");
        t.Over("NaCislo(\"42\") = 42", () => Cv01.NaCislo("42"), 42);
        t.Over("CelsiusNaFahrenheit(100) = 212", () => Cv01.CelsiusNaFahrenheit(100), 212.0);
        t.Over("CelsiusNaFahrenheit(-40) = -40", () => Cv01.CelsiusNaFahrenheit(-40), -40.0);
        t.OverVystup("VypisVizitku(\"Eva\", 30)", () => Cv01.VypisVizitku("Eva", 30), "Jméno: Eva\nVěk: 30");
        t.Over("DeleniSeZbytkem(17, 5)", () => Cv01.DeleniSeZbytkem(17, 5), "17 / 5 = 3 zbytek 2");
    }
}

public static class Kontrola02
{
    public static void Spust(Tester t)
    {
        t.Over("JeSude(4) = true", () => Cv02.JeSude(4), true);
        t.Over("JeSude(7) = false", () => Cv02.JeSude(7), false);
        t.Over("JeSude(-2) = true", () => Cv02.JeSude(-2), true);
        t.Over("Znamka(95) = \"1\"", () => Cv02.Znamka(95), "1");
        t.Over("Znamka(75) = \"2\" (hranice!)", () => Cv02.Znamka(75), "2");
        t.Over("Znamka(44) = \"5\"", () => Cv02.Znamka(44), "5");
        t.Over("Znamka(101) = \"neplatné\"", () => Cv02.Znamka(101), "neplatné");
        t.Over("Max3(1, 9, 3) = 9", () => Cv02.Max3(1, 9, 3), 9);
        t.Over("Max3(-5, -2, -9) = -2", () => Cv02.Max3(-5, -2, -9), -2);
        t.Over("JePrestupny(2024) = true", () => Cv02.JePrestupny(2024), true);
        t.Over("JePrestupny(1900) = false", () => Cv02.JePrestupny(1900), false);
        t.Over("JePrestupny(2000) = true", () => Cv02.JePrestupny(2000), true);
        t.Over("DenVTydnu(3) = \"středa\"", () => Cv02.DenVTydnu(3), "středa");
        t.Over("DenVTydnu(9) = \"neplatný den\"", () => Cv02.DenVTydnu(9), "neplatný den");
        t.Over("CenaVstupenky(6, false) = 0", () => Cv02.CenaVstupenky(6, false), 0);
        t.Over("CenaVstupenky(15, false) = 80", () => Cv02.CenaVstupenky(15, false), 80);
        t.Over("CenaVstupenky(22, true) = 100", () => Cv02.CenaVstupenky(22, true), 100);
        t.Over("CenaVstupenky(30, true) = 150", () => Cv02.CenaVstupenky(30, true), 150);
        t.Over("CenaVstupenky(70, false) = 100", () => Cv02.CenaVstupenky(70, false), 100);
    }
}

public static class Kontrola03
{
    public static void Spust(Tester t)
    {
        t.Over("SoucetDo(5) = 15", () => Cv03.SoucetDo(5), 15);
        t.Over("SoucetDo(0) = 0", () => Cv03.SoucetDo(0), 0);
        t.Over("Faktorial(0) = 1", () => Cv03.Faktorial(0), 1L);
        t.Over("Faktorial(5) = 120", () => Cv03.Faktorial(5), 120L);
        t.Over("Faktorial(20)", () => Cv03.Faktorial(20), 2432902008176640000L);
        t.Over("PocetDelitelu(12) = 6", () => Cv03.PocetDelitelu(12), 6);
        t.Over("PocetDelitelu(7) = 2", () => Cv03.PocetDelitelu(7), 2);
        t.Over("Odpocet(3)", () => Cv03.Odpocet(3), "3 2 1 Start!");
        t.Over("Odpocet(0)", () => Cv03.Odpocet(0), "Start!");
        t.Over("JePrvocislo(2) = true", () => Cv03.JePrvocislo(2), true);
        t.Over("JePrvocislo(1) = false", () => Cv03.JePrvocislo(1), false);
        t.Over("JePrvocislo(97) = true", () => Cv03.JePrvocislo(97), true);
        t.Over("JePrvocislo(91) = false (7·13)", () => Cv03.JePrvocislo(91), false);
        t.Over("Trojuhelnik(3)", () => Cv03.Trojuhelnik(3), "*\n**\n***");
        t.Over("CifernySoucet(1234) = 10", () => Cv03.CifernySoucet(1234), 10);
        t.Over("SoucetSPreskakovanim(5) = 12", () => Cv03.SoucetSPreskakovanim(5), 12);
        t.Over("SoucetSPreskakovanim(100) = 61", () => Cv03.SoucetSPreskakovanim(100), 61);
    }
}

public static class Kontrola04
{
    public static void Spust(Tester t)
    {
        t.Over("NajdiMax([3, 9, 2]) = 9", () => Cv04.NajdiMax(new[] { 3, 9, 2 }), 9);
        t.Over("NajdiMax([-3, -1]) = -1", () => Cv04.NajdiMax(new[] { -3, -1 }), -1);
        t.OverVyjimku<InvalidOperationException>("NajdiMax([]) vyhodí InvalidOperationException", () => Cv04.NajdiMax(Array.Empty<int>()));
        t.Over("Obrat([1, 2, 3])", () => Cv04.Obrat(new[] { 1, 2, 3 }), new[] { 3, 2, 1 });
        t.OverPlati("Obrat nemění původní pole", () => { var p = new[] { 1, 2 }; Cv04.Obrat(p); return p[0] == 1; });
        t.Over("JenSuda([1..6])", () => Cv04.JenSuda(new List<int> { 1, 2, 3, 4, 5, 6 }), new List<int> { 2, 4, 6 });
        t.Over("PocetZnaku(\"aha\")", () => Cv04.PocetZnaku("aha"), new Dictionary<char, int> { ['a'] = 2, ['h'] = 1 });
        t.Over("PocetZnaku(\"a b a\") – bez mezer", () => Cv04.PocetZnaku("a b a"), new Dictionary<char, int> { ['a'] = 2, ['b'] = 1 });
        t.Over("Prumer([1, 2, 3, 4]) = 2.5", () => Cv04.Prumer(new List<double> { 1, 2, 3, 4 }), 2.5);
        t.Over("Prumer([]) = 0", () => Cv04.Prumer(new List<double>()), 0.0);
        var zaznamy = new[] { "Eva:777123456", "Petr:603000111" };
        t.Over("NajdiTelefon(…, \"Petr\")", () => Cv04.NajdiTelefon(zaznamy, "Petr"), "603000111");
        t.Over("NajdiTelefon(…, \"Karel\")", () => Cv04.NajdiTelefon(zaznamy, "Karel"), "neznámé");
        t.Over("SpojBezDuplicit", () => Cv04.SpojBezDuplicit(new() { "a", "b", "a" }, new() { "c", "b" }), new List<string> { "a", "b", "c" });
    }
}

public static class Kontrola05
{
    public static void Spust(Tester t)
    {
        t.Over("Mocnina(2, 10) = 1024", () => Cv05.Mocnina(2, 10), 1024L);
        t.Over("Mocnina(5, 0) = 1", () => Cv05.Mocnina(5, 0), 1L);
        t.Over("ZkusVydelit(10, 3, out v) → true, v = 3", () => { bool ok = Cv05.ZkusVydelit(10, 3, out int v); return ok && v == 3; }, true);
        t.Over("ZkusVydelit(1, 0, out v) → false, v = 0", () => { bool ok = Cv05.ZkusVydelit(1, 0, out int v); return !ok && v == 0; }, true);
        t.Over("Prohod(ref a, ref b)", () => { int a = 1, b = 2; Cv05.Prohod(ref a, ref b); return (a, b); }, (2, 1));
        t.Over("Fibonacci(0) = 0", () => Cv05.Fibonacci(0), 0);
        t.Over("Fibonacci(10) = 55", () => Cv05.Fibonacci(10), 55);
        t.Over("Opakuj(\"ab\")", () => Cv05.Opakuj("ab"), "abab");
        t.Over("Opakuj(\"ab\", 3, \"-\")", () => Cv05.Opakuj("ab", 3, "-"), "ab-ab-ab");
        t.Over("MinMax([4, -2, 9])", () => Cv05.MinMax(new[] { 4, -2, 9 }), (-2, 9));
        t.Over("Obsah(1) = π", () => Cv05.Obsah(1.0), Math.PI);
        t.Over("Obsah(3, 4) = 12", () => Cv05.Obsah(3.0, 4.0), 12.0);
    }
}

public static class Kontrola06
{
    public static void Spust(Tester t)
    {
        t.Over("PocetSamohlasek(\"Ahoj\") = 2", () => Cv06.PocetSamohlasek("Ahoj"), 2);
        t.Over("PocetSamohlasek(\"Příliš žluťoučký kůň\") = 7", () => Cv06.PocetSamohlasek("Příliš žluťoučký kůň"), 7);
        t.Over("JePalindrom(\"Jelenovi pivo nelej\")", () => Cv06.JePalindrom("Jelenovi pivo nelej"), true);
        t.Over("JePalindrom(\"ahoj\") = false", () => Cv06.JePalindrom("ahoj"), false);
        t.Over("Inicialy(\"Jan Amos Komenský\")", () => Cv06.Inicialy("Jan Amos Komenský"), "J. A. K.");
        t.Over("Inicialy(\"eva  nová\") – víc mezer, malá písmena", () => Cv06.Inicialy("eva  nová"), "E. N.");
        t.Over("ObracenaSlova(\"ahoj jak se máš\")", () => Cv06.ObracenaSlova("ahoj jak se máš"), "máš se jak ahoj");
        t.Over("Cenzura", () => Cv06.Cenzura("to je blbost a blbost", "blbost"), "to je ****** a ******");
        t.Over("NaNazevSouboru", () => Cv06.NaNazevSouboru("  Moje Poznámky 2024 "), "moje-poznámky-2024");
        t.Over("RadekTabulky(\"Chleba\", 35)", () => Cv06.RadekTabulky("Chleba", 35), "Chleba        35");
        t.Over("SpojCisla(4)", () => Cv06.SpojCisla(4), "1, 2, 3, 4");
        t.Over("SpojCisla(0)", () => Cv06.SpojCisla(0), "");
    }
}

public static class Kontrola07
{
    public static void Spust(Tester t)
    {
        t.Over("BezpecneNaCislo(\"12\", 0) = 12", () => Cv07.BezpecneNaCislo("12", 0), 12);
        t.Over("BezpecneNaCislo(\"abc\", -1) = -1", () => Cv07.BezpecneNaCislo("abc", -1), -1);
        t.Over("BezpecneNaCislo(null, 5) = 5", () => Cv07.BezpecneNaCislo(null, 5), 5);
        t.Over("Vydel(10, 4) = 2.5", () => Cv07.Vydel(10, 4), 2.5);
        t.OverVyjimku<DivideByZeroException>("Vydel(1, 0) vyhodí DivideByZeroException", () => Cv07.Vydel(1, 0));
        t.Over("OverVek(30) = 30", () => Cv07.OverVek(30), 30);
        t.OverVyjimku<ArgumentOutOfRangeException>("OverVek(-1) vyhodí ArgumentOutOfRangeException", () => Cv07.OverVek(-1));
        t.OverVyjimku<ArgumentOutOfRangeException>("OverVek(200) vyhodí ArgumentOutOfRangeException", () => Cv07.OverVek(200));
        t.Over("NactiPrvniRadek(uvod.txt)", () => Cv07.NactiPrvniRadek(Data.Cesta("uvod.txt")), "Ahoj!");
        t.Over("NactiPrvniRadek(neexistuje.txt)", () => Cv07.NactiPrvniRadek(Data.Cesta("neexistuje.txt")), "SOUBOR NENALEZEN");
        t.Over("NactiPrvniRadek(prazdny.txt)", () => Cv07.NactiPrvniRadek(Data.Cesta("prazdny.txt")), "");
        t.OverVyjimku<DirectoryNotFoundException>("NactiPrvniRadek(neexistující složka) – tuhle výjimku NEchytej",
            () => Cv07.NactiPrvniRadek(Path.Combine(Data.Slozka, "neni_slozka", "x.txt")));
        t.Over("SectiPlatna([\"1\",\"x\",\"2\",\"\"]) = 3", () => Cv07.SectiPlatna(new[] { "1", "x", "2", "" }), 3);
        var log = new List<string>();
        t.Over("ZkusSpustit(OK akce)", () => Cv07.ZkusSpustit(() => { }, log), "OK");
        t.Over("ZkusSpustit(int.Parse(\"x\"))", () => Cv07.ZkusSpustit(() => int.Parse("x"), log), "FormatException");
        t.OverPlati("finally: do logu se zapsalo 2× \"hotovo\"", () => log.Count == 2 && log.All(l => l == "hotovo"),
            "log měl obsahovat 2× \"hotovo\"");
        t.Over("Objednej(\"rohlík\", 3)", () => Cv07.Objednej("rohlík", 3), "Objednáno: 3× rohlík");
        t.OverVyjimku<Cv07.NeplatnaObjednavkaException>("Objednej(\"rohlík\", 0) vyhodí NeplatnaObjednavkaException", () => Cv07.Objednej("rohlík", 0));
    }
}
