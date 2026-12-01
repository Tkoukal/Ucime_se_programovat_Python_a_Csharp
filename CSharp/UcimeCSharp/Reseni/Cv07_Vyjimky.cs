namespace UcimeCSharp.Reseni;

/// <summary>Cvičení 7 – Výjimky a obrana proti špatnému vstupu.</summary>
public static class Cv07
{
    /// <summary>Převeď text na číslo. Když to nejde (null, "abc", ""), vrať vychozi. Použij int.TryParse.</summary>
    public static int BezpecneNaCislo(string? text, int vychozi)
    {
        // ▼ řešení
        return int.TryParse(text, out int cislo) ? cislo : vychozi;
        // ▲
    }

    /// <summary>
    /// Vyděl a / b. Pokud b == 0, VYHOĎ DivideByZeroException.
    /// (Pozor: dělení doublů nulou výjimku samo nevyhodí – vrátí nekonečno!)
    /// </summary>
    public static double Vydel(double a, double b)
    {
        // ▼ řešení
        if (b == 0) throw new DivideByZeroException("Dělitel nesmí být nula.");
        return a / b;
        // ▲
    }

    /// <summary>Ověř věk: pokud je &lt; 0 nebo &gt; 150, vyhoď ArgumentOutOfRangeException. Jinak ho vrať.</summary>
    public static int OverVek(int vek)
    {
        // ▼ řešení
        if (vek < 0 || vek > 150)
            throw new ArgumentOutOfRangeException(nameof(vek), vek, "Věk musí být 0–150.");
        return vek;
        // ▲
    }

    /// <summary>
    /// Vrať první řádek souboru. Když soubor neexistuje (FileNotFoundException), vrať "SOUBOR NENALEZEN".
    /// Když je soubor prázdný, vrať "". Zachyť JEN FileNotFoundException, nic jiného!
    /// </summary>
    public static string NactiPrvniRadek(string cesta)
    {
        // ▼ řešení
        try
        {
            using var reader = new StreamReader(cesta);
            return reader.ReadLine() ?? "";
        }
        catch (FileNotFoundException)
        {
            return "SOUBOR NENALEZEN";
        }
        // ▲
    }

    /// <summary>Sečti všechny položky, které jsou platná celá čísla. Neplatné přeskoč: ["1","x","2"] → 3.</summary>
    public static int SectiPlatna(string[] polozky)
    {
        // ▼ řešení
        int soucet = 0;
        foreach (var p in polozky)
            if (int.TryParse(p, out int cislo)) soucet += cislo;
        return soucet;
        // ▲
    }

    /// <summary>
    /// Spusť akci a vrať, jak dopadla: "OK" když proběhla, jinak název typu výjimky (např. "FormatException").
    /// Do proměnné `log` vždy (i při chybě!) přidej "hotovo" – použij finally.
    /// </summary>
    public static string ZkusSpustit(Action akce, List<string> log)
    {
        // ▼ řešení
        try
        {
            akce();
            return "OK";
        }
        catch (Exception ex)
        {
            return ex.GetType().Name;
        }
        finally
        {
            log.Add("hotovo");
        }
        // ▲
    }

    /// <summary>Vytvoř objednávku: když je počet kusů ≤ 0, vyhoď vlastní výjimku NeplatnaObjednavkaException.</summary>
    public static string Objednej(string zbozi, int kusu)
    {
        // ▼ řešení
        if (kusu <= 0) throw new NeplatnaObjednavkaException($"Nelze objednat {kusu} ks zboží {zbozi}.");
        return $"Objednáno: {kusu}× {zbozi}";
        // ▲
    }

    /// <summary>Vlastní výjimka = třída odvozená od Exception. (Tuhle už máš hotovou.)</summary>
    public class NeplatnaObjednavkaException : Exception
    {
        public NeplatnaObjednavkaException(string zprava) : base(zprava) { }
    }
}
