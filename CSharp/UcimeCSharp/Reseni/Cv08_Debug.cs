namespace UcimeCSharp.Reseni;

/// <summary>Cvičení 8 – OPRAVENÉ verze metod (porovnej se svými opravami).</summary>
public static class Cv08
{
    public static int SoucetPole(int[] pole)
    {
        int soucet = 0;
        for (int i = 0; i < pole.Length; i++)       // OPRAVA: začít od 0 a skončit < Length
            soucet += pole[i];
        return soucet;
    }

    public static double Prumer(int[] pole)
    {
        int soucet = 0;
        foreach (int x in pole) soucet += x;
        return (double)soucet / pole.Length;        // OPRAVA: přetypovat na double před dělením
    }

    public static string ObratText(string text)
    {
        var sb = new StringBuilder();
        for (int i = text.Length - 1; i >= 0; i--)  // OPRAVA: i >= 0 (jinak chybí první znak)
            sb.Append(text[i]);
        return sb.ToString();
    }

    public static int NajdiIndex(List<string> seznam, string hledany)
    {
        for (int i = 0; i < seznam.Count; i++)
        {
            if (seznam[i].Equals(hledany, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;                                  // OPRAVA: "return -1" až za cyklem, ne v else
    }

    public static int PocetVetsichNez(int[] pole, int hranice)
    {
        int pocet = 0;
        foreach (int x in pole)
            if (x > hranice) pocet++;               // OPRAVA: > místo >=
        return pocet;
    }

    public static decimal CenaSDph(decimal cenaBezDph, int sazbaProcent)
    {
        return cenaBezDph * (1 + sazbaProcent / 100m);   // OPRAVA: 100m = decimal, jinak 21/100 = 0
    }

    public static string Hodnoceni(int body)
    {
        string vysledek = "";
        if (body >= 90) vysledek = "výborně";
        else if (body >= 50) vysledek = "dobře";    // OPRAVA: else if (jinak se "výborně" přepsalo)
        else vysledek = "nedostatečně";
        return vysledek;
    }

    public static int NejdelsiSlovo(string veta)
    {
        int nejdelsi = 0;
        foreach (var slovo in veta.Split(' '))
        {
            if (slovo.Length > nejdelsi)
                nejdelsi = slovo.Length;            // OPRAVA: ukládat délku, ne pozici
        }
        return nejdelsi;
    }
}
