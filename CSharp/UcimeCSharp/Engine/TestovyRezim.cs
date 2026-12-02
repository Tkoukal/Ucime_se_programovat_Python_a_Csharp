using UcimeCSharp.Kontroly;

namespace UcimeCSharp.Engine;

/// <summary>
/// Škola (konzole): tahák, cvičný zápočet, zkouška, procvičování, opakování chyb a praktická část.
/// V testu se dá vracet k předchozím otázkám a odpověď změnit. Na konci se test vyhodnotí
/// a chybné otázky se dají opakovat dokola, dokud nejsou všechny správně.
/// </summary>
public static class TestovyRezim
{
    private static readonly Random Nahoda = new();

    public sealed record Vysledek(DateTime Kdy, string Test, int Spravne, int Celkem);

    public static List<Lekce> NactiSkolu() =>
        ParserLekci.NactiVse(Path.Combine(AppContext.BaseDirectory, "Skola"));

    public static List<Otazka> Vyber(IEnumerable<Otazka> vse, int pocet) =>
        vse.OrderBy(_ => Nahoda.Next()).Take(pocet).ToList();

    public static int Znamka(double podil) => SkolniTest.Znamka_(podil);

    // ───────────────────────────── menu ─────────────────────────────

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
        var vsechny = zapocet.Otazky.Concat(zkouska.Otazky).ToList();

