using UcimeCSharp.Engine;

namespace UcimeCSharp.Projekty;

/// <summary>
/// Mini-projekty od nejlehčího po nejtěžší. Každý procvičí to, co ses naučil v lekcích.
/// Postup: přečti si zadání → zkus program napsat SÁM (nový projekt: File → New → Project → Console App)
/// → teprve potom se podívej na vzorové řešení v této složce a spusť ho pro porovnání.
/// </summary>
public static class Katalog
{
    public sealed record Projekt(string Nazev, string PoLekci, int Obtiznost, string[] Zadani, string Soubor, Action Spust);

    public static readonly List<Projekt> Seznam = new()
    {
        new("Kalkulačka", "1–2", 1, new[]
        {
            "Program se zeptá na dvě čísla a operaci (+ - * /) a vypíše výsledek.",
            "- načítání vstupu: `Console.ReadLine()`, převod `double.Parse`",
            "- rozhodování podle operace: `switch`",
            "- dělení nulou ošetři hláškou (zatím stačí `if`)",
            "Bonus: opakuj výpočty, dokud uživatel nenapíše \"konec\"."
        }, "Projekty/P01_Kalkulacka.cs", P01_Kalkulacka.Spust),

        new("Hádání čísla", "3", 1, new[]
        {
            "Počítač si myslí číslo 1–100, ty hádáš. Po každém pokusu řekne \"víc\" nebo \"míň\".",
            "- náhodné číslo: `Random.Shared.Next(1, 101)`",
            "- cyklus `while`, dokud neuhodneš; počítej pokusy",
            "Bonus: obtížnost (1–10 / 1–100 / 1–1000) a nejlepší skóre."
        }, "Projekty/P02_HadaniCisla.cs", P02_HadaniCisla.Spust),

        new("Převodník jednotek", "5", 2, new[]
        {
            "Menu s převody: km↔míle, °C↔°F, kg↔libry. Každý převod = vlastní metoda.",
            "- metody s parametry a návratovou hodnotou",
            "- jedna metoda `NactiCislo(string vyzva)`, která se ptá, dokud nedostane číslo (TryParse)"
        }, "Projekty/P03_Prevodnik.cs", P03_Prevodnik.Spust),

        new("Šibenice", "4 + 6", 2, new[]
        {
            "Hra se slovy: program vybere slovo, ty hádáš písmena, máš 7 životů.",
            "- pole slov, `HashSet<char>` uhodnutých písmen",
            "- vykreslení slova jako `k _ č _ a`",
            "- práce s řetězci: `ToLower`, `Contains`, `string.Join`"
        }, "Projekty/P04_Sibenice.cs", P04_Sibenice.Spust),

        new("Správce úkolů (TODO list)", "4 + 9", 3, new[]
        {
            "Konzolový seznam úkolů: přidat, vypsat, označit hotové, smazat.",
            "- třída `Ukol` (Text, Hotovo, Vytvoreno) a `List<Ukol>`",
            "- menu v cyklu, ošetření špatného čísla (výjimky / TryParse)",
            "- uložení do textového souboru při ukončení a načtení při startu"
        }, "Projekty/P05_SpravceUkolu.cs", P05_SpravceUkolu.Spust),

        new("Evidence výdajů (CSV + LINQ)", "10 + 11", 4, new[]
        {
            "Načti Data/vydaje.csv, vypiš tabulku, součty podle kategorií a měsíců, přidej nový výdaj a ulož.",
            "- čtení/zápis CSV s českým formátem čísel (`CultureInfo(\"cs-CZ\")`)",
            "- LINQ: `GroupBy`, `Sum`, `OrderByDescending`",
            "- validace vstupu (datum `DateTime.TryParse`, částka `decimal.TryParse`)",
            "- export přehledu do JSON"
        }, "Projekty/P06_EvidenceVydaju.cs", P06_EvidenceVydaju.Spust),

        new("Knihovna v XML", "12", 4, new[]
        {
            "Správa knih uložených v XML: výpis, hledání podle autora/názvu, přidání a smazání knihy.",
            "- `XDocument.Load / Save`, `Descendants`, `Attribute`, `Element`",
            "- hledání bez ohledu na velikost písmen",
            "- soubor se ukládá do Dokumentů (`Environment.SpecialFolder.MyDocuments`)"
        }, "Projekty/P07_KnihovnaXml.cs", P07_KnihovnaXml.Spust),

        new("Průzkumník složek", "13", 5, new[]
        {
            "Konzolový \"Total Commander\": procházení složek, velikosti, hledání souborů, otevření souboru.",
            "- `DirectoryInfo`, `FileInfo`, `DriveInfo.GetDrives()`",
            "- rekurzivní výpočet velikosti, ošetření `UnauthorizedAccessException`",
            "- otevření souboru výchozí aplikací Windows: `Process.Start(new ProcessStartInfo(cesta) { UseShellExecute = true })`"
        }, "Projekty/P08_Pruzkumnik.cs", P08_Pruzkumnik.Spust),
    };

