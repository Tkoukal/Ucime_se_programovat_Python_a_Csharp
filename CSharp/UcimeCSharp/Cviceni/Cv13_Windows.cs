namespace UcimeCSharp.Cviceni;

/// <summary>
/// Cvičení 13 – Práce se systémem: cesty, složky, soubory, datum a čas, prostředí.
/// Třídy: Path, File, Directory, DirectoryInfo, FileInfo, Environment, DateTime, TimeSpan.
/// </summary>
public static class Cv13
{
    /// <summary>Spoj složku a název souboru do cesty (Path.Combine – sám přidá správné lomítko).</summary>
    public static string SlozCestu(string slozka, string soubor)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Přípona bez tečky a malými písmeny: "C:\\Foto\\Dovolena.JPG" → "jpg". Bez přípony → "".</summary>
    public static string PriponaBezTecky(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Názvy souborů (bez cesty!) ve složce odpovídající masce (např. "*.txt"), seřazené abecedně.</summary>
    public static List<string> SouboryVeSlozce(string slozka, string maska)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Celková velikost všech souborů ve složce VČETNĚ podsložek (v bajtech).</summary>
    public static long VelikostSlozky(string slozka)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Kolik celých dní zbývá od data `od` do data `doDne` (TimeSpan.Days).</summary>
    public static int DnuMezi(DateTime od, DateTime doDne)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Je datum víkend? (DayOfWeek.Saturday / Sunday)</summary>
    public static bool JeVikend(DateTime datum)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Cesta ke složce Dokumenty aktuálního uživatele (Environment.SpecialFolder.MyDocuments).</summary>
    public static string SlozkaDokumenty()
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Vytvoř ve složce `zaklad` podsložku "Zaloha_yyyyMMdd" (podle data `kdy`), zkopíruj do ní všechny
    /// soubory *.txt ze složky `zaklad` a vrať plnou cestu k nové složce.
    /// </summary>
    public static string ZalohujTexty(string zaklad, DateTime kdy)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }
}
