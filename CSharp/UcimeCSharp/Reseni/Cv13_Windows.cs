namespace UcimeCSharp.Reseni;

/// <summary>
/// Cvičení 13 – Práce se systémem: cesty, složky, soubory, datum a čas, prostředí.
/// Třídy: Path, File, Directory, DirectoryInfo, FileInfo, Environment, DateTime, TimeSpan.
/// </summary>
public static class Cv13
{
    /// <summary>Spoj složku a název souboru do cesty (Path.Combine – sám přidá správné lomítko).</summary>
    public static string SlozCestu(string slozka, string soubor)
    {
        // ▼ řešení
        return Path.Combine(slozka, soubor);
        // ▲
    }

    /// <summary>Přípona bez tečky a malými písmeny: "C:\\Foto\\Dovolena.JPG" → "jpg". Bez přípony → "".</summary>
    public static string PriponaBezTecky(string cesta)
    {
        // ▼ řešení
        return Path.GetExtension(cesta).TrimStart('.').ToLowerInvariant();
        // ▲
    }

    /// <summary>Názvy souborů (bez cesty!) ve složce odpovídající masce (např. "*.txt"), seřazené abecedně.</summary>
    public static List<string> SouboryVeSlozce(string slozka, string maska)
    {
        // ▼ řešení
        return Directory.GetFiles(slozka, maska).Select(f => Path.GetFileName(f)).OrderBy(n => n).ToList();
        // ▲
    }

    /// <summary>Celková velikost všech souborů ve složce VČETNĚ podsložek (v bajtech).</summary>
    public static long VelikostSlozky(string slozka)
    {
        // ▼ řešení
        return new DirectoryInfo(slozka).GetFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
        // ▲
    }

    /// <summary>Kolik celých dní zbývá od data `od` do data `doDne` (TimeSpan.Days).</summary>
    public static int DnuMezi(DateTime od, DateTime doDne)
    {
        // ▼ řešení
        return (doDne.Date - od.Date).Days;
        // ▲
    }

    /// <summary>Je datum víkend? (DayOfWeek.Saturday / Sunday)</summary>
    public static bool JeVikend(DateTime datum)
    {
        // ▼ řešení
        return datum.DayOfWeek == DayOfWeek.Saturday || datum.DayOfWeek == DayOfWeek.Sunday;
        // ▲
    }

    /// <summary>Cesta ke složce Dokumenty aktuálního uživatele (Environment.SpecialFolder.MyDocuments).</summary>
    public static string SlozkaDokumenty()
    {
        // ▼ řešení
        return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        // ▲
    }

    /// <summary>
    /// Vytvoř ve složce `zaklad` podsložku "Zaloha_yyyyMMdd" (podle data `kdy`), zkopíruj do ní všechny
    /// soubory *.txt ze složky `zaklad` a vrať plnou cestu k nové složce.
    /// </summary>
    public static string ZalohujTexty(string zaklad, DateTime kdy)
    {
        // ▼ řešení
        string cil = Path.Combine(zaklad, $"Zaloha_{kdy:yyyyMMdd}");
        Directory.CreateDirectory(cil);
        foreach (var soubor in Directory.GetFiles(zaklad, "*.txt"))
            File.Copy(soubor, Path.Combine(cil, Path.GetFileName(soubor)), overwrite: true);
        return cil;
        // ▲
    }
}
