namespace UcimeCSharp.Cviceni;

/// <summary>Cvičení 7 – Výjimky a obrana proti špatnému vstupu.</summary>
public static class Cv07
{
    /// <summary>Převeď text na číslo. Když to nejde (null, "abc", ""), vrať vychozi. Použij int.TryParse.</summary>
    public static int BezpecneNaCislo(string? text, int vychozi)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Vyděl a / b. Pokud b == 0, VYHOĎ DivideByZeroException.
    /// (Pozor: dělení doublů nulou výjimku samo nevyhodí – vrátí nekonečno!)
    /// </summary>
    public static double Vydel(double a, double b)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Ověř věk: pokud je &lt; 0 nebo &gt; 150, vyhoď ArgumentOutOfRangeException. Jinak ho vrať.</summary>
    public static int OverVek(int vek)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Vrať první řádek souboru. Když soubor neexistuje (FileNotFoundException), vrať "SOUBOR NENALEZEN".
    /// Když je soubor prázdný, vrať "". Zachyť JEN FileNotFoundException, nic jiného!
    /// </summary>
    public static string NactiPrvniRadek(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Sečti všechny položky, které jsou platná celá čísla. Neplatné přeskoč: ["1","x","2"] → 3.</summary>
    public static int SectiPlatna(string[] polozky)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Spusť akci a vrať, jak dopadla: "OK" když proběhla, jinak název typu výjimky (např. "FormatException").
    /// Do proměnné `log` vždy (i při chybě!) přidej "hotovo" – použij finally.
    /// </summary>
    public static string ZkusSpustit(Action akce, List<string> log)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Vytvoř objednávku: když je počet kusů ≤ 0, vyhoď vlastní výjimku NeplatnaObjednavkaException.</summary>
    public static string Objednej(string zbozi, int kusu)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Vlastní výjimka = třída odvozená od Exception. (Tuhle už máš hotovou.)</summary>
    public class NeplatnaObjednavkaException : Exception
    {
        public NeplatnaObjednavkaException(string zprava) : base(zprava) { }
    }
}
