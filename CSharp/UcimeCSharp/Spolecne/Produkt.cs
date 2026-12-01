namespace UcimeCSharp.Spolecne;

/// <summary>
/// Produkt v e-shopu. "record" je třída, která automaticky umí porovnání (==),
/// ToString() a dekonstrukci. Hodí se na data.
/// </summary>
public record Produkt(string Nazev, string Kategorie, decimal Cena, int Skladem);

/// <summary>Cesty k ukázkovým datům (složka Data se kopíruje vedle .exe).</summary>
public static class Data
{
    public static string Slozka => Path.Combine(AppContext.BaseDirectory, "Data");
    public static string Cesta(string soubor) => Path.Combine(Slozka, soubor);
}
