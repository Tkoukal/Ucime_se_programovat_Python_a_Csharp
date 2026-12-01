namespace UcimeCSharp.Reseni;

/// <summary>Cvičení 3 – Cykly (for, while, do-while, break, continue).</summary>
public static class Cv03
{
    /// <summary>Vrať součet čísel 1 + 2 + … + n. Pro n &lt; 1 vrať 0.</summary>
    public static int SoucetDo(int n)
    {
        // ▼ řešení
        int soucet = 0;
        for (int i = 1; i <= n; i++)
            soucet += i;
        return soucet;
        // ▲
    }

    /// <summary>Faktoriál: n! = 1 * 2 * … * n, 0! = 1. Použij long (rychle roste!).</summary>
    public static long Faktorial(int n)
    {
        // ▼ řešení
        long vysledek = 1;
        for (int i = 2; i <= n; i++)
            vysledek *= i;
        return vysledek;
        // ▲
    }

    /// <summary>Kolik dělitelů má číslo n? (12 → 1,2,3,4,6,12 → 6)</summary>
    public static int PocetDelitelu(int n)
    {
        // ▼ řešení
        int pocet = 0;
        for (int d = 1; d <= n; d++)
            if (n % d == 0) pocet++;
        return pocet;
        // ▲
    }

    /// <summary>Odpočet: Odpocet(3) → "3 2 1 Start!". Použij while.</summary>
    public static string Odpocet(int od)
    {
        // ▼ řešení
        var sb = new StringBuilder();
        while (od > 0)
        {
            sb.Append(od).Append(' ');
            od--;
        }
        sb.Append("Start!");
        return sb.ToString();
        // ▲
    }

    /// <summary>Je n prvočíslo? (dělitelné jen 1 a sebou samým; 0 a 1 nejsou prvočísla)</summary>
    public static bool JePrvocislo(int n)
    {
        // ▼ řešení
        if (n < 2) return false;
        for (int d = 2; d * d <= n; d++)
            if (n % d == 0) return false;
        return true;
        // ▲
    }

    /// <summary>
    /// Trojúhelník z hvězdiček, řádky odděl znakem '\n' (bez '\n' na konci):
    /// Trojuhelnik(3) → "*\n**\n***"
    /// Nápověda: vnořený cyklus nebo new string('*', i).
    /// </summary>
    public static string Trojuhelnik(int vyska)
    {
        // ▼ řešení
        var radky = new List<string>();
        for (int i = 1; i <= vyska; i++)
            radky.Add(new string('*', i));
        return string.Join("\n", radky);
        // ▲
    }

    /// <summary>Ciferný součet: 1234 → 1+2+3+4 = 10. Nápověda: n % 10 a n / 10 v cyklu while.</summary>
    public static int CifernySoucet(int n)
    {
        // ▼ řešení
        n = Math.Abs(n);
        int soucet = 0;
        while (n > 0)
        {
            soucet += n % 10;
            n /= 10;
        }
        return soucet;
        // ▲
    }

    /// <summary>
    /// Sečti čísla od 1 do n, ale přeskoč (continue) čísla dělitelná 3
    /// a skonči (break), jakmile součet přesáhne 50. Vrať součet.
    /// </summary>
    public static int SoucetSPreskakovanim(int n)
    {
        // ▼ řešení
        int soucet = 0;
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0) continue;
            soucet += i;
            if (soucet > 50) break;
        }
        return soucet;
        // ▲
    }
}
