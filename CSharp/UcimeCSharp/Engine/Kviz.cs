namespace UcimeCSharp.Engine;

/// <summary>Kvízy a opakování (Leitnerovy krabičky).</summary>
public static class Kviz
{
    private static readonly Random Nahoda = new();

    /// <summary>Položí jednu otázku. Vrací null, pokud uživatel stiskl Esc.</summary>
    public static bool? Poloz(Otazka otazka, Postup postup, string kontext, int poradi, int celkem)
    {
        Konzole.Smaz();
        Konzole.Nadpis($"Kvíz › {kontext}   ({poradi}/{celkem})", ConsoleColor.Magenta);
        Console.WriteLine();
        VypisZadani(otazka.Zadani);
        Console.WriteLine();

        // Zamícháme možnosti, ať si nepamatuješ jen "správná je B".
        var moznosti = otazka.Moznosti.OrderBy(_ => Nahoda.Next()).ToList();
        for (int i = 0; i < moznosti.Count; i++)
        {
            Konzole.Pis($"   {(char)('A' + i)}) ", ConsoleColor.White);
            Konzole.FormatovanyRadek(moznosti[i].Text);
        }
        Console.WriteLine();
        Konzole.Radek("Odpověz písmenem (Esc = konec kvízu)", ConsoleColor.DarkGray);

        int volba;
        while (true)
        {
            var k = Konzole.Klavesa();
            if (k.Key == ConsoleKey.Escape) return null;
            volba = char.ToUpperInvariant(k.KeyChar) - 'A';
            if (volba >= 0 && volba < moznosti.Count) break;
        }

        bool spravne = moznosti[volba].Spravne;
        postup.Otazka(otazka.Id).Zaznamenej(spravne);
        postup.Uloz();

        Console.WriteLine();
        if (spravne) Konzole.Uspech("Správně!");
        else
        {
            int idx = moznosti.FindIndex(m => m.Spravne);
            Konzole.Chyba($"Špatně. Správná odpověď je {(char)('A' + idx)}) {moznosti[idx].Text}");
        }
        if (!string.IsNullOrWhiteSpace(otazka.Vysvetleni))
        {
            Console.WriteLine();
            Konzole.FormatovanyRadek("📘 " + otazka.Vysvetleni, ConsoleColor.Gray, "   ");
        }
        Konzole.Pokracuj();
        return spravne;
    }

    public static void VypisZadani(List<string> zadani)
    {
        var kod = new List<string>();
        bool vKodu = false;
        foreach (var r in zadani)
        {
            if (r == "```")
            {
                if (vKodu) { Zvyraznovac.VypisBlok(kod, -1, "   "); kod.Clear(); }
                vKodu = !vKodu;
                continue;
            }
            if (vKodu) kod.Add(r);
            else Konzole.FormatovanyRadek(r, ConsoleColor.White, "  ");
        }
        if (kod.Count > 0) Zvyraznovac.VypisBlok(kod, -1, "   ");
    }

    /// <summary>Kvíz z jedné lekce.</summary>
    public static void Spust(Lekce lekce, Postup postup)
    {
        var otazky = lekce.Otazky.ToList();
        if (otazky.Count == 0) return;
        Vyhodnot(otazky.Select(o => (o, lekce.Nazev)).ToList(), postup);
    }

    /// <summary>Opakování napříč lekcemi: nejdřív otázky, které ti nejdou nebo je dlouho neviděl.</summary>
    public static void Opakovani(List<Lekce> lekce, Postup postup)
    {
        var kandidati = lekce
            .Where(l => postup.ProctenaTeorie.Contains(l.Cislo))
            .SelectMany(l => l.Otazky.Select(o => (Otazka: o, Lekce: l.Nazev)))
            .ToList();

        if (kandidati.Count == 0)
        {
            Konzole.Smaz();
            Konzole.Info("Opakovat se dá jen z lekcí, které už máš otevřené. Nejdřív si projdi aspoň jednu lekci.");
            Konzole.Pokracuj();
            return;
        }

        var vyber = kandidati
            .Where(k => postup.Otazka(k.Otazka.Id).JeKopakovani())
            .OrderBy(k => postup.Otazka(k.Otazka.Id).Krabicka)
            .ThenByDescending(k => postup.Otazka(k.Otazka.Id).Spatne)
            .ThenBy(_ => Nahoda.Next())
            .Take(10)
            .ToList();

        if (vyber.Count == 0)
        {
            Konzole.Smaz();
            Konzole.Uspech("Pro dnešek máš všechno zopakované! 🎉 Otázky se vrátí, až nastane jejich čas.");
            Konzole.Info("Chceš přesto procvičovat? Dám ti 10 náhodných otázek.");
            Konzole.Radek("[Enter] ano   [Esc] ne", ConsoleColor.DarkGray);
            if (Konzole.Klavesa().Key == ConsoleKey.Escape) return;
            vyber = kandidati.OrderBy(_ => Nahoda.Next()).Take(10).ToList();
        }
        Vyhodnot(vyber, postup);
    }

    private static void Vyhodnot(List<(Otazka Otazka, string Lekce)> otazky, Postup postup)
    {
        int spravne = 0, polozeno = 0;
        var chybne = new List<string>();
        for (int i = 0; i < otazky.Count; i++)
        {
            var vysledek = Poloz(otazky[i].Otazka, postup, otazky[i].Lekce, i + 1, otazky.Count);
            if (vysledek == null) break;
            polozeno++;
            if (vysledek.Value) spravne++;
            else chybne.Add(otazky[i].Lekce);
        }
        if (polozeno == 0) return;

        Konzole.Smaz();
        Konzole.Nadpis("Výsledek kvízu", ConsoleColor.Magenta);
        Console.WriteLine();
        Konzole.Pis("  Správně: ");
        Konzole.ProgressBar(spravne, polozeno);
        Konzole.Radek($"  ({spravne}/{polozeno})");
        Console.WriteLine();
        if (spravne == polozeno) Konzole.Uspech("Perfektní! 🏆");
        else
        {
            Konzole.Info("Na tyhle lekce se ještě podívej:");
            foreach (var l in chybne.Distinct()) Konzole.Radek("   • " + l, ConsoleColor.Yellow);
            Konzole.Tip("Chybné otázky se ti v Opakování ukážou znovu dřív než ty, které umíš.");
        }
        Konzole.Pokracuj();
    }
}
