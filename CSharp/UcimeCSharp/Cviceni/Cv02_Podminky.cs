namespace UcimeCSharp.Cviceni;

/// <summary>Cvičení 2 – Podmínky (if, else, switch, logické operátory).</summary>
public static class Cv02
{
    /// <summary>Vrať true, pokud je číslo sudé. Nápověda: operátor % (zbytek po dělení).</summary>
    public static bool JeSude(int n)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Převeď body z testu (0–100) na známku jako text:
    /// 90 a víc → "1", 75 a víc → "2", 60 a víc → "3", 45 a víc → "4", jinak "5".
    /// Body mimo rozsah 0–100 → "neplatné".
    /// </summary>
    public static string Znamka(int body)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Vrať největší ze tří čísel (bez Math.Max – použij if).</summary>
    public static int Max3(int a, int b, int c)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Přestupný rok: dělitelný 4, ALE ne 100, VÝJIMKA: dělitelný 400 je přestupný.
    /// (2024 ano, 1900 ne, 2000 ano)
    /// </summary>
    public static bool JePrestupny(int rok)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>Číslo dne 1–7 → "pondělí" … "neděle". Jiné číslo → "neplatný den". Použij switch.</summary>
    public static string DenVTydnu(int cislo)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }

    /// <summary>
    /// Cena vstupenky: děti do 6 let (včetně) zdarma = 0, do 18 let (včetně) 80,
    /// senioři od 65 let 100, ostatní 150. Student (jeStudent == true) ve věku 19–26 platí 100.
    /// </summary>
    public static int CenaVstupenky(int vek, bool jeStudent)
    {
        throw new NotImplementedException(); // TODO: smaž tento řádek a napiš svůj kód
    }
}
