namespace UcimeCSharp.Cviceni;

/// <summary>Cvičení 6 – Práce s textem (string, StringBuilder).</summary>
public static class Cv06
{
    /// <summary>Počet samohlásek (a e i o u y + á é ě í ó ú ů ý), velikost písmen nehraje roli.</summary>
    public static int PocetSamohlasek(string text)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Je text palindrom? Ignoruj mezery a velikost písmen ("Jelenovi pivo nelej" → true).</summary>
    public static bool JePalindrom(string text)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Iniciály: "Jan Amos Komenský" → "J. A. K." (slova odděluj jednou mezerou).</summary>
    public static string Inicialy(string celeJmeno)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Obrať pořadí slov: "ahoj jak se máš" → "máš se jak ahoj".</summary>
    public static string ObracenaSlova(string veta)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Nahraď každý výskyt slova hvězdičkami stejné délky: ("to je blbost", "blbost") → "to je ******".</summary>
    public static string Cenzura(string text, string slovo)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Udělej z nadpisu název souboru: oříznout mezery na krajích, malá písmena,
    /// mezery nahradit pomlčkou: "  Moje Poznámky 2024 " → "moje-poznámky-2024".
    /// </summary>
    public static string NaNazevSouboru(string nadpis)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Zarovnej tabulku: pro jméno a cenu vrať řádek, kde jméno je zarovnané vlevo na 10 znaků
    /// a cena vpravo na 6 znaků: ("Chleba", 35) → "Chleba        35". Nápověda: $"{x,-10}{y,6}".
    /// </summary>
    public static string RadekTabulky(string nazev, int cena)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Spoj čísla 1..n do textu "1, 2, 3" pomocí StringBuilderu (nebo string.Join).</summary>
    public static string SpojCisla(int n)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }
}
