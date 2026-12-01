namespace UcimeCSharp.Cviceni;

/// <summary>
/// Cvičení 10 – LINQ. Všechno řeš JEDNÍM výrazem s LINQ (Where, Select, OrderBy, Sum, GroupBy…).
/// Produkt je record: Produkt(string Nazev, string Kategorie, decimal Cena, int Skladem).
/// </summary>
public static class Cv10
{
    /// <summary>Názvy produktů levnějších než limit, seřazené abecedně.</summary>
    public static List<string> NazvyLevnejsichNez(List<Produkt> produkty, decimal limit)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Celková hodnota skladu = součet (Cena * Skladem).</summary>
    public static decimal HodnotaSkladu(List<Produkt> produkty)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Nejdražší produkt v dané kategorii, nebo null, když v ní nic není.</summary>
    public static Produkt? NejdrazsiV(List<Produkt> produkty, string kategorie)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Kolik produktů je v které kategorii: { "Ovoce": 3, "Pečivo": 2 }.</summary>
    public static Dictionary<string, int> PocetPodleKategorie(List<Produkt> produkty)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Druhé mocniny lichých čísel: [1,2,3,4,5] → [1, 9, 25].</summary>
    public static List<int> DruheMocninyLichych(IEnumerable<int> cisla)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Je některý produkt vyprodaný (Skladem == 0)? Použij Any.</summary>
    public static bool NecoVyprodano(List<Produkt> produkty)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Průměrná cena v každé kategorii, zaokrouhlená na 2 desetinná místa (Math.Round).</summary>
    public static Dictionary<string, decimal> PrumernaCenaPodleKategorie(List<Produkt> produkty)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Stránkování: vrať názvy na stránce `strana` (od 1), `naStranu` položek, v původním pořadí. Skip + Take.</summary>
    public static List<string> Stranka(List<Produkt> produkty, int strana, int naStranu)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }
}
