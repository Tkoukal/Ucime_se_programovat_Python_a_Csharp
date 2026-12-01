namespace UcimeCSharp.Cviceni;

/// <summary>
/// Cvičení 8 – DEBUGOVÁNÍ. Tady je kód už napsaný, ale KAŽDÁ metoda obsahuje chybu!
///
/// Postup (procvičíš si debugger Visual Studia):
///   1) Spusť kontrolu 8 a podívej se, které testy padají a s jakou hodnotou.
///   2) Klikni na šedý pruh vlevo od řádku (nebo F9) → červená tečka = breakpoint.
///   3) V menu kontrol zapni volbu D a spusť přes F5. Debugger se zastaví – F11 tě pošle do metody.
///   4) Krokuj F10 a sleduj okna Locals / Watch. Kde se hodnota začne lišit od tvého očekávání?
///   5) Oprav, ulož, spusť znovu.
/// Chyby NEOPRAVUJ naslepo – nejdřív je v debuggeru najdi a pochop. Tak se to naučíš.
/// </summary>
public static class Cv08
{
    /// <summary>Sečte všechna čísla v poli. [1,2,3] → 6. (Padá na výjimce – proč?)</summary>
    public static int SoucetPole(int[] pole)
    {
        int soucet = 0;
        for (int i = 1; i <= pole.Length; i++)
            soucet += pole[i];
        return soucet;
    }

    /// <summary>Průměr čísel v poli. [1,2] → 1.5 (ale vrací 1 – proč?)</summary>
    public static double Prumer(int[] pole)
    {
        int soucet = 0;
        foreach (int x in pole) soucet += x;
        return soucet / pole.Length;
    }

    /// <summary>Obrátí text: "abc" → "cba".</summary>
    public static string ObratText(string text)
    {
        var sb = new StringBuilder();
        for (int i = text.Length - 1; i > 0; i--)
            sb.Append(text[i]);
        return sb.ToString();
    }

    /// <summary>Index prvního výskytu slova v seznamu (bez ohledu na velikost písmen), nebo -1.</summary>
    public static int NajdiIndex(List<string> seznam, string hledany)
    {
        for (int i = 0; i < seznam.Count; i++)
        {
            if (seznam[i].Equals(hledany, StringComparison.OrdinalIgnoreCase))
                return i;
            else
                return -1;
        }
        return -1;
    }

    /// <summary>Kolik čísel je OSTŘE větších než hranice. ([1,5,7], 5) → 1.</summary>
    public static int PocetVetsichNez(int[] pole, int hranice)
    {
        int pocet = 0;
        foreach (int x in pole)
            if (x >= hranice) pocet++;
        return pocet;
    }

    /// <summary>Cena s DPH: (100, 21) → 121.</summary>
    public static decimal CenaSDph(decimal cenaBezDph, int sazbaProcent)
    {
        return cenaBezDph * (1 + sazbaProcent / 100);
    }

    /// <summary>Slovní hodnocení: 90+ "výborně", 50+ "dobře", jinak "nedostatečně".</summary>
    public static string Hodnoceni(int body)
    {
        string vysledek = "";
        if (body >= 90) vysledek = "výborně";
        if (body >= 50) vysledek = "dobře";
        else vysledek = "nedostatečně";
        return vysledek;
    }

    /// <summary>Délka nejdelšího slova ve větě: "kočka leze dírou" → 5.</summary>
    public static int NejdelsiSlovo(string veta)
    {
        int nejdelsi = 0;
        var slova = veta.Split(' ');
        for (int i = 0; i < slova.Length; i++)
        {
            if (slova[i].Length > nejdelsi)
                nejdelsi = i;
        }
        return nejdelsi;
    }
}
