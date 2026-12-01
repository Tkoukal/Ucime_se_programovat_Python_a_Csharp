using System.Xml.Linq;
using UcimeCSharp.Engine;

namespace UcimeCSharp.Kontroly;

public static class Kontrola08
{
    public static void Spust(Tester t)
    {
        t.Over("SoucetPole([1, 2, 3]) = 6", () => Cv08.SoucetPole(new[] { 1, 2, 3 }), 6);
        t.Over("Prumer([1, 2]) = 1.5", () => Cv08.Prumer(new[] { 1, 2 }), 1.5);
        t.Over("ObratText(\"abc\")", () => Cv08.ObratText("abc"), "cba");
        t.Over("NajdiIndex([a, B, c], \"c\") = 2", () => Cv08.NajdiIndex(new() { "a", "B", "c" }, "c"), 2);
        t.Over("NajdiIndex([a, B, c], \"b\") = 1", () => Cv08.NajdiIndex(new() { "a", "B", "c" }, "b"), 1);
        t.Over("PocetVetsichNez([1, 5, 7], 5) = 1", () => Cv08.PocetVetsichNez(new[] { 1, 5, 7 }, 5), 1);
        t.Over("CenaSDph(100, 21) = 121", () => Cv08.CenaSDph(100m, 21), 121m);
        t.Over("Hodnoceni(95) = \"výborně\"", () => Cv08.Hodnoceni(95), "výborně");
        t.Over("Hodnoceni(60) = \"dobře\"", () => Cv08.Hodnoceni(60), "dobře");
        t.Over("NejdelsiSlovo(\"kočka leze dírou\") = 5", () => Cv08.NejdelsiSlovo("kočka leze dírou"), 5);
    }
}

public static class Kontrola09
{
    public static void Spust(Tester t)
    {
        t.Over("new Ucet(\"Jan\").Majitel", () => new Cv09.Ucet("Jan").Majitel, "Jan");
        t.OverVyjimku<ArgumentException>("new Ucet(\"\") vyhodí ArgumentException", () => new Cv09.Ucet(""));
        t.Over("Vloz(100) → Zustatek 100", () => { var u = new Cv09.Ucet("Jan"); u.Vloz(100); return u.Zustatek; }, 100m);
        t.OverVyjimku<ArgumentException>("Vloz(-5) vyhodí ArgumentException", () => new Cv09.Ucet("Jan").Vloz(-5));
        t.Over("Vloz(100), Vyber(30) → 70", () => { var u = new Cv09.Ucet("Jan"); u.Vloz(100); u.Vyber(30); return u.Zustatek; }, 70m);
        t.OverVyjimku<InvalidOperationException>("Vyber víc, než je na účtu", () => { var u = new Cv09.Ucet("Jan"); u.Vloz(10); u.Vyber(50); });
        t.Over("Historie", () => { var u = new Cv09.Ucet("Jan"); u.Vloz(100); u.Vyber(30); return u.Historie; }, new List<string> { "+100", "-30" });
        t.Over("ToString()", () => { var u = new Cv09.Ucet("Jan"); u.Vloz(100); return u.ToString(); }, "Jan: 100 Kč");
        t.Over("Obdelnik(3, 4).Obsah() = 12", () => new Cv09.Obdelnik(3, 4).Obsah(), 12.0);
        t.Over("Obdelnik(3, 4).Obvod() = 14", () => new Cv09.Obdelnik(3, 4).Obvod(), 14.0);
        t.Over("Obdelnik(2, 2).JeCtverec", () => new Cv09.Obdelnik(2, 2).JeCtverec, true);
        t.Over("Kruh(2).Obsah() = 4π", () => new Cv09.Kruh(2).Obsah(), 4 * Math.PI);
        t.Over("Kruh(1).Popis() (dědí z Tvar)", () => new Cv09.Kruh(1).Popis(), $"Kruh s obsahem {Math.PI:0.##}");
        t.Over("CelkovyObsah([Obdelnik 2×3, Kruh 1])", () => Cv09.CelkovyObsah(new() { new Cv09.Obdelnik(2, 3), new Cv09.Kruh(1) }), 6 + Math.PI);
    }
}

public static class Kontrola10
{
    private static List<Produkt> Vzorek() => new()
    {
        new("Jablko", "Ovoce", 5m, 10),
        new("Banán", "Ovoce", 7m, 0),
        new("Rohlík", "Pečivo", 3m, 100),
        new("Chléb", "Pečivo", 40m, 5),
        new("Mléko", "Mléčné", 25m, 8),
    };

