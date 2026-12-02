namespace UcimeCSharp.Engine;

/// <summary>
/// Jeden rozepsaný test (cvičný zápočet, zkouška, procvičování). Nezávisí na konzoli,
/// takže ho používá konzolová aplikace i okenní (GUI). Odpověď jde kdykoli změnit.
/// </summary>
public sealed class SkolniTest
{
    private static readonly Random Nahoda = new();

    public sealed class Polozka
    {
        public Otazka Otazka { get; }
        /// <summary>Možnosti v zamíchaném pořadí (každá otázka se zamíchá jednou, při vytvoření testu).</summary>
        public List<(string Text, bool Spravne)> Moznosti { get; }
        /// <summary>Index zvolené možnosti, null = zatím neodpovězeno.</summary>
        public int? Odpoved { get; set; }

        public Polozka(Otazka otazka)
        {
            Otazka = otazka;
            Moznosti = otazka.Moznosti.OrderBy(_ => Nahoda.Next()).ToList();
        }

        public bool Zodpovezeno => Odpoved != null;
        public bool JeSpravne => Odpoved is int o && Moznosti[o].Spravne;
        public (string Text, bool Spravne) SpravnaMoznost => Moznosti.First(m => m.Spravne);
    }

    public string Nazev { get; }
    /// <summary>true = procvičování: po odpovědi se hned ukáže vysvětlení. false = ostrý test, výsledek až na konci.</summary>
    public bool Hned { get; }
    public List<Polozka> Polozky { get; }

    public SkolniTest(string nazev, IEnumerable<Otazka> otazky, bool hned = false)
    {
        Nazev = nazev;
        Hned = hned;
        Polozky = otazky.Select(o => new Polozka(o)).ToList();
    }

    public int Pocet => Polozky.Count;
    public int Zodpovezeno => Polozky.Count(p => p.Zodpovezeno);
    public int Spravne => Polozky.Count(p => p.JeSpravne);
    public List<Polozka> Chybne => Polozky.Where(p => !p.JeSpravne).ToList();   // i nezodpovězené se počítají jako chyba
    public double Podil => Pocet == 0 ? 0 : (double)Spravne / Pocet;
    public int Znamka => Znamka_(Podil);

    public static int Znamka_(double podil) =>
        podil >= 0.9 ? 1 : podil >= 0.75 ? 2 : podil >= 0.6 ? 3 : podil >= 0.45 ? 4 : 5;

    /// <summary>Uloží odpovědi do postupu (Leitnerovy krabičky) – volá se jednou, při vyhodnocení.</summary>
    public void ZapisDoPostupu(Postup postup)
    {
        foreach (var p in Polozky.Where(p => p.Zodpovezeno))
            postup.Otazka(p.Otazka.Id).Zaznamenej(p.JeSpravne);
        postup.VysledkyTestu.Add(new TestovyRezim.Vysledek(DateTime.Now, Nazev, Spravne, Pocet));
        postup.Uloz();
    }

    /// <summary>Test jen z otázek, které se nepovedly (v tomhle testu nebo dřív).</summary>
    public SkolniTest OpakovaniChybnych() =>
        new(Nazev.Contains(" – opakování chyb") ? Nazev : $"{Nazev} – opakování chyb", Chybne.Select(p => p.Otazka).ToList(), Hned);

    /// <summary>Otázky ze školy, na které jsi dosud odpověděl(a) špatně a ještě je neumíš (krabička 0–2).</summary>
    public static List<Otazka> NepovedeneZPostupu(IEnumerable<Otazka> vsechny, Postup postup) =>
        vsechny.Where(o => postup.Otazky.TryGetValue(o.Id, out var s) && s.Spatne > 0 && s.Krabicka < 3).ToList();
}
