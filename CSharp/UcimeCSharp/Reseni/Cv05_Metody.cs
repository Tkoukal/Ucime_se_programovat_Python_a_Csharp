namespace UcimeCSharp.Reseni;

/// <summary>Cvičení 5 – Metody (parametry, návratové hodnoty, out, ref, výchozí hodnoty, rekurze).</summary>
public static class Cv05
{
    /// <summary>Mocnina pomocí cyklu (bez Math.Pow): Mocnina(2, 10) → 1024. exponent ≥ 0.</summary>
    public static long Mocnina(int zaklad, int exponent)
    {
        // ▼ řešení
        long vysledek = 1;
        for (int i = 0; i < exponent; i++)
            vysledek *= zaklad;
        return vysledek;
        // ▲
    }

    /// <summary>
    /// Bezpečné dělení: když b == 0, vrať false a do vysledek dej 0.
    /// Jinak vrať true a vysledek = a / b (celočíselně).
    /// Stejný vzor používá int.TryParse(text, out int cislo).
    /// </summary>
    public static bool ZkusVydelit(int a, int b, out int vysledek)
    {
        // ▼ řešení
        if (b == 0)
        {
            vysledek = 0;
            return false;
        }
        vysledek = a / b;
        return true;
        // ▲
    }

    /// <summary>Prohoď hodnoty dvou proměnných (ref = metoda mění proměnné volajícího).</summary>
    public static void Prohod(ref int a, ref int b)
    {
        // ▼ řešení
        (a, b) = (b, a);
        // ▲
    }

    /// <summary>Fibonacciho číslo REKURZÍ: F(0)=0, F(1)=1, F(n)=F(n-1)+F(n-2).</summary>
    public static int Fibonacci(int n)
    {
        // ▼ řešení
        if (n <= 1) return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
        // ▲
    }

    /// <summary>
    /// Zopakuj text: Opakuj("ab") → "abab" (výchozí 2×), Opakuj("ab", 3, "-") → "ab-ab-ab".
    /// Výchozí hodnoty parametrů už jsou nachystané v hlavičce metody.
    /// </summary>
    public static string Opakuj(string text, int kolikrat = 2, string oddelovac = "")
    {
        // ▼ řešení
        var casti = new string[kolikrat];
        for (int i = 0; i < kolikrat; i++) casti[i] = text;
        return string.Join(oddelovac, casti);
        // ▲
    }

    /// <summary>Vrať najednou minimum i maximum pole jako n-tici (tuple): (min, max).</summary>
    public static (int Min, int Max) MinMax(int[] cisla)
    {
        // ▼ řešení
        int min = cisla[0], max = cisla[0];
        foreach (var c in cisla)
        {
            if (c < min) min = c;
            if (c > max) max = c;
        }
        return (min, max);
        // ▲
    }

    /// <summary>Přetížení metody: Obsah kruhu (jeden parametr = poloměr) → Math.PI * r * r.</summary>
    public static double Obsah(double polomer)
    {
        // ▼ řešení
        return Math.PI * polomer * polomer;
        // ▲
    }

    /// <summary>Přetížení metody: Obsah obdélníku (dva parametry) → a * b.</summary>
    public static double Obsah(double a, double b)
    {
        // ▼ řešení
        return a * b;
        // ▲
    }
}
