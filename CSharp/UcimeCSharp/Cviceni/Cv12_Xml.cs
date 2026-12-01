using System.Xml.Linq;

namespace UcimeCSharp.Cviceni;

/// <summary>
/// Cvičení 12 – XML pomocí LINQ to XML (XDocument, XElement).
/// Ukázková data: Data/knihovna.xml
///   &lt;knihovna&gt;
///     &lt;kniha id="1" rok="1920"&gt;&lt;nazev&gt;R.U.R.&lt;/nazev&gt;&lt;autor&gt;Karel Čapek&lt;/autor&gt;&lt;zanr&gt;drama&lt;/zanr&gt;&lt;/kniha&gt;
/// </summary>
public static class Cv12
{
    /// <summary>Seznam názvů všech knih (v pořadí, jak jsou v souboru).</summary>
    public static List<string> NazvyKnih(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Názvy knih daného autora.</summary>
    public static List<string> KnihyAutora(string cesta, string autor)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Rok vydání nejstarší knihy (atribut rok).</summary>
    public static int NejstarsiRok(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Vytvoř element: &lt;kniha rok="2001"&gt;&lt;nazev&gt;…&lt;/nazev&gt;&lt;autor&gt;…&lt;/autor&gt;&lt;/kniha&gt;</summary>
    public static XElement VytvorKnihu(string nazev, string autor, int rok)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Načti soubor, přidej do kořene novou knihu (použij VytvorKnihu) a ulož ho zpět.</summary>
    public static void PridejKnihu(string cesta, string nazev, string autor, int rok)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Počet knih podle žánru (element zanr): { "drama": 2, "román": 3 }.</summary>
    public static Dictionary<string, int> PocetPodleZanru(string cesta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }
}
