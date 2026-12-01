namespace UcimeCSharp.Reseni;

/// <summary>Cvičení 6 – Práce s textem (string, StringBuilder).</summary>
public static class Cv06
{
    /// <summary>Počet samohlásek (a e i o u y + á é ě í ó ú ů ý), velikost písmen nehraje roli.</summary>
    public static int PocetSamohlasek(string text)
    {
        // ▼ řešení
        const string samohlasky = "aeiouyáéěíóúůý";
        int pocet = 0;
        foreach (char z in text.ToLower())
            if (samohlasky.Contains(z)) pocet++;
        return pocet;
        // ▲
    }

    /// <summary>Je text palindrom? Ignoruj mezery a velikost písmen ("Jelenovi pivo nelej" → true).</summary>
    public static bool JePalindrom(string text)
    {
        // ▼ řešení
        string cisty = text.Replace(" ", "").ToLower();
        for (int i = 0; i < cisty.Length / 2; i++)
            if (cisty[i] != cisty[cisty.Length - 1 - i]) return false;
        return true;
        // ▲
    }

    /// <summary>Iniciály: "Jan Amos Komenský" → "J. A. K." (slova odděluj jednou mezerou).</summary>
    public static string Inicialy(string celeJmeno)
    {
        // ▼ řešení
        var slova = celeJmeno.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var inicialy = new List<string>();
        foreach (var s in slova) inicialy.Add(char.ToUpper(s[0]) + ".");
        return string.Join(" ", inicialy);
        // ▲
    }

    /// <summary>Obrať pořadí slov: "ahoj jak se máš" → "máš se jak ahoj".</summary>
    public static string ObracenaSlova(string veta)
    {
        // ▼ řešení
        var slova = veta.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Array.Reverse(slova);
        return string.Join(" ", slova);
        // ▲
    }

    /// <summary>Nahraď každý výskyt slova hvězdičkami stejné délky: ("to je blbost", "blbost") → "to je ******".</summary>
    public static string Cenzura(string text, string slovo)
    {
        // ▼ řešení
        return text.Replace(slovo, new string('*', slovo.Length));
        // ▲
    }

    /// <summary>
    /// Udělej z nadpisu název souboru: oříznout mezery na krajích, malá písmena,
    /// mezery nahradit pomlčkou: "  Moje Poznámky 2024 " → "moje-poznámky-2024".
    /// </summary>
    public static string NaNazevSouboru(string nadpis)
    {
        // ▼ řešení
        return nadpis.Trim().ToLower().Replace(' ', '-');
        // ▲
    }

    /// <summary>
    /// Zarovnej tabulku: pro jméno a cenu vrať řádek, kde jméno je zarovnané vlevo na 10 znaků
    /// a cena vpravo na 6 znaků: ("Chleba", 35) → "Chleba        35". Nápověda: $"{x,-10}{y,6}".
    /// </summary>
    public static string RadekTabulky(string nazev, int cena)
    {
        // ▼ řešení
        return $"{nazev,-10}{cena,6}";
        // ▲
    }

    /// <summary>Spoj čísla 1..n do textu "1, 2, 3" pomocí StringBuilderu (nebo string.Join).</summary>
    public static string SpojCisla(int n)
    {
        // ▼ řešení
        var sb = new StringBuilder();
        for (int i = 1; i <= n; i++)
        {
            if (i > 1) sb.Append(", ");
            sb.Append(i);
        }
        return sb.ToString();
        // ▲
    }
}
