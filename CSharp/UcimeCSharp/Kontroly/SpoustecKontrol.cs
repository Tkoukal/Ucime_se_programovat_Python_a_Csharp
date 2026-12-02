using System.Diagnostics;
using UcimeCSharp.Engine;

namespace UcimeCSharp.Kontroly;

/// <summary>Seznam všech kontrol cvičení a jejich spouštění.</summary>
public static class SpoustecKontrol
{
    public sealed record Kontrola(int Cislo, string Nazev, string Soubor, Action<Tester> Spust);

    public static readonly List<Kontrola> Vsechny = new()
    {
        new(1,  "Proměnné a typy",          "Cviceni/Cv01_Promenne.cs",  Kontrola01.Spust),
        new(2,  "Podmínky",                 "Cviceni/Cv02_Podminky.cs",  Kontrola02.Spust),
        new(3,  "Cykly",                    "Cviceni/Cv03_Cykly.cs",     Kontrola03.Spust),
        new(4,  "Pole a kolekce",           "Cviceni/Cv04_Kolekce.cs",   Kontrola04.Spust),
        new(5,  "Metody",                   "Cviceni/Cv05_Metody.cs",    Kontrola05.Spust),
        new(6,  "Řetězce",                  "Cviceni/Cv06_Retezce.cs",   Kontrola06.Spust),
        new(7,  "Výjimky",                  "Cviceni/Cv07_Vyjimky.cs",   Kontrola07.Spust),
        new(8,  "Debugování – oprav chyby", "Cviceni/Cv08_Debug.cs",     Kontrola08.Spust),
        new(9,  "Třídy a objekty",          "Cviceni/Cv09_Tridy.cs",     Kontrola09.Spust),
        new(10, "LINQ",                     "Cviceni/Cv10_Linq.cs",      Kontrola10.Spust),
        new(11, "Soubory, CSV a JSON",      "Cviceni/Cv11_Soubory.cs",   Kontrola11.Spust),
        new(12, "XML",                      "Cviceni/Cv12_Xml.cs",       Kontrola12.Spust),
        new(13, "Windows a .NET knihovna",  "Cviceni/Cv13_Windows.cs",   Kontrola13.Spust),
        new(14, "Škola – zápočet a zkouška", "Cviceni/Cv14_Skola.cs", t => Kontrola14.Spust(t)),
    };

    public static bool ZastavitVDebuggeru { get; set; }

    public static void Menu(Postup postup)
    {
        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis("Kontrola cvičení", ConsoleColor.Yellow);
#if RESENI
            Konzole.Radek("  ⚠ Běží konfigurace RESENI – kontroluje se vzorové řešení, ne tvůj kód!", ConsoleColor.Red);
#endif
            Console.WriteLine();
            foreach (var k in Vsechny)
            {
                postup.Cviceni.TryGetValue(k.Cislo, out var stav);
                Konzole.Pis($"  {k.Cislo,2}) ", ConsoleColor.White);
                Konzole.Pis($"{k.Nazev,-28}", ConsoleColor.Gray);
                if (stav == null) Konzole.Radek("nezkoušeno", ConsoleColor.DarkGray);
                else
                {
                    Konzole.ProgressBar(stav.Splneno, stav.Celkem, 15);
                    Konzole.Radek(stav.Hotovo ? "  ✔ hotovo" : $"  {stav.Splneno}/{stav.Celkem}", stav.Hotovo ? ConsoleColor.Green : ConsoleColor.Yellow);
                }
            }
            Console.WriteLine();
            Konzole.Radek("   V) Zkontrolovat všechno", ConsoleColor.Gray);
            Konzole.Radek($"   D) Zastavovat v debuggeru před každým testem: {(ZastavitVDebuggeru ? "ZAPNUTO" : "vypnuto")}" +
                          (Debugger.IsAttached ? "" : "  (funguje jen při spuštění přes F5)"), ConsoleColor.Gray);
            Konzole.Radek("   0) Zpět", ConsoleColor.Gray);
            Console.WriteLine();
            Konzole.Tip("Cvičení piš ve Visual Studiu do složky `Cviceni`, ulož (Ctrl+S) a spusť aplikaci znovu (F5). Kontrola uvidí novou verzi.");
            Console.WriteLine();
            string volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            if (volba is "0" or "" or "Q") return;
            if (volba == "D") { ZastavitVDebuggeru = !ZastavitVDebuggeru; continue; }
            if (volba == "V")
            {
                Konzole.Smaz();
                foreach (var k in Vsechny) Spust(k, postup, pauza: false);
                Konzole.Pokracuj();
                continue;
            }
            if (int.TryParse(volba, out int n)) SpustJednu(n, postup);
        }
    }

    public static void SpustJednu(int cislo, Postup postup)
    {
        var k = Vsechny.FirstOrDefault(x => x.Cislo == cislo);
        if (k == null) return;
        Konzole.Smaz();
        Spust(k, postup, pauza: true);
    }

    public static Tester Spust(Kontrola k, Postup? postup, bool pauza)
    {
        var tester = new Tester { ZastavitVDebuggeru = ZastavitVDebuggeru };
        Konzole.Nadpis($"Kontrola {k.Cislo}: {k.Nazev}", ConsoleColor.Yellow);
        Konzole.Radek($"  soubor: {k.Soubor}", ConsoleColor.DarkGray);
        k.Spust(tester);

        Console.WriteLine();
        Konzole.Pis("  Splněno: ");
        Konzole.ProgressBar(tester.Uspesne, tester.Celkem, 20);
        Konzole.Radek($"  ({tester.Uspesne}/{tester.Celkem})");
        if (tester.Uspesne == tester.Celkem) Konzole.Uspech("Všechno funguje! 🎉");
        else if (tester.Neuspesne > 0)
            Konzole.Tip("Nefunguje to? Polož breakpoint (F9) na první řádek své metody, zapni volbu D v menu kontrol a spusť přes F5. Pak krokuj F10/F11 a sleduj okno Locals.");
        Console.WriteLine();

        if (postup != null)
        {
            postup.Cviceni[k.Cislo] = new StavCviceni { Splneno = tester.Uspesne, Celkem = tester.Celkem, Naposledy = DateTime.Now };
            postup.Uloz();
        }
        if (pauza) Konzole.Pokracuj();
        return tester;
    }
}
