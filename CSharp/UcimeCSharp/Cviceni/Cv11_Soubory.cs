using System.Text.Json;

namespace UcimeCSharp.Cviceni;

/// <summary>
/// Cvičení 11 – Soubory, CSV a JSON.
/// Ukázková data: Data/produkty.csv (oddělovač ';', desetinná čárka, první řádek = hlavička).
/// </summary>
public static class Cv11
{
    private static readonly CultureInfo Cesky = CultureInfo.GetCultureInfo("cs-CZ");

    /// <summary>Počet NEPRÁZDNÝCH řádků v textovém souboru.</summary>
    public static int PocetRadku(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Načti CSV se sloupci Nazev;Kategorie;Cena;Skladem (první řádek je hlavička – přeskoč ho).
    /// Cena je s desetinnou čárkou → decimal.Parse(text, Cesky). Prázdné řádky přeskoč.
    /// </summary>
    public static List<Produkt> NactiCsv(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Ulož produkty do CSV ve STEJNÉM formátu (včetně hlavičky "Nazev;Kategorie;Cena;Skladem").</summary>
    public static void UlozCsv(string cesta, List<Produkt> produkty)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Připiš na konec souboru řádek "[yyyy-MM-dd] zprava" (soubor nemusí existovat). File.AppendAllText.</summary>
    public static void PridejDoLogu(string cesta, DateTime kdy, string zprava)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Převeď produkt na JSON text (JsonSerializer.Serialize).</summary>
    public static string NaJson(Produkt produkt)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Převeď JSON text zpět na produkt (JsonSerializer.Deserialize).</summary>
    public static Produkt? ZJson(string json)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Bezpečné načtení: projdi CSV a vrať počet řádků, které NEJDOU převést (špatná cena / počet / málo sloupců).
    /// Hlavičku nepočítej. Data/produkty_chybne.csv obsahuje schválně pokažené řádky.
    /// </summary>
    public static int PocetChybnychRadku(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }
}
