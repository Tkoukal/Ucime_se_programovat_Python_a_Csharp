using UcimeCSharp.Engine;
using UcimeCSharp.Kontroly;

namespace UcimeCSharp;

/// <summary>
/// Vstupní bod aplikace. Ve Visual Studiu: F5 = spustit s debuggerem, Ctrl+F5 = bez debuggeru.
///
/// Parametry příkazové řádky (Project → Properties → Debug → Command line arguments):
///   kontrola        ... zkontroluje všechna cvičení a skončí
///   kontrola 3      ... zkontroluje jen cvičení 3
///   overit-lekce    ... načte všechny lekce a ohlásí chyby ve formátu
/// </summary>
public static class Program
{
    private static string Zaklad => AppContext.BaseDirectory;

    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;   // aby šla vidět čeština a rámečky
        Console.InputEncoding = Encoding.UTF8;
        try { Console.Title = "Učíme se C#"; } catch { /* Title nejde nastavit všude */ }

        if (args.Length > 0) return Prikaz(args);

        var lekce = ParserLekci.NactiVse(Path.Combine(Zaklad, "Lekce"));
        var postup = Postup.Nacti();
        postup.Uloz();

        while (true)
        {
            HlavniMenu(lekce, postup);
            string volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            switch (volba)
            {
                case "1": VyberLekce(lekce, postup); break;
                case "2":
                    var dalsi = lekce.FirstOrDefault(l => l.Cislo == postup.PosledniLekce) ?? lekce.FirstOrDefault();
                    if (dalsi != null) Lekcovnik.Otevri(dalsi, postup);
                    break;
                case "3": Kviz.Opakovani(lekce, postup); break;
                case "4": SpoustecKontrol.Menu(postup); break;
                case "5": Kucharka.Spust(Path.Combine(Zaklad, "Kucharka.txt")); break;
                case "6": Projekty.Katalog.Menu(); break;
                case "7": Statistiky(lekce, postup); break;
                case "8": TestovyRezim.Menu(postup); break;
                case "0":
                case "Q":
                    Konzole.Radek("  Měj se a programuj! 👋", ConsoleColor.Cyan);
                    return 0;
            }
        }
    }

    private static void HlavniMenu(List<Lekce> lekce, Postup postup)
    {
        Konzole.Smaz();
        Konzole.Radek(@"   _   _      _                                 ____  _  _   ", ConsoleColor.Cyan);
        Konzole.Radek(@"  | | | | ___(_)_ __ ___   ___   ___  ___     / ___|| || |_ ", ConsoleColor.Cyan);
        Konzole.Radek(@"  | | | |/ __| | '_ ` _ \ / _ \ / __|/ _ \   | |  |_  ..  _|", ConsoleColor.Cyan);
        Konzole.Radek(@"  | |_| | (__| | | | | | |  __/ \__ \  __/   | |__|_      _|", ConsoleColor.Cyan);
        Konzole.Radek(@"   \___/ \___|_|_| |_| |_|\___| |___/\___|    \____||_||_|  ", ConsoleColor.Cyan);
        Console.WriteLine();

        int hotovo = postup.DokonceneLekce.Count(c => lekce.Any(l => l.Cislo == c));
        Konzole.Pis("  Postup kurzem: ");
        Konzole.ProgressBar(hotovo, lekce.Count);
        Konzole.Pis($"   ({hotovo}/{lekce.Count} lekcí)", ConsoleColor.DarkGray);
        int serie = postup.SerieDni();
        if (serie > 1) Konzole.Pis($"   🔥 {serie} dní v řadě", ConsoleColor.Yellow);
        Console.WriteLine();

        int kOpakovani = lekce.Where(l => postup.ProctenaTeorie.Contains(l.Cislo))
            .SelectMany(l => l.Otazky).Count(o => postup.Otazka(o.Id).JeKopakovani());
        Console.WriteLine();

        var posledni = lekce.FirstOrDefault(l => l.Cislo == postup.PosledniLekce);
        Polozka("1", "Lekce", "osnova kurzu");
        Polozka("2", "Pokračovat", posledni != null ? $"lekce {posledni.Cislo}: {posledni.Nazev}" : "");
        Polozka("3", "Opakování", kOpakovani > 0 ? $"k zopakování čeká: {kOpakovani}" : "vše zopakováno ✔");
        Polozka("4", "Kontrola cvičení", "zkontroluje kód, který napíšeš ve složce Cviceni");
        Polozka("5", "Kuchařka", "\"co potřebuji?\" – CSV, XML, soubory, Windows, GUI…");
        Polozka("6", "Projekty", "hotové ukázkové programy na vyzkoušení");
        Polozka("7", "Statistiky", "");
        Polozka("8", "Škola", "tahák, cvičný zápočet, zkouška, praktická část");
        Polozka("0", "Konec", "");
        Console.WriteLine();
    }

    private static void Polozka(string klavesa, string nazev, string popis)
    {
        Konzole.Pis($"   {klavesa}) ", ConsoleColor.White);
        Konzole.Pis($"{nazev,-18}", ConsoleColor.Yellow);
        Konzole.Radek(popis, ConsoleColor.DarkGray);
    }

    private static void VyberLekce(List<Lekce> lekce, Postup postup)
    {
        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis("Osnova kurzu");
            string? uroven = null;
            foreach (var l in lekce)
            {
                if (l.Uroven != uroven)
                {
                    uroven = l.Uroven;
                    Console.WriteLine();
                    Konzole.Radek("  " + uroven.ToUpperInvariant(), ConsoleColor.DarkCyan);
                }
                bool hotova = postup.DokonceneLekce.Contains(l.Cislo);
                bool otevrena = postup.ProctenaTeorie.Contains(l.Cislo);
                Konzole.Pis(hotova ? "  ✔ " : otevrena ? "  ◐ " : "  ○ ", hotova ? ConsoleColor.Green : otevrena ? ConsoleColor.Yellow : ConsoleColor.DarkGray);
                Konzole.Pis($"{l.Cislo,2}) ", ConsoleColor.White);
                Konzole.Pis($"{l.Nazev,-40}", hotova ? ConsoleColor.Gray : ConsoleColor.White);
                if (l.KontrolaCislo is int kc && postup.Cviceni.TryGetValue(kc, out var st))
                    Konzole.Pis($" cvičení {st.Splneno}/{st.Celkem}", st.Hotovo ? ConsoleColor.Green : ConsoleColor.Yellow);
                Console.WriteLine();
            }
            Console.WriteLine();
            string volba = Konzole.Vstup("  Číslo lekce (Enter = zpět): ");
            if (!int.TryParse(volba, out int n)) return;
            var vybrana = lekce.FirstOrDefault(l => l.Cislo == n);
            if (vybrana != null) Lekcovnik.Otevri(vybrana, postup);
        }
    }

    private static void Statistiky(List<Lekce> lekce, Postup postup)
    {
        Konzole.Smaz();
        Konzole.Nadpis("Statistiky");
        Console.WriteLine();
        int vsechOtazek = lekce.Sum(l => l.Otazky.Count());
        int zodpovezeno = postup.Otazky.Count(o => o.Value.Spravne + o.Value.Spatne > 0);
        int spravne = postup.Otazky.Sum(o => o.Value.Spravne);
        int spatne = postup.Otazky.Sum(o => o.Value.Spatne);
        Konzole.Radek($"  Lekce dokončené:        {postup.DokonceneLekce.Count}/{lekce.Count}");
        Konzole.Radek($"  Otázky vyzkoušené:      {zodpovezeno}/{vsechOtazek}");
        Konzole.Radek($"  Odpovědi správně/špatně: {spravne}/{spatne}" + (spravne + spatne > 0 ? $"  ({(double)spravne / (spravne + spatne):P0})" : ""));
        Konzole.Radek($"  Cvičení hotová:         {postup.Cviceni.Count(c => c.Value.Hotovo)}/{SpoustecKontrol.Vsechny.Count}");
        Konzole.Radek($"  Dní učení celkem:       {postup.DnyUceni.Count}   (série {postup.SerieDni()})");
        Console.WriteLine();
        Konzole.Radek("  Krabičky opakování (0 = ještě nejde, 5 = umíš):", ConsoleColor.Cyan);
        for (int b = 0; b <= 5; b++)
        {
            int pocet = postup.Otazky.Count(o => o.Value.Krabicka == b && o.Value.Spravne + o.Value.Spatne > 0);
            Konzole.Pis($"   {b}: ");
            Konzole.Radek(new string('■', pocet) + $" {pocet}", b == 0 ? ConsoleColor.Red : b < 3 ? ConsoleColor.Yellow : ConsoleColor.Green);
        }
        Console.WriteLine();
        var nejhorsi = postup.Otazky.Where(o => o.Value.Spatne > 0).OrderByDescending(o => o.Value.Spatne).Take(5).ToList();
        if (nejhorsi.Count > 0)
        {
            Konzole.Radek("  Nejčastěji chybované otázky:", ConsoleColor.Cyan);
            foreach (var (id, stav) in nejhorsi)
            {
                var otazka = lekce.SelectMany(l => l.Otazky).FirstOrDefault(o => o.Id == id);
                if (otazka != null) Konzole.Radek($"   ✘ {stav.Spatne}× {otazka.Zadani[0]}", ConsoleColor.Yellow);
            }
        }
        Console.WriteLine();
        Konzole.Radek($"  Postup je uložen v: {Postup.Cesta}", ConsoleColor.DarkGray);
        Konzole.Radek("  (Smazáním souboru začneš od nuly.)", ConsoleColor.DarkGray);
        Konzole.Pokracuj();
    }

    /// <summary>Neinteraktivní režim pro příkazovou řádku.</summary>
    private static int Prikaz(string[] args)
    {
        switch (args[0].ToLowerInvariant())
        {
            case "kontrola":
                int chyb = 0;
                var vyber = args.Length > 1 && int.TryParse(args[1], out int c)
                    ? SpoustecKontrol.Vsechny.Where(k => k.Cislo == c)
                    : SpoustecKontrol.Vsechny;
                foreach (var k in vyber)
                {
                    var t = SpoustecKontrol.Spust(k, null, pauza: false);
                    chyb += t.Celkem - t.Uspesne;
                }
                return chyb;

            case "overit-lekce":
                var lekce = ParserLekci.NactiVse(Path.Combine(Zaklad, "Lekce"))
                    .Concat(ParserLekci.NactiVse(Path.Combine(Zaklad, "Skola"))).ToList();
                foreach (var l in lekce)
                {
                    var ukazky = l.Sekce.OfType<UkazkaSekce>().ToList();
                    foreach (var u in ukazky)
                        foreach (var k in u.Kroky)
                            if (k.Radek < 1 || k.Radek > u.Kod.Count)
                                Konzole.Chyba($"Lekce {l.Cislo}, ukázka '{u.Nadpis}': krok odkazuje na řádek {k.Radek} (kód má {u.Kod.Count})");
                    foreach (var o in l.Otazky)
                        if (o.Moznosti.Count(m => m.Spravne) != 1)
                            Konzole.Chyba($"Lekce {l.Cislo}, otázka {o.Id}: musí mít přesně jednu správnou odpověď");
                    Konzole.Radek($"{l.Cislo,2} {l.Nazev,-40} sekcí {l.Sekce.Count,2}, ukázek {ukazky.Count}, " +
                                  $"kroků {ukazky.Sum(u => u.Kroky.Count),3}, otázek {l.Otazky.Count(),2}");
                }
                Konzole.Radek($"Receptů v kuchařce: {Kucharka.Nacti(Path.Combine(Zaklad, "Kucharka.txt")).Count}");
                return 0;

            default:
                Console.WriteLine("Neznámý příkaz. Použij: kontrola [číslo] | overit-lekce");
                return 1;
        }
    }
}
