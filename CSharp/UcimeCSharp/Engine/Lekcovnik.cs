using UcimeCSharp.Kontroly;

namespace UcimeCSharp.Engine;

/// <summary>Zobrazení jedné lekce: teorie → ukázky → kvíz → cvičení.</summary>
public static class Lekcovnik
{
    public static void Otevri(Lekce lekce, Postup postup)
    {
        postup.PosledniLekce = lekce.Cislo;
        postup.ProctenaTeorie.Add(lekce.Cislo);
        postup.Uloz();

        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis($"Lekce {lekce.Cislo}: {lekce.Nazev}");
            if (lekce.Popis.Length > 0) Konzole.FormatovanyRadek(lekce.Popis, ConsoleColor.DarkCyan, "  ");
            Console.WriteLine();

            for (int i = 0; i < lekce.Sekce.Count; i++)
            {
                var s = lekce.Sekce[i];
                var (ikona, barva, typ) = s switch
                {
                    TeorieSekce { JeTip: true } => ("💡", ConsoleColor.DarkYellow, "Tip pro Visual Studio"),
                    TeorieSekce => ("📖", ConsoleColor.Gray, "Teorie"),
                    UkazkaSekce u => ("▶ ", ConsoleColor.Green, u.Kroky.Count > 0 ? $"Ukázka ({u.Kroky.Count} kroků)" : "Ukázka"),
                    KvizSekce k => ("❓", ConsoleColor.Magenta, $"Kvíz ({k.Otazky.Count} otázek)"),
                    CviceniSekce => ("✍ ", ConsoleColor.Yellow, "Cvičení"),
                    _ => ("  ", ConsoleColor.Gray, "")
                };
                Konzole.Pis($"  {i + 1,2}) ", ConsoleColor.White);
                Konzole.Pis($"{ikona} {typ,-22}", barva);
                Konzole.Radek(s.Nadpis);
            }
            Console.WriteLine();
            Konzole.Radek("   P) Projít celou lekci postupně     K) Kontrola cvičení     H) Hotovo (označit lekci)     0) Zpět",
                ConsoleColor.DarkGray);
            Console.WriteLine();
            string volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();

            if (volba == "0" || volba == "Q" || volba == "") return;
            if (volba == "P")
            {
                for (int i = 0; i < lekce.Sekce.Count; i++)
                    if (!ZobrazSekci(lekce, lekce.Sekce[i], postup, i + 1)) break;
                continue;
            }
            if (volba == "K" && lekce.KontrolaCislo is int kc)
            {
                SpoustecKontrol.SpustJednu(kc, postup);
                continue;
            }
            if (volba == "H")
            {
                postup.DokonceneLekce.Add(lekce.Cislo);
                postup.Uloz();
                Konzole.Uspech("Lekce označena jako hotová.");
                Konzole.Pokracuj();
                return;
            }
            if (int.TryParse(volba, out int n) && n >= 1 && n <= lekce.Sekce.Count)
                ZobrazSekci(lekce, lekce.Sekce[n - 1], postup, n);
        }
    }

    /// <summary>Vrací false, pokud uživatel chce průchod lekcí ukončit.</summary>
    private static bool ZobrazSekci(Lekce lekce, Sekce sekce, Postup postup, int poradi)
    {
        switch (sekce)
        {
            case TeorieSekce t:
                Konzole.Smaz();
                Konzole.Nadpis($"{lekce.Nazev} › {(t.JeTip ? "💡 " : "")}{t.Nadpis}", t.JeTip ? ConsoleColor.DarkYellow : ConsoleColor.Cyan);
                Console.WriteLine();
                VypisText(t.Radky);
                return Dalsi();

            case UkazkaSekce u:
                Konzole.Smaz();
                Konzole.Nadpis($"{lekce.Nazev} › Ukázka: {u.Nadpis}", ConsoleColor.Green);
                Console.WriteLine();
                Zvyraznovac.VypisBlok(u.Kod);
                Console.WriteLine();
                if (u.Kroky.Count > 0)
                {
                    Konzole.Radek("  [Enter] přehrát krok za krokem   [S] přeskočit   [Esc] ukončit lekci", ConsoleColor.DarkGray);
                    var k = Konzole.Klavesa();
                    if (k.Key == ConsoleKey.Escape) return false;
                    if (k.Key != ConsoleKey.S) Prehravac.Prehraj(u, lekce.Nazev);
                    return true;
                }
                return Dalsi();

            case KvizSekce:
                Kviz.Spust(lekce, postup);
                return true;

            case CviceniSekce c:
                Konzole.Smaz();
                Konzole.Nadpis($"{lekce.Nazev} › Cvičení: {c.Nadpis}", ConsoleColor.Yellow);
                Console.WriteLine();
                VypisText(c.Radky);
                if (c.Soubor.Length > 0)
                {
                    Console.WriteLine();
                    Konzole.Pis("  📂 Soubor ve Visual Studiu: ", ConsoleColor.DarkGray);
                    Konzole.Radek(c.Soubor, ConsoleColor.White);
                    Konzole.Radek("     (Solution Explorer → projekt UcimeCSharp → " + c.Soubor.Replace('/', '\\') + ")", ConsoleColor.DarkGray);
                }
                if (c.Kontrola is int cislo)
                {
                    Console.WriteLine();
                    Konzole.Radek("  [K] zkontrolovat cvičení teď   [Enter] pokračovat   [Esc] ukončit lekci", ConsoleColor.DarkGray);
                    var k = Konzole.Klavesa();
                    if (k.Key == ConsoleKey.K) SpoustecKontrol.SpustJednu(cislo, postup);
                    return k.Key != ConsoleKey.Escape;
                }
                return Dalsi();
        }
        return true;
    }

    private static bool Dalsi()
    {
        Console.WriteLine();
        Konzole.Radek("  [Enter] pokračovat   [Esc] zpět na přehled lekce", ConsoleColor.DarkGray);
        return Konzole.Klavesa().Key != ConsoleKey.Escape;
    }

    /// <summary>Vypíše text lekce: odstavce, # podnadpisy, - odrážky, ``` bloky kódu, | tabulky.</summary>
    public static void VypisText(List<string> radky)
    {
        var kod = new List<string>();
        bool vKodu = false;
        foreach (var r in radky)
        {
            if (r == "```")
            {
                if (vKodu) { Zvyraznovac.VypisBlok(kod, -1, "  "); kod.Clear(); }
                vKodu = !vKodu;
                continue;
            }
            if (vKodu) { kod.Add(r); continue; }

            if (r.StartsWith("# "))
            {
                Console.WriteLine();
                Konzole.Radek("  " + r[2..].ToUpperInvariant(), ConsoleColor.Cyan);
            }
            else if (r.StartsWith("- "))
            {
                Konzole.Odrazka(r[2..]);
            }
            else if (r.StartsWith("! "))
                Konzole.FormatovanyRadek("⚠ " + r[2..], ConsoleColor.Red, "  ");
            else if (r.StartsWith("| "))
                Konzole.FormatovanyRadek(r, ConsoleColor.Gray, "  ");
            else
                Konzole.FormatovanyRadek(r, ConsoleColor.Gray, "  ");
        }
        if (kod.Count > 0) Zvyraznovac.VypisBlok(kod, -1, "  ");
    }
}
