namespace UcimeCSharp.Engine;

/// <summary>
/// Pomocné metody pro barevný výpis do konzole.
/// Za zmínku stojí: Console.ForegroundColor, Console.BackgroundColor, Console.ReadKey.
/// </summary>
public static class Konzole
{
    public static int Sirka => Math.Clamp(SafeWidth() - 1, 60, 120);

    private static int SafeWidth()
    {
        try { return Console.WindowWidth; } catch { return 100; }
    }

    public static void Pis(string text, ConsoleColor barva = ConsoleColor.Gray, ConsoleColor? pozadi = null)
    {
        var puvodni = Console.ForegroundColor;
        var puvodniPozadi = Console.BackgroundColor;
        Console.ForegroundColor = barva;
        if (pozadi.HasValue) Console.BackgroundColor = pozadi.Value;
        Console.Write(text);
        Console.ForegroundColor = puvodni;
        Console.BackgroundColor = puvodniPozadi;
    }

    public static void Radek(string text = "", ConsoleColor barva = ConsoleColor.Gray)
    {
        Pis(text, barva);
        Console.WriteLine();
    }

    public static void Smaz()
    {
        try { Console.Clear(); } catch { Console.WriteLine(); }
    }

    public static void Nadpis(string text, ConsoleColor barva = ConsoleColor.Cyan)
    {
        int sirka = Sirka;
        string obsah = $" {text} ";
        int zbytek = Math.Max(2, sirka - obsah.Length - 3);
        Radek("═══" + obsah + new string('═', zbytek), barva);
    }

    public static void Oddelovac(string popisek = "", ConsoleColor barva = ConsoleColor.DarkGray)
    {
        int sirka = Sirka;
        if (string.IsNullOrEmpty(popisek))
            Radek(new string('─', sirka), barva);
        else
            Radek("── " + popisek + " " + new string('─', Math.Max(2, sirka - popisek.Length - 4)), barva);
    }

    /// <summary>Vypíše text s jednoduchým formátováním: `kód`, **tučně**.</summary>
    public static void FormatovanyRadek(string text, ConsoleColor zakladni = ConsoleColor.Gray, string odsazeni = "")
    {
        foreach (var radek in Zalom(text, Sirka - odsazeni.Length - 1))
        {
            Pis(odsazeni);
            FormatovanyUsek(radek, zakladni);
            Console.WriteLine();
        }
    }

    /// <summary>Odrážka: první řádek začíná "•", další řádky jsou odsazené pod text.</summary>
    public static void Odrazka(string text, string odsazeni = "   ")
    {
        bool prvni = true;
        foreach (var radek in Zalom(text, Sirka - odsazeni.Length - 3))
        {
            Pis(odsazeni);
            Pis(prvni ? "• " : "  ", ConsoleColor.Cyan);
            FormatovanyUsek(radek, ConsoleColor.Gray);
            Console.WriteLine();
            prvni = false;
        }
    }

    private static void FormatovanyUsek(string text, ConsoleColor zakladni)
    {
        int i = 0;
        var sb = new StringBuilder();
        while (i < text.Length)
        {
            if (text[i] == '`')
            {
                int konec = text.IndexOf('`', i + 1);
                if (konec > i)
                {
                    Pis(sb.ToString(), zakladni); sb.Clear();
                    Pis(text.Substring(i + 1, konec - i - 1), ConsoleColor.Yellow);
                    i = konec + 1;
                    continue;
                }
            }
            if (i + 1 < text.Length && text[i] == '*' && text[i + 1] == '*')
            {
                int konec = text.IndexOf("**", i + 2, StringComparison.Ordinal);
                if (konec > i)
                {
                    Pis(sb.ToString(), zakladni); sb.Clear();
                    Pis(text.Substring(i + 2, konec - i - 2), ConsoleColor.White);
                    i = konec + 2;
                    continue;
                }
            }
            sb.Append(text[i]);
            i++;
        }
        Pis(sb.ToString(), zakladni);
    }

    /// <summary>Zalomí dlouhý text na víc řádků podle mezer (nerozdělí `kód` přes řádky, pokud nemusí).</summary>
    public static IEnumerable<string> Zalom(string text, int sirka)
    {
        if (text.Length <= sirka) { yield return text; yield break; }
        var slova = text.Split(' ');
        var radek = new StringBuilder();
        foreach (var slovo in slova)
        {
            if (radek.Length + slovo.Length + 1 > sirka && radek.Length > 0)
            {
                yield return radek.ToString();
                radek.Clear();
            }
            if (radek.Length > 0) radek.Append(' ');
            radek.Append(slovo);
        }
        if (radek.Length > 0) yield return radek.ToString();
    }

    public static ConsoleKeyInfo Klavesa()
    {
        try
        {
            if (Console.IsInputRedirected)
            {
                int c = Console.Read();
                if (c == -1) return new ConsoleKeyInfo('\u001b', ConsoleKey.Escape, false, false, false);
                char ch = (char)c;
                if (ch == '\r' || ch == '\n') return new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false);
                return new ConsoleKeyInfo(ch, KlavesaZeZnaku(ch), false, false, false);
            }
            return Console.ReadKey(intercept: true);
        }
        catch (InvalidOperationException)
        {
            return new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false);
        }
    }

    private static ConsoleKey KlavesaZeZnaku(char ch)
    {
        ch = char.ToUpperInvariant(ch);
        if (ch >= 'A' && ch <= 'Z') return (ConsoleKey)ch;
        if (ch >= '0' && ch <= '9') return (ConsoleKey)ch;
        return ConsoleKey.Spacebar;
    }

    public static void Pokracuj(string text = "Pokračuj libovolnou klávesou…")
    {
        Radek();
        Radek(text, ConsoleColor.DarkGray);
        Klavesa();
    }

    public static string Vstup(string vyzva)
    {
        Pis(vyzva, ConsoleColor.White);
        Console.ForegroundColor = ConsoleColor.Yellow;
        string? radek = Console.ReadLine();
        Console.ResetColor();
        return radek?.Trim() ?? "q";   // null = konec vstupu (Ctrl+Z) → odejít
    }

    public static void Uspech(string text) => Radek("✔ " + text, ConsoleColor.Green);
    public static void Chyba(string text) => Radek("✘ " + text, ConsoleColor.Red);
    public static void Info(string text) => Radek("ℹ " + text, ConsoleColor.Cyan);
    public static void Tip(string text) => FormatovanyRadek("💡 " + text, ConsoleColor.DarkYellow);

    public static void ProgressBar(int hotovo, int celkem, int sirka = 30)
    {
        double podil = celkem == 0 ? 0 : (double)hotovo / celkem;
        int plne = (int)Math.Round(podil * sirka);
        Pis("[", ConsoleColor.DarkGray);
        Pis(new string('█', plne), ConsoleColor.Green);
        Pis(new string('░', sirka - plne), ConsoleColor.DarkGray);
        Pis("] ", ConsoleColor.DarkGray);
        Pis($"{podil:P0}", ConsoleColor.White);
    }

    /// <summary>Odstraní diakritiku: "Příliš" -> "Prilis". Hodí se pro vyhledávání.</summary>
    public static string BezDiakritiky(string text)
    {
        var normalizovany = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalizovany)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
    }
}
