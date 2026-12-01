using System.Text.Json;

namespace UcimeCSharp.Reseni;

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
        // ▼ řešení
        return File.ReadAllLines(cesta).Count(r => !string.IsNullOrWhiteSpace(r));
        // ▲
    }

    /// <summary>
    /// Načti CSV se sloupci Nazev;Kategorie;Cena;Skladem (první řádek je hlavička – přeskoč ho).
    /// Cena je s desetinnou čárkou → decimal.Parse(text, Cesky). Prázdné řádky přeskoč.
    /// </summary>
    public static List<Produkt> NactiCsv(string cesta)
    {
        // ▼ řešení
        var produkty = new List<Produkt>();
        foreach (var radek in File.ReadLines(cesta, Encoding.UTF8).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(radek)) continue;
            var s = radek.Split(';');
            produkty.Add(new Produkt(s[0].Trim(), s[1].Trim(), decimal.Parse(s[2], Cesky), int.Parse(s[3])));
        }
        return produkty;
        // ▲
    }

    /// <summary>Ulož produkty do CSV ve STEJNÉM formátu (včetně hlavičky "Nazev;Kategorie;Cena;Skladem").</summary>
    public static void UlozCsv(string cesta, List<Produkt> produkty)
    {
        // ▼ řešení
        using var writer = new StreamWriter(cesta, false, Encoding.UTF8);
        writer.WriteLine("Nazev;Kategorie;Cena;Skladem");
        foreach (var p in produkty)
            writer.WriteLine($"{p.Nazev};{p.Kategorie};{p.Cena.ToString(Cesky)};{p.Skladem}");
        // ▲
    }

    /// <summary>Připiš na konec souboru řádek "[yyyy-MM-dd] zprava" (soubor nemusí existovat). File.AppendAllText.</summary>
    public static void PridejDoLogu(string cesta, DateTime kdy, string zprava)
    {
        // ▼ řešení
        File.AppendAllText(cesta, $"[{kdy:yyyy-MM-dd}] {zprava}{Environment.NewLine}");
        // ▲
    }

    /// <summary>Převeď produkt na JSON text (JsonSerializer.Serialize).</summary>
    public static string NaJson(Produkt produkt)
    {
        // ▼ řešení
        return JsonSerializer.Serialize(produkt);
        // ▲
    }

    /// <summary>Převeď JSON text zpět na produkt (JsonSerializer.Deserialize).</summary>
    public static Produkt? ZJson(string json)
    {
        // ▼ řešení
        return JsonSerializer.Deserialize<Produkt>(json);
        // ▲
    }

    /// <summary>
    /// Bezpečné načtení: projdi CSV a vrať počet řádků, které NEJDOU převést (špatná cena / počet / málo sloupců).
    /// Hlavičku nepočítej. Data/produkty_chybne.csv obsahuje schválně pokažené řádky.
    /// </summary>
    public static int PocetChybnychRadku(string cesta)
    {
        // ▼ řešení
        int chyb = 0;
        foreach (var radek in File.ReadLines(cesta).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(radek)) continue;
            var s = radek.Split(';');
            bool ok = s.Length == 4
                      && decimal.TryParse(s[2], NumberStyles.Number, Cesky, out _)
                      && int.TryParse(s[3], out _);
            if (!ok) chyb++;
        }
        return chyb;
        // ▲
    }
}
