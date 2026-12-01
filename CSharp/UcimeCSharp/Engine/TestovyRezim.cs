using UcimeCSharp.Kontroly;

namespace UcimeCSharp.Engine;

/// <summary>
/// Škola: tahák, cvičný zápočet, zkouška a praktická část.
/// Test se píše "natvrdo": během odpovídání nevidíš, jestli je odpověď správně.
/// Na konci dostaneš procenta, známku a rozbor chyb s vysvětlením.
/// </summary>
public static class TestovyRezim
{
    private static readonly Random Nahoda = new();

    public sealed record Vysledek(DateTime Kdy, string Test, int Spravne, int Celkem);

    public static List<Lekce> NactiSkolu() =>
        ParserLekci.NactiVse(Path.Combine(AppContext.BaseDirectory, "Skola"));

    public static void Menu(Postup postup)
    {
        var skola = NactiSkolu();
        var zapocet = skola.FirstOrDefault(l => l.Cislo == 91);
        var zkouska = skola.FirstOrDefault(l => l.Cislo == 92);
        if (zapocet == null || zkouska == null)
        {
            Konzole.Smaz();
            Konzole.Chyba("Složka Skola s otázkami nebyla nalezena.");
            Konzole.Pokracuj();
            return;
        }

        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis("Škola – zápočet a zkouška", ConsoleColor.Yellow);
            Console.WriteLine();
            Konzole.Radek($"   1) Tahák k zápočtu            teorie + ukázky + {zapocet.Otazky.Count()} otázek ke kvízu");
            Konzole.Radek($"   2) Tahák ke zkoušce           teorie navíc + {zkouska.Otazky.Count()} otázek");
            Konzole.Radek("   3) Cvičný ZÁPOČET             20 náhodných otázek, známka, rozbor chyb");
            Konzole.Radek("   4) ZKOUŠKA                    30 náhodných otázek ze zápočtu i zkoušky");
            Konzole.Radek("   5) Praktická část             programování – kontrola cvičení 14");
            Konzole.Radek("   6) Moje výsledky");
            Konzole.Radek("   0) Zpět");
            Console.WriteLine();
            string volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            switch (volba)
            {
                case "1": Lekcovnik.Otevri(zapocet, postup); break;
                case "2": Lekcovnik.Otevri(zkouska, postup); break;
                case "3": Test("Zápočet", Vyber(zapocet.Otazky.ToList(), 20), postup); break;
                case "4": Test("Zkouška", Vyber(zapocet.Otazky.Concat(zkouska.Otazky).ToList(), 30), postup); break;
                case "5": SpoustecKontrol.SpustJednu(14, postup); break;
                case "6": Vysledky(postup); break;
                case "0": case "Q": case "": return;
            }
        }
    }

    private static List<Otazka> Vyber(List<Otazka> vse, int pocet) =>
        vse.OrderBy(_ => Nahoda.Next()).Take(pocet).ToList();

    public static int Znamka(double podil) =>
        podil >= 0.9 ? 1 : podil >= 0.75 ? 2 : podil >= 0.6 ? 3 : podil >= 0.45 ? 4 : 5;

    /// <summary>Provede test. Vrací (správně, celkem) nebo null, když ho uživatel přerušil.</summary>
    public static (int Spravne, int Celkem)? Test(string nazev, List<Otazka> otazky, Postup? postup)
    {
        var chyby = new List<(Otazka Otazka, List<(string Text, bool Spravne)> Moznosti, int Volba)>();
        int spravne = 0;

        for (int i = 0; i < otazky.Count; i++)
        {
            var o = otazky[i];
            var moznosti = o.Moznosti.OrderBy(_ => Nahoda.Next()).ToList();
            Konzole.Smaz();
            Konzole.Nadpis($"{nazev}   ({i + 1}/{otazky.Count})", ConsoleColor.Magenta);
            Console.WriteLine();
            Kviz.VypisZadani(o.Zadani);
            Console.WriteLine();
            for (int m = 0; m < moznosti.Count; m++)
            {
                Konzole.Pis($"   {(char)('A' + m)}) ", ConsoleColor.White);
                Konzole.FormatovanyRadek(moznosti[m].Text);
            }
            Console.WriteLine();
            Konzole.Radek("Odpověz písmenem (Esc = ukončit test)", ConsoleColor.DarkGray);

            int volba;
            while (true)
            {
                var k = Konzole.Klavesa();
                if (k.Key == ConsoleKey.Escape) return null;
                volba = char.ToUpperInvariant(k.KeyChar) - 'A';
                if (volba >= 0 && volba < moznosti.Count) break;
            }
            if (moznosti[volba].Spravne) spravne++;
            else chyby.Add((o, moznosti, volba));
            postup?.Otazka(o.Id).Zaznamenej(moznosti[volba].Spravne);
        }

        double podil = (double)spravne / otazky.Count;
        int znamka = Znamka(podil);
        Konzole.Smaz();
        Konzole.Nadpis($"Výsledek: {nazev}", ConsoleColor.Magenta);
        Console.WriteLine();
        Konzole.Pis("  Správně: ");
        Konzole.ProgressBar(spravne, otazky.Count);
        Konzole.Radek($"  {spravne}/{otazky.Count}  ({podil:P0})");
        Konzole.Radek($"  Známka: {znamka}  ({(znamka <= 3 ? "prošel bys" : "zatím by to nestačilo")})",
            znamka <= 3 ? ConsoleColor.Green : ConsoleColor.Red);
        Konzole.Tip("Stupnice: 90 % = 1, 75 % = 2, 60 % = 3, 45 % = 4, méně = 5.");

        if (postup != null)
        {
            postup.VysledkyTestu.Add(new Vysledek(DateTime.Now, nazev, spravne, otazky.Count));
            postup.Uloz();
        }

        if (chyby.Count > 0)
        {
            Konzole.Pokracuj("Rozbor chyb: libovolná klávesa…");
            foreach (var (o, moznosti, volba) in chyby)
            {
                Konzole.Smaz();
                Konzole.Nadpis("Rozbor chyby", ConsoleColor.Red);
                Console.WriteLine();
                Kviz.VypisZadani(o.Zadani);
                Console.WriteLine();
                Konzole.Radek("  Tvoje odpověď:   " + moznosti[volba].Text, ConsoleColor.Red);
                Konzole.Radek("  Správná odpověď: " + moznosti.First(m => m.Spravne).Text, ConsoleColor.Green);
                if (!string.IsNullOrWhiteSpace(o.Vysvetleni))
                {
                    Console.WriteLine();
                    Konzole.FormatovanyRadek("📘 " + o.Vysvetleni, ConsoleColor.Gray, "   ");
                }
                Konzole.Pokracuj();
            }
        }
        else
        {
            Konzole.Uspech("Bez chyby! 🏆");
            Konzole.Pokracuj();
        }
        return (spravne, otazky.Count);
    }

    private static void Vysledky(Postup postup)
    {
        Konzole.Smaz();
        Konzole.Nadpis("Moje výsledky testů", ConsoleColor.Yellow);
        Console.WriteLine();
        if (postup.VysledkyTestu.Count == 0) Konzole.Info("Zatím žádný test.");
        foreach (var v in postup.VysledkyTestu.TakeLast(15))
            Konzole.Radek($"  {v.Kdy:d.M.yyyy HH:mm}  {v.Test,-9} {v.Spravne,2}/{v.Celkem,-2}  známka {Znamka((double)v.Spravne / v.Celkem)}");
        Konzole.Pokracuj();
    }
}