    public static void Menu()
    {
        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis("Projekty – od nejlehčího po nejtěžší", ConsoleColor.Green);
            Konzole.Radek("  Každý projekt si nejdřív zkus napsat SÁM. Pak spusť vzorové řešení a porovnej.", ConsoleColor.DarkGray);
            Console.WriteLine();
            for (int i = 0; i < Seznam.Count; i++)
            {
                var p = Seznam[i];
                Konzole.Pis($"  {i + 1}) ", ConsoleColor.White);
                Konzole.Pis($"{p.Nazev,-30}", ConsoleColor.Yellow);
                Konzole.Pis(new string('★', p.Obtiznost) + new string('☆', 5 - p.Obtiznost), ConsoleColor.DarkYellow);
                Konzole.Radek($"   po lekci {p.PoLekci}", ConsoleColor.DarkGray);
            }
            Console.WriteLine();
            Konzole.Radek("  GUI projekty (WinForms) najdeš v projektu UcimeCSharp.Gui – spusť ho přes pravé tlačítko → Set as Startup Project.", ConsoleColor.DarkGray);
            Console.WriteLine();
            string volba = Konzole.Vstup("  Číslo projektu (Enter = zpět): ");
            if (!int.TryParse(volba, out int n) || n < 1 || n > Seznam.Count) return;
            Detail(Seznam[n - 1]);
        }
    }

    private static void Detail(Projekt p)
    {
        Konzole.Smaz();
        Konzole.Nadpis($"Projekt: {p.Nazev}", ConsoleColor.Green);
        Console.WriteLine();
        Lekcovnik.VypisText(p.Zadani.ToList());
        Console.WriteLine();
        Konzole.Radek($"  Vzorové řešení: {p.Soubor}", ConsoleColor.DarkGray);
        Console.WriteLine();
        Konzole.Radek("  [S] spustit vzorové řešení   [Enter] zpět", ConsoleColor.DarkGray);
        if (Konzole.Klavesa().Key != ConsoleKey.S) return;

        Konzole.Smaz();
        try
        {
            p.Spust();
        }
        catch (Exception ex)
        {
            // Pojistka: i kdyby projekt spadl, výuková aplikace poběží dál.
            Konzole.Chyba($"Projekt spadl: {ex.GetType().Name}: {ex.Message}");
        }
        Konzole.Pokracuj("Projekt skončil. Pokračuj libovolnou klávesou…");
    }

    /// <summary>Společná pomůcka pro projekty: ptá se, dokud uživatel nezadá platné číslo.</summary>
    public static double NactiCislo(string vyzva)
    {
        while (true)
        {
            Console.Write(vyzva);
            string? text = Console.ReadLine();
            if (text == null) throw new EndOfStreamException("Vstup skončil.");
            if (double.TryParse(text.Replace('.', ','), NumberStyles.Float, CultureInfo.GetCultureInfo("cs-CZ"), out double cislo))
                return cislo;
            Konzole.Chyba("To není číslo, zkus to znovu.");
        }
    }
}