    public static void Spust(Tester t)
    {
        t.Over("NazvyLevnejsichNez(10)", () => Cv10.NazvyLevnejsichNez(Vzorek(), 10m), new List<string> { "Banán", "Jablko", "Rohlík" });
        t.Over("HodnotaSkladu = 750", () => Cv10.HodnotaSkladu(Vzorek()), 750m);
        t.Over("NejdrazsiV(\"Pečivo\")", () => Cv10.NejdrazsiV(Vzorek(), "Pečivo")?.Nazev, "Chléb");
        t.Over("NejdrazsiV(\"Maso\") = null", () => Cv10.NejdrazsiV(Vzorek(), "Maso"), null);
        t.Over("PocetPodleKategorie", () => Cv10.PocetPodleKategorie(Vzorek()),
            new Dictionary<string, int> { ["Ovoce"] = 2, ["Pečivo"] = 2, ["Mléčné"] = 1 });
        t.Over("DruheMocninyLichych([1..5])", () => Cv10.DruheMocninyLichych(new[] { 1, 2, 3, 4, 5 }), new List<int> { 1, 9, 25 });
        t.Over("NecoVyprodano = true", () => Cv10.NecoVyprodano(Vzorek()), true);
        t.Over("PrumernaCenaPodleKategorie", () => Cv10.PrumernaCenaPodleKategorie(Vzorek()),
            new Dictionary<string, decimal> { ["Ovoce"] = 6m, ["Pečivo"] = 21.5m, ["Mléčné"] = 25m });
        t.Over("Stranka(2, 2)", () => Cv10.Stranka(Vzorek(), 2, 2), new List<string> { "Rohlík", "Chléb" });
    }
}

public static class Kontrola11
{
    public static void Spust(Tester t)
    {
        string csv = Data.Cesta("produkty.csv");
        t.Over("PocetRadku(uvod.txt) = 3", () => Cv11.PocetRadku(Data.Cesta("uvod.txt")), 3);
        t.Over("NactiCsv – počet produktů = 8", () => Cv11.NactiCsv(csv).Count, 8);
        t.Over("NactiCsv – první produkt", () => Cv11.NactiCsv(csv)[0], new Produkt("Jablko", "Ovoce", 4.90m, 120));
        t.Over("NactiCsv – Sýr Eidam stojí 39,90", () => Cv11.NactiCsv(csv)[7].Cena, 39.90m);

        string docasny = Path.Combine(Path.GetTempPath(), "ucime_test_" + Guid.NewGuid().ToString("N") + ".csv");
        try
        {
            var puvodni = new List<Produkt> { new("Káva", "Nápoje", 129.5m, 3), new("Čaj", "Nápoje", 59m, 10) };
            t.Over("UlozCsv + NactiCsv vrátí stejná data", () => { Cv11.UlozCsv(docasny, puvodni); return Cv11.NactiCsv(docasny); }, puvodni);
            t.OverPlati("UlozCsv zapíše hlavičku", () => File.ReadLines(docasny).First() == "Nazev;Kategorie;Cena;Skladem",
                "první řádek měl být Nazev;Kategorie;Cena;Skladem");
        }
        finally { if (File.Exists(docasny)) File.Delete(docasny); }

        string log = Path.Combine(Path.GetTempPath(), "ucime_log_" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            t.Over("PridejDoLogu 2× → 2 řádky", () =>
            {
                Cv11.PridejDoLogu(log, new DateTime(2026, 1, 5), "start");
                Cv11.PridejDoLogu(log, new DateTime(2026, 1, 6), "konec");
                return File.ReadAllLines(log);
            }, new[] { "[2026-01-05] start", "[2026-01-06] konec" });
        }
        finally { if (File.Exists(log)) File.Delete(log); }

        var p = new Produkt("Sýr", "Mléčné", 39.9m, 12);
        t.OverPlati("NaJson obsahuje \"Nazev\":\"S…\"", () => Cv11.NaJson(p).Contains("\"Nazev\":"), "JSON měl obsahovat klíč \"Nazev\"");
        t.Over("ZJson(NaJson(p)) == p", () => Cv11.ZJson(Cv11.NaJson(p)), p);
        t.Over("PocetChybnychRadku(produkty_chybne.csv) = 4", () => Cv11.PocetChybnychRadku(Data.Cesta("produkty_chybne.csv")), 4);
    }
}