        while (true)
        {
            int nepovedene = SkolniTest.NepovedeneZPostupu(vsechny, postup).Count;
            Konzole.Smaz();
            Konzole.Nadpis("Škola – zápočet a zkouška", ConsoleColor.Yellow);
            Console.WriteLine();
            Konzole.Radek($"   1) Tahák k zápočtu            teorie + ukázky + {zapocet.Otazky.Count()} otázek");
            Konzole.Radek($"   2) Tahák ke zkoušce           teorie navíc + {zkouska.Otazky.Count()} otázek");
            Konzole.Radek("   3) Cvičný ZÁPOČET             20 otázek, vyhodnocení na konci, známka");
            Konzole.Radek("   4) ZKOUŠKA                    30 otázek ze zápočtu i zkoušky");
            Konzole.Radek("   5) Procvičování               10 otázek, po každé hned vysvětlení");
            Konzole.Radek($"   6) Jen to, co se nepovedlo    {(nepovedene > 0 ? $"čeká {nepovedene} otázek" : "zatím nic – super")}");
            Konzole.Radek("   7) Praktická část             programování, kontrola po skupinách, vzorové řešení");
            Konzole.Radek("   8) Moje výsledky");
            Konzole.Radek("   0) Zpět");
            Console.WriteLine();
            Konzole.Tip("V testu se dá vrátit zpět (šipka vlevo / Backspace) a odpověď změnit. Chybné otázky pak můžeš opakovat dokola.");
            Console.WriteLine();
            string volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            switch (volba)
            {
                case "1": Lekcovnik.Otevri(zapocet, postup); break;
                case "2": Lekcovnik.Otevri(zkouska, postup); break;
                case "3": Spust(new SkolniTest("Zápočet", Vyber(zapocet.Otazky, 20)), postup); break;
                case "4": Spust(new SkolniTest("Zkouška", Vyber(vsechny, 30)), postup); break;
                case "5": Spust(new SkolniTest("Procvičování", Vyber(vsechny, 10), hned: true), postup); break;
                case "6":
                    if (nepovedene == 0) { Konzole.Info("Žádné nepovedené otázky nemáš. Zkus nejdřív nějaký test."); Konzole.Pokracuj(); }
                    else Spust(new SkolniTest("Nepovedené otázky", SkolniTest.NepovedeneZPostupu(vsechny, postup).OrderBy(_ => Nahoda.Next()).ToList(), hned: true), postup);
                    break;
                case "7": Prakticka(postup); break;
                case "8": Vysledky(postup); break;
                case "0": case "Q": case "": return;
            }
        }
    }

    // ───────────────────────────── test ─────────────────────────────

    /// <summary>Provede test včetně vyhodnocení a opakování chyb.</summary>
    public static void Spust(SkolniTest test, Postup? postup)
    {
        while (test.Pocet > 0)
        {
            if (!Odpovidani(test)) return;          // test přerušen, nic se neukládá

            if (postup != null) test.ZapisDoPostupu(postup);

            Konzole.Smaz();
            Konzole.Nadpis($"Výsledek: {test.Nazev}", ConsoleColor.Magenta);
            Console.WriteLine();
            Konzole.Pis("  Správně: ");
            Konzole.ProgressBar(test.Spravne, test.Pocet);
            Konzole.Radek($"  {test.Spravne}/{test.Pocet}  ({test.Podil:P0})");
            Konzole.Radek($"  Známka: {test.Znamka}  ({(test.Znamka <= 3 ? "prošel bys" : "zatím by to nestačilo")})",
                test.Znamka <= 3 ? ConsoleColor.Green : ConsoleColor.Red);
            Konzole.Tip("Stupnice: 90 % = 1, 75 % = 2, 60 % = 3, 45 % = 4, méně = 5.");
            Console.WriteLine();

            var chybne = test.Chybne;
            if (chybne.Count == 0)
            {
                Konzole.Uspech("Bez chyby! 🏆");
                Konzole.Pokracuj();
                return;
            }

            Konzole.Radek($"   B) Rozbor chyb: co jsi odpověděl(a), správná odpověď a proč ({chybne.Count})");
            Konzole.Radek($"   R) Zopakovat jen chybné otázky ({chybne.Count}) – hned s vysvětlením, dokud to nebude správně");
            Konzole.Radek("   Enter) Zpět do menu");
            Console.WriteLine();
            string volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            if (volba == "B")
            {
                Rozbor(chybne);
                Konzole.Radek("   R) Zopakovat jen chybné   Enter) Zpět", ConsoleColor.Gray);
                volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            }
            if (volba != "R") return;
            test = test.OpakovaniChybnych();
        }
    }

    /// <summary>Interaktivní odpovídání. Vrací false, když uživatel test zrušil.</summary>
    private static bool Odpovidani(SkolniTest test)
    {
        int i = 0;
        while (true)
        {
            if (i >= test.Pocet)
            {
                int dalsi = Souhrn(test);
                if (dalsi == -1) return true;
                if (dalsi == -2) return false;
                i = dalsi;
                continue;
            }

            var p = test.Polozky[i];
            Konzole.Smaz();
            Konzole.Nadpis($"{test.Nazev}   ({i + 1}/{test.Pocet})", ConsoleColor.Magenta);
            Console.WriteLine();
            Kviz.VypisZadani(p.Otazka.Zadani);
            Console.WriteLine();
            for (int m = 0; m < p.Moznosti.Count; m++)
            {
                bool vybrana = p.Odpoved == m;
                Konzole.Pis($"   {(char)('A' + m)}) ", ConsoleColor.White);
                Konzole.FormatovanyRadek(p.Moznosti[m].Text + (vybrana ? "   ◄ tvoje odpověď" : ""));
            }
            Console.WriteLine();
            if (test.Hned && p.Zodpovezeno) ZobrazVysledekOtazky(p);
            Konzole.Radek(p.Zodpovezeno
                ? "Písmeno = změnit odpověď   ← / Backspace = zpět   → / Enter = další   Esc = konec"
                : "Odpověz písmenem   ← / Backspace = zpět   → / Enter = přeskočit   Esc = konec", ConsoleColor.DarkGray);

            var k = Konzole.Klavesa();
            if (k.Key == ConsoleKey.Escape)
            {
                Konzole.Radek("Opravdu test ukončit bez vyhodnocení? (A = ano, Esc = ano, jiná klávesa = pokračovat)", ConsoleColor.Yellow);
                var potvrzeni = Konzole.Klavesa();
                if (potvrzeni.Key == ConsoleKey.Escape || char.ToUpperInvariant(potvrzeni.KeyChar) == 'A') return false;
                continue;
            }
            if (k.Key is ConsoleKey.LeftArrow or ConsoleKey.Backspace || k.KeyChar is '<' or ',')
            {
                i = Math.Max(0, i - 1);
                continue;
            }
            if (k.Key is ConsoleKey.RightArrow or ConsoleKey.Enter || k.KeyChar is '>' or '.')
            {
                i++;
                continue;
            }
            int volba = char.ToUpperInvariant(k.KeyChar) - 'A';
            if (volba < 0 || volba >= p.Moznosti.Count) continue;
            p.Odpoved = volba;
            if (test.Hned)
            {
                // zobrazí se vysvětlení; uživatel může odpověď ještě změnit, nebo jít dál
                Konzole.Smaz();
                Konzole.Nadpis($"{test.Nazev}   ({i + 1}/{test.Pocet})", ConsoleColor.Magenta);
                Console.WriteLine();
                Kviz.VypisZadani(p.Otazka.Zadani);
                Console.WriteLine();
                for (int m = 0; m < p.Moznosti.Count; m++)
                {
                    Konzole.Pis($"   {(char)('A' + m)}) ", ConsoleColor.White);
                    Konzole.FormatovanyRadek(p.Moznosti[m].Text + (p.Odpoved == m ? "   ◄ tvoje odpověď" : ""));
                }
                Console.WriteLine();
                ZobrazVysledekOtazky(p);
                Konzole.Radek("Písmeno = změnit odpověď   ← = zpět   libovolná jiná klávesa = další", ConsoleColor.DarkGray);
                var dal = Konzole.Klavesa();
                if (dal.Key is ConsoleKey.LeftArrow or ConsoleKey.Backspace) { i = Math.Max(0, i - 1); continue; }
                int zmena = char.ToUpperInvariant(dal.KeyChar) - 'A';
                if (zmena >= 0 && zmena < p.Moznosti.Count && dal.Key != ConsoleKey.Enter) { p.Odpoved = zmena; continue; }
            }
            i++;
        }
    }

    private static void ZobrazVysledekOtazky(SkolniTest.Polozka p)
    {
        if (p.JeSpravne) Konzole.Uspech("Správně!");
        else
        {
            int idx = p.Moznosti.FindIndex(m => m.Spravne);
            Konzole.Chyba($"Špatně. Správná odpověď je {(char)('A' + idx)}) {p.Moznosti[idx].Text}");
        }
        if (!string.IsNullOrWhiteSpace(p.Otazka.Vysvetleni))
        {
            Console.WriteLine();
            Konzole.FormatovanyRadek("📘 " + p.Otazka.Vysvetleni, ConsoleColor.Gray, "   ");
        }
        Console.WriteLine();
    }

    /// <summary>Souhrn před vyhodnocením: vrací -1 = vyhodnotit, -2 = zrušit, jinak index otázky, kam skočit.</summary>
    private static int Souhrn(SkolniTest test)
    {
        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis($"{test.Nazev}: kontrola před odevzdáním", ConsoleColor.Magenta);
            Console.WriteLine();
            for (int i = 0; i < test.Pocet; i++)
            {
                var p = test.Polozky[i];
                string kratce = p.Otazka.Zadani[0];
                if (kratce.Length > 60) kratce = kratce[..57] + "…";
                Konzole.Pis($"   {i + 1,2}) ", ConsoleColor.White);
                if (p.Zodpovezeno) Konzole.Pis($"{(char)('A' + p.Odpoved!.Value)}  ", ConsoleColor.Green);
                else Konzole.Pis("–  ", ConsoleColor.Red);
                Konzole.Radek(kratce, ConsoleColor.Gray);
            }
            Console.WriteLine();
            int bez = test.Pocet - test.Zodpovezeno;
            if (bez > 0) Konzole.Radek($"  Bez odpovědi: {bez} (počítají se jako chyba)", ConsoleColor.Yellow);
            Konzole.Radek("  Číslo otázky = vrátit se k ní a změnit odpověď   Enter = vyhodnotit   Q = zrušit test", ConsoleColor.DarkGray);
            string v = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            if (v == "") return -1;
            if (v == "Q") return -2;
            if (int.TryParse(v, out int n) && n >= 1 && n <= test.Pocet) return n - 1;
        }
    }

    private static void Rozbor(List<SkolniTest.Polozka> chybne)
    {
        for (int i = 0; i < chybne.Count; i++)
        {
            var p = chybne[i];
            Konzole.Smaz();
            Konzole.Nadpis($"Rozbor chyby {i + 1}/{chybne.Count}", ConsoleColor.Red);
            Console.WriteLine();
            Kviz.VypisZadani(p.Otazka.Zadani);
            Console.WriteLine();
            Konzole.Radek("  Tvoje odpověď:   " + (p.Zodpovezeno ? p.Moznosti[p.Odpoved!.Value].Text : "(bez odpovědi)"), ConsoleColor.Red);
            Konzole.Radek("  Správná odpověď: " + p.SpravnaMoznost.Text, ConsoleColor.Green);
            if (!string.IsNullOrWhiteSpace(p.Otazka.Vysvetleni))
            {
                Console.WriteLine();
                Konzole.FormatovanyRadek("📘 " + p.Otazka.Vysvetleni, ConsoleColor.Gray, "   ");
            }
            Konzole.Pokracuj();
        }
    }

    private static void Vysledky(Postup postup)
    {
        Konzole.Smaz();
        Konzole.Nadpis("Moje výsledky testů", ConsoleColor.Yellow);
        Console.WriteLine();
        if (postup.VysledkyTestu.Count == 0) Konzole.Info("Zatím žádný test.");
        foreach (var v in postup.VysledkyTestu.TakeLast(15))
            Konzole.Radek($"  {v.Kdy:d.M.yyyy HH:mm}  {v.Test,-22} {v.Spravne,2}/{v.Celkem,-2}  známka {Znamka((double)v.Spravne / v.Celkem)}");
        Konzole.Pokracuj();
    }

    // ───────────────────────── praktická část ─────────────────────────

    /// <summary>Spustí kontroly jedné skupiny úloh (null = všechny) a zapíše stav do postupu.</summary>
    public static Tester SpustSkupinu(int? skupina, Postup? postup, bool bezKonzole)
    {
        var tester = new Tester { BezKonzole = bezKonzole };
        Kontrola14.Skupina = skupina;
        try { Kontrola14.Spust(tester); }
        finally { Kontrola14.Skupina = null; }
        if (postup != null && skupina != null)
        {
            if (tester.Celkem > 0 && tester.Uspesne == tester.Celkem) postup.SkolaHotoveSkupiny.Add(skupina.Value);
            else postup.SkolaHotoveSkupiny.Remove(skupina.Value);
            postup.Uloz();
        }
        return tester;
    }

    private static void Prakticka(Postup postup)
    {
        while (true)
        {
            Konzole.Smaz();
            Konzole.Nadpis("Praktická část – programování", ConsoleColor.Yellow);
            Console.WriteLine();
            Konzole.Radek("  Soubor k vyplnění: Cviceni/Cv14_Skola.cs (smaž řádek TODO a napiš kód).", ConsoleColor.Gray);
            Konzole.Radek("  Kontrola testuje přeložený kód – po úpravě soubor ulož a aplikaci spusť znovu (F5).", ConsoleColor.DarkGray);
            Console.WriteLine();
            foreach (var (cislo, nazev, _) in Kontrola14.Skupiny)
            {
                bool hotovo = postup.SkolaHotoveSkupiny.Contains(cislo);
                Konzole.Pis($"   {(hotovo ? "✔" : "○")} {cislo,2}) ", hotovo ? ConsoleColor.Green : ConsoleColor.White);
                Konzole.Radek(nazev, hotovo ? ConsoleColor.Green : ConsoleColor.Gray);
            }
            Console.WriteLine();
            Konzole.Radek("  číslo     zkontrolovat jednu skupinu (kolikrát chceš)");
            Konzole.Radek("  N         zkontrolovat jen ty, které ještě nejsou hotové");
            Konzole.Radek("  V         zkontrolovat všechno");
            Konzole.Radek("  R číslo   vzorové řešení a vysvětlení (např. R 4)");
            Konzole.Radek("  0         zpět");
            Console.WriteLine();
            string volba = Konzole.Vstup("  Volba: ").ToUpperInvariant();
            if (volba is "0" or "" or "Q") return;

            if (volba == "V" || volba == "N")
            {
                Konzole.Smaz();
                foreach (var (cislo, nazev, vysvetleni) in Kontrola14.Skupiny)
                {
                    if (volba == "N" && postup.SkolaHotoveSkupiny.Contains(cislo)) continue;
                    Konzole.Nadpis($"{cislo}) {nazev}", ConsoleColor.Yellow);
                    var t = SpustSkupinu(cislo, postup, false);
                    if (t.Neuspesne + t.Nevyreseno > 0) Konzole.Tip(vysvetleni);
                    Console.WriteLine();
                }
                Konzole.Pokracuj();
            }
            else if (volba.StartsWith('R') && int.TryParse(volba[1..].Trim(), out int r))
                UkazReseni(r);
            else if (int.TryParse(volba, out int n) && Kontrola14.Skupiny.Any(s => s.Cislo == n))
            {
                var (_, nazev, vysvetleni) = Kontrola14.Skupiny.First(s => s.Cislo == n);
                Konzole.Smaz();
                Konzole.Nadpis($"{n}) {nazev}", ConsoleColor.Yellow);
                var t = SpustSkupinu(n, postup, false);
                Console.WriteLine();
                Konzole.Pis("  Splněno: ");
                Konzole.ProgressBar(t.Uspesne, t.Celkem, 20);
                Konzole.Radek($"  ({t.Uspesne}/{t.Celkem})");
                if (t.Uspesne == t.Celkem) Konzole.Uspech("Skupina je hotová! 🎉");
                else
                {
                    Console.WriteLine();
                    Konzole.Tip(vysvetleni);
                    Konzole.Radek("  Vzorové řešení si můžeš ukázat volbou  R " + n, ConsoleColor.DarkGray);
                }
                Konzole.Pokracuj();
            }
        }
    }

    private static void UkazReseni(int n)
    {
        var reseni = SkolniReseni.Nacti();
        var skupina = Kontrola14.Skupiny.FirstOrDefault(s => s.Cislo == n);
        Konzole.Smaz();
        if (skupina.Cislo == 0 || !reseni.TryGetValue(n, out var kod))
        {
            Konzole.Chyba("Takovou skupinu nemám.");
            Konzole.Pokracuj();
            return;
        }
        Konzole.Nadpis($"Vzorové řešení: {skupina.Nazev}", ConsoleColor.Green);
        Console.WriteLine();
        Konzole.FormatovanyRadek("📘 " + skupina.Vysvetleni, ConsoleColor.Gray, "   ");
        Console.WriteLine();
        Zvyraznovac.VypisBlok(kod, -1, "   ");
        Konzole.Pokracuj();
    }
}
