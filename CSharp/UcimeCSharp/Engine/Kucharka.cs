namespace UcimeCSharp.Engine;

/// <summary>
/// Kuchařka "Co potřebuji?" - hledání receptů typu "přečíst CSV", "vybrat soubor", "spustit program".
/// Recepty jsou v souboru Kucharka.txt, klidně si přidej vlastní.
/// </summary>
public static class Kucharka
{
    public sealed record Recept(string Nazev, string KlicovaSlova, List<string> Radky);

    public static List<Recept> Nacti(string cesta)
    {
        var recepty = new List<Recept>();
        if (!File.Exists(cesta)) return recepty;
        string? nazev = null;
        string klice = "";
        var radky = new List<string>();
        foreach (var r in File.ReadAllLines(cesta, Encoding.UTF8))
        {
            if (r.StartsWith("## "))
            {
                if (nazev != null) recepty.Add(new Recept(nazev, klice, radky));
                nazev = r[3..].Trim();
                klice = "";
                radky = new List<string>();
            }
            else if (r.StartsWith("@klice ")) klice = r[7..];
            else if (nazev != null) radky.Add(r);
        }
        if (nazev != null) recepty.Add(new Recept(nazev, klice, radky));
        return recepty;
    }

    public static void Spust(string cesta)
    {
        var recepty = Nacti(cesta);
        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis("Kuchařka – co potřebuji?", ConsoleColor.Green);
            Konzole.Radek("  Napiš, co chceš udělat (např. \"csv\", \"vybrat soubor\", \"spustit program\", \"čas\").");
            Konzole.Radek("  Prázdný Enter = seznam všech receptů, \"q\" = zpět.", ConsoleColor.DarkGray);
            Console.WriteLine();
            string dotaz = Konzole.Vstup("  Hledat: ");
            if (dotaz.Equals("q", StringComparison.OrdinalIgnoreCase)) return;

            var slova = Konzole.BezDiakritiky(dotaz).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var nalezene = recepty
                .Select(r => (Recept: r, Skore: Skore(r, slova)))
                .Where(x => slova.Length == 0 || x.Skore > 0)
                .OrderByDescending(x => x.Skore)
                .Select(x => x.Recept)
                .ToList();

            if (nalezene.Count == 0)
            {
                Konzole.Chyba("Nic jsem nenašel. Zkus jiné slovo (bez diakritiky to funguje taky).");
                Konzole.Pokracuj();
                continue;
            }

            Console.WriteLine();
            for (int i = 0; i < nalezene.Count; i++)
                Konzole.Radek($"  {i + 1,2}) {nalezene[i].Nazev}", i == 0 && slova.Length > 0 ? ConsoleColor.White : ConsoleColor.Gray);
            Console.WriteLine();
            string volba = Konzole.Vstup("  Číslo receptu (Enter = zpět na hledání): ");
            if (int.TryParse(volba, out int n) && n >= 1 && n <= nalezene.Count)
                Zobraz(nalezene[n - 1]);
        }
    }

    private static int Skore(Recept r, string[] slova)
    {
        string nazev = Konzole.BezDiakritiky(r.Nazev);
        string klice = Konzole.BezDiakritiky(r.KlicovaSlova);
        string text = Konzole.BezDiakritiky(string.Join(" ", r.Radky));
        int skore = 0;
        foreach (var s in slova)
        {
            if (nazev.Contains(s)) skore += 5;
            if (klice.Contains(s)) skore += 3;
            if (text.Contains(s)) skore += 1;
        }
        return skore;
    }

    public static void Zobraz(Recept recept)
    {
        Konzole.Smaz();
        Konzole.Nadpis(recept.Nazev, ConsoleColor.Green);
        Console.WriteLine();
        Lekcovnik.VypisText(recept.Radky);
        Konzole.Pokracuj();
    }
}
