namespace UcimeCSharp.Reseni;

/// <summary>Cvičení 4 – Pole, List, Dictionary. (LINQ zatím nepoužívej – procvič si cykly!)</summary>
public static class Cv04
{
    /// <summary>Najdi největší číslo v poli. Prázdné pole → vyhoď InvalidOperationException.</summary>
    public static int NajdiMax(int[] cisla)
    {
        // ▼ řešení
        if (cisla.Length == 0) throw new InvalidOperationException("Pole je prázdné.");
        int max = cisla[0];
        foreach (int c in cisla)
            if (c > max) max = c;
        return max;
        // ▲
    }

    /// <summary>Vrať NOVÉ pole s prvky v obráceném pořadí ([1,2,3] → [3,2,1]). Původní pole neměň.</summary>
    public static int[] Obrat(int[] pole)
    {
        // ▼ řešení
        var vysledek = new int[pole.Length];
        for (int i = 0; i < pole.Length; i++)
            vysledek[i] = pole[pole.Length - 1 - i];
        return vysledek;
        // ▲
    }

    /// <summary>Vrať nový List jen se sudými čísly (ve stejném pořadí).</summary>
    public static List<int> JenSuda(List<int> cisla)
    {
        // ▼ řešení
        var suda = new List<int>();
        foreach (int c in cisla)
            if (c % 2 == 0) suda.Add(c);
        return suda;
        // ▲
    }

    /// <summary>
    /// Spočítej, kolikrát se v textu vyskytuje který znak (mezery ignoruj).
    /// "aha" → { 'a': 2, 'h': 1 }
    /// </summary>
    public static Dictionary<char, int> PocetZnaku(string text)
    {
        // ▼ řešení
        var pocty = new Dictionary<char, int>();
        foreach (char z in text)
        {
            if (z == ' ') continue;
            if (pocty.ContainsKey(z)) pocty[z]++;
            else pocty[z] = 1;
        }
        return pocty;
        // ▲
    }

    /// <summary>Průměr hodnot v seznamu. Prázdný seznam → 0.</summary>
    public static double Prumer(List<double> hodnoty)
    {
        // ▼ řešení
        if (hodnoty.Count == 0) return 0;
        double soucet = 0;
        foreach (double h in hodnoty) soucet += h;
        return soucet / hodnoty.Count;
        // ▲
    }

    /// <summary>
    /// Telefonní seznam: dostaneš pole řádků "Jméno:číslo" a jméno.
    /// Vrať číslo daného člověka, nebo "neznámé", když tam není.
    /// Nápověda: Split(':') a Dictionary&lt;string,string&gt; + TryGetValue.
    /// </summary>
    public static string NajdiTelefon(string[] zaznamy, string jmeno)
    {
        // ▼ řešení
        var seznam = new Dictionary<string, string>();
        foreach (var z in zaznamy)
        {
            var casti = z.Split(':');
            seznam[casti[0]] = casti[1];
        }
        return seznam.TryGetValue(jmeno, out var cislo) ? cislo : "neznámé";
        // ▲
    }

    /// <summary>Spoj dva seznamy bez duplicit (pořadí: nejdřív prvky z a, pak nové z b). Nápověda: HashSet.</summary>
    public static List<string> SpojBezDuplicit(List<string> a, List<string> b)
    {
        // ▼ řešení
        var videno = new HashSet<string>();
        var vysledek = new List<string>();
        foreach (var x in a.Concat(b))
            if (videno.Add(x)) vysledek.Add(x);
        return vysledek;
        // ▲
    }
}
