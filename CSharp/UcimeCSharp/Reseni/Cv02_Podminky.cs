namespace UcimeCSharp.Reseni;

/// <summary>Cvičení 2 – Podmínky (if, else, switch, logické operátory).</summary>
public static class Cv02
{
    /// <summary>Vrať true, pokud je číslo sudé. Nápověda: operátor % (zbytek po dělení).</summary>
    public static bool JeSude(int n)
    {
        // ▼ řešení
        return n % 2 == 0;
        // ▲
    }

    /// <summary>
    /// Převeď body z testu (0–100) na známku jako text:
    /// 90 a víc → "1", 75 a víc → "2", 60 a víc → "3", 45 a víc → "4", jinak "5".
    /// Body mimo rozsah 0–100 → "neplatné".
    /// </summary>
    public static string Znamka(int body)
    {
        // ▼ řešení
        if (body < 0 || body > 100) return "neplatné";
        if (body >= 90) return "1";
        if (body >= 75) return "2";
        if (body >= 60) return "3";
        if (body >= 45) return "4";
        return "5";
        // ▲
    }

    /// <summary>Vrať největší ze tří čísel (bez Math.Max – použij if).</summary>
    public static int Max3(int a, int b, int c)
    {
        // ▼ řešení
        int max = a;
        if (b > max) max = b;
        if (c > max) max = c;
        return max;
        // ▲
    }

    /// <summary>
    /// Přestupný rok: dělitelný 4, ALE ne 100, VÝJIMKA: dělitelný 400 je přestupný.
    /// (2024 ano, 1900 ne, 2000 ano)
    /// </summary>
    public static bool JePrestupny(int rok)
    {
        // ▼ řešení
        return (rok % 4 == 0 && rok % 100 != 0) || rok % 400 == 0;
        // ▲
    }

    /// <summary>Číslo dne 1–7 → "pondělí" … "neděle". Jiné číslo → "neplatný den". Použij switch.</summary>
    public static string DenVTydnu(int cislo)
    {
        // ▼ řešení
        return cislo switch
        {
            1 => "pondělí",
            2 => "úterý",
            3 => "středa",
            4 => "čtvrtek",
            5 => "pátek",
            6 => "sobota",
            7 => "neděle",
            _ => "neplatný den"
        };
        // ▲
    }

    /// <summary>
    /// Cena vstupenky: děti do 6 let (včetně) zdarma = 0, do 18 let (včetně) 80,
    /// senioři od 65 let 100, ostatní 150. Student (jeStudent == true) ve věku 19–26 platí 100.
    /// </summary>
    public static int CenaVstupenky(int vek, bool jeStudent)
    {
        // ▼ řešení
        if (vek <= 6) return 0;
        if (vek <= 18) return 80;
        if (vek >= 65) return 100;
        if (jeStudent && vek <= 26) return 100;
        return 150;
        // ▲
    }
}
