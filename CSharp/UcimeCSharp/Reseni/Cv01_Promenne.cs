namespace UcimeCSharp.Reseni;

/// <summary>
/// Cvičení 1 – Proměnné, typy, výpis do konzole.
/// Každá metoda má popis, co má dělat. Smaž řádek "throw new NotImplementedException();"
/// a napiš místo něj svůj kód. Pak spusť aplikaci (F5) → 4) Kontrola cvičení → 1.
/// </summary>
public static class Cv01
{
    /// <summary>Vrať součet čísel a a b.</summary>
    public static int Soucet(int a, int b)
    {
        // ▼ řešení
        return a + b;
        // ▲
    }

    /// <summary>Vrať průměr tří čísel (pozor, výsledek je double).</summary>
    public static double PrumerTri(double a, double b, double c)
    {
        // ▼ řešení
        return (a + b + c) / 3;
        // ▲
    }

    /// <summary>Vrať pozdrav ve tvaru "Ahoj, Petře!" → pro jmeno = "Petře". Použij interpolaci $"...".</summary>
    public static string Pozdrav(string jmeno)
    {
        // ▼ řešení
        return $"Ahoj, {jmeno}!";
        // ▲
    }

    /// <summary>Převeď text na celé číslo (např. "42" → 42). Použij int.Parse.</summary>
    public static int NaCislo(string text)
    {
        // ▼ řešení
        return int.Parse(text);
        // ▲
    }

    /// <summary>Převeď stupně Celsia na Fahrenheity: F = C * 9 / 5 + 32.</summary>
    public static double CelsiusNaFahrenheit(double celsius)
    {
        // ▼ řešení
        return celsius * 9 / 5 + 32;
        // ▲
    }

    /// <summary>
    /// Vypiš do konzole DVA řádky:
    ///   Jméno: {jmeno}
    ///   Věk: {vek}
    /// </summary>
    public static void VypisVizitku(string jmeno, int vek)
    {
        // ▼ řešení
        Console.WriteLine($"Jméno: {jmeno}");
        Console.WriteLine($"Věk: {vek}");
        // ▲
    }

    /// <summary>Vrať celočíselný podíl a zbytek po dělení jako text "17 / 5 = 3 zbytek 2".</summary>
    public static string DeleniSeZbytkem(int a, int b)
    {
        // ▼ řešení
        return $"{a} / {b} = {a / b} zbytek {a % b}";
        // ▲
    }
}