public static class Kontrola12
{
    public static void Spust(Tester t)
    {
        string xml = Data.Cesta("knihovna.xml");
        t.Over("NazvyKnih – počet 5", () => Cv12.NazvyKnih(xml).Count, 5);
        t.Over("NazvyKnih – první", () => Cv12.NazvyKnih(xml)[0], "R.U.R.");
        t.Over("KnihyAutora(\"Karel Čapek\")", () => Cv12.KnihyAutora(xml, "Karel Čapek"), new List<string> { "R.U.R.", "Válka s mloky", "Bílá nemoc" });
        t.Over("NejstarsiRok = 1855", () => Cv12.NejstarsiRok(xml), 1855);
        t.OverPlati("VytvorKnihu – struktura elementu", () =>
        {
            var e = Cv12.VytvorKnihu("Krakatit", "Karel Čapek", 1924);
            return e.Name == "kniha" && (int?)e.Attribute("rok") == 1924
                   && (string?)e.Element("nazev") == "Krakatit" && (string?)e.Element("autor") == "Karel Čapek";
        }, "očekáván <kniha rok=\"1924\"><nazev>Krakatit</nazev><autor>Karel Čapek</autor></kniha>");

        string kopie = Path.Combine(Path.GetTempPath(), "ucime_knihovna_" + Guid.NewGuid().ToString("N") + ".xml");
        try
        {
            File.Copy(xml, kopie);
            t.Over("PridejKnihu → 6 knih a poslední je Krakatit", () =>
            {
                Cv12.PridejKnihu(kopie, "Krakatit", "Karel Čapek", 1924);
                var nazvy = XDocument.Load(kopie).Descendants("kniha").Select(k => (string?)k.Element("nazev")).ToList();
                return nazvy.Count == 6 && nazvy[^1] == "Krakatit";
            }, true);
        }
        finally { if (File.Exists(kopie)) File.Delete(kopie); }

        t.Over("PocetPodleZanru", () => Cv12.PocetPodleZanru(xml), new Dictionary<string, int> { ["drama"] = 2, ["román"] = 3 });
    }
}

public static class Kontrola13
{
    public static void Spust(Tester t)
    {
        t.Over("SlozCestu", () => Cv13.SlozCestu("slozka", "a.txt"), Path.Combine("slozka", "a.txt"));
        t.Over("PriponaBezTecky(\"Foto/Dovolena.JPG\")", () => Cv13.PriponaBezTecky(Path.Combine("Foto", "Dovolena.JPG")), "jpg");
        t.Over("PriponaBezTecky(\"README\")", () => Cv13.PriponaBezTecky("README"), "");

        string slozka = Path.Combine(Path.GetTempPath(), "ucime_slozka_" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(slozka, "pod"));
            File.WriteAllText(Path.Combine(slozka, "b.txt"), "12345");        // 5 B
            File.WriteAllText(Path.Combine(slozka, "a.txt"), "123");          // 3 B
            File.WriteAllText(Path.Combine(slozka, "c.log"), "1");            // 1 B
            File.WriteAllText(Path.Combine(slozka, "pod", "d.txt"), "1234");  // 4 B
            t.Over("SouboryVeSlozce(*.txt)", () => Cv13.SouboryVeSlozce(slozka, "*.txt"), new List<string> { "a.txt", "b.txt" });
            t.Over("VelikostSlozky = 13 B", () => Cv13.VelikostSlozky(slozka), 13L);
            t.Over("ZalohujTexty → složka Zaloha_20260102 se 2 soubory", () =>
            {
                string cil = Cv13.ZalohujTexty(slozka, new DateTime(2026, 1, 2));
                return Path.GetFileName(cil) == "Zaloha_20260102" && Directory.GetFiles(cil).Length == 2;
            }, true);
        }
        finally { if (Directory.Exists(slozka)) Directory.Delete(slozka, true); }

        t.Over("DnuMezi(1.1.2026, 1.3.2026) = 59", () => Cv13.DnuMezi(new DateTime(2026, 1, 1), new DateTime(2026, 3, 1)), 59);
        t.Over("JeVikend(sobota 5.12.2026)", () => Cv13.JeVikend(new DateTime(2026, 12, 5)), true);
        t.Over("JeVikend(pondělí 7.12.2026)", () => Cv13.JeVikend(new DateTime(2026, 12, 7)), false);
        t.Over("SlozkaDokumenty", () => Cv13.SlozkaDokumenty(), Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
    }
}
