namespace UcimeCSharp.Cviceni;

/// <summary>Cvičení 4 – Pole, List, Dictionary. (LINQ zatím nepoužívej – procvič si cykly!)</summary>
public static class Cv04
{
    /// <summary>Najdi největší číslo v poli. Prázdné pole → vyhoď InvalidOperationException.</summary>
    public static int NajdiMax(int[] cisla)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Vrať NOVÉ pole s prvky v obráceném pořadí ([1,2,3] → [3,2,1]). Původní pole neměň.</summary>
    public static int[] Obrat(int[] pole)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Vrať nový List jen se sudými čísly (ve stejném pořadí).</summary>
    public static List<int> JenSuda(List<int> cisla)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Spočítej, kolikrát se v textu vyskytuje který znak (mezery ignoruj).
    /// "aha" → { 'a': 2, 'h': 1 }
    /// </summary>
    public static Dictionary<char, int> PocetZnaku(string text)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Průměr hodnot v seznamu. Prázdný seznam → 0.</summary>
    public static double Prumer(List<double> hodnoty)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Telefonní seznam: dostaneš pole řádků "Jméno:číslo" a jméno.
    /// Vrať číslo daného člověka, nebo "neznámé", když tam není.
    /// Nápověda: Split(':') a Dictionary&lt;string,string&gt; + TryGetValue.
    /// </summary>
    public static string NajdiTelefon(string[] zaznamy, string jmeno)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Spoj dva seznamy bez duplicit (pořadí: nejdřív prvky z a, pak nové z b). Nápověda: HashSet.</summary>
    public static List<string> SpojBezDuplicit(List<string> a, List<string> b)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }
}
