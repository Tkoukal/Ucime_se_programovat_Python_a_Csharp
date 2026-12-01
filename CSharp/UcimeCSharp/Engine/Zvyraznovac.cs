namespace UcimeCSharp.Engine;

/// <summary>
/// Jednoduché zvýraznění syntaxe C# v konzoli (podobné barvám ve Visual Studiu).
/// Není to plnohodnotný parser - stačí na krátké ukázky.
/// </summary>
public static class Zvyraznovac
{
    private static readonly HashSet<string> KlicovaSlova = new()
    {
        "abstract","as","base","bool","break","byte","case","catch","char","class","const","continue",
        "decimal","default","delegate","do","double","else","enum","event","false","finally","float",
        "for","foreach","if","in","int","interface","internal","is","long","namespace","new","null",
        "object","out","override","private","protected","public","readonly","record","ref","return",
        "sealed","short","static","string","struct","switch","this","throw","true","try","typeof",
        "uint","ulong","using","var","virtual","void","while","async","await","get","set","init",
        "when","where","select","from","orderby","group","by","into","let","nameof","yield","partial","required"
    };

    private static readonly HashSet<string> KontrolniSlova = new()
    {
        "if","else","for","foreach","while","do","switch","case","break","continue","return","try",
        "catch","finally","throw","yield","await","in","when","default"
    };

    public static void VypisRadek(string radek, ConsoleColor? pozadi = null)
    {
        int i = 0;
        while (i < radek.Length)
        {
            char c = radek[i];

            // komentář
            if (c == '/' && i + 1 < radek.Length && radek[i + 1] == '/')
            {
                Konzole.Pis(radek[i..], ConsoleColor.DarkGreen, pozadi);
                return;
            }
            // řetězec (i interpolovaný $"..." a verbatim @"...")
            if (c == '"' || ((c == '$' || c == '@') && i + 1 < radek.Length && radek[i + 1] == '"'))
            {
                int start = i;
                i += c == '"' ? 1 : 2;
                while (i < radek.Length && radek[i] != '"')
                {
                    if (radek[i] == '\\') i++;
                    i++;
                }
                i = Math.Min(i + 1, radek.Length);
                Konzole.Pis(radek[start..i], ConsoleColor.DarkYellow, pozadi);
                continue;
            }
            // znak 'a'
            if (c == '\'')
            {
                int start = i;
                i++;
                while (i < radek.Length && radek[i] != '\'')
                {
                    if (radek[i] == '\\') i++;
                    i++;
                }
                i = Math.Min(i + 1, radek.Length);
                Konzole.Pis(radek[start..i], ConsoleColor.DarkYellow, pozadi);
                continue;
            }
            // číslo
            if (char.IsDigit(c))
            {
                int start = i;
                while (i < radek.Length && (char.IsLetterOrDigit(radek[i]) || radek[i] == '.' || radek[i] == '_')) i++;
                Konzole.Pis(radek[start..i], ConsoleColor.Magenta, pozadi);
                continue;
            }
            // identifikátor / klíčové slovo
            if (char.IsLetter(c) || c == '_')
            {
                int start = i;
                while (i < radek.Length && (char.IsLetterOrDigit(radek[i]) || radek[i] == '_')) i++;
                string slovo = radek[start..i];
                ConsoleColor barva;
                if (KontrolniSlova.Contains(slovo)) barva = ConsoleColor.Magenta;
                else if (KlicovaSlova.Contains(slovo)) barva = ConsoleColor.Blue;
                else if (char.IsUpper(slovo[0])) barva = ConsoleColor.Cyan;
                else barva = ConsoleColor.Gray;
                // metoda = identifikátor následovaný závorkou
                if (barva != ConsoleColor.Blue && barva != ConsoleColor.Magenta && i < radek.Length && radek[i] == '(')
                    barva = ConsoleColor.Yellow;
                Konzole.Pis(slovo, barva, pozadi);
                continue;
            }
            Konzole.Pis(c.ToString(), ConsoleColor.White, pozadi);
            i++;
        }
    }

    /// <summary>Vypíše blok kódu s čísly řádků. Volitelně zvýrazní jeden řádek (1 = první).</summary>
    public static void VypisBlok(IReadOnlyList<string> radky, int zvyraznenyRadek = -1, string odsazeni = "  ")
    {
        for (int r = 0; r < radky.Count; r++)
        {
            bool aktivni = r + 1 == zvyraznenyRadek;
            Konzole.Pis(odsazeni);
            if (aktivni) Konzole.Pis("▶", ConsoleColor.Green);
            else Konzole.Pis(" ");
            Konzole.Pis($"{r + 1,3} │ ", aktivni ? ConsoleColor.Green : ConsoleColor.DarkGray);
            VypisRadek(radky[r], aktivni ? ConsoleColor.DarkBlue : null);
            if (aktivni)
            {
                int dopln = Math.Max(0, Konzole.Sirka - radky[r].Length - odsazeni.Length - 8);
                Konzole.Pis(new string(' ', dopln), ConsoleColor.Gray, ConsoleColor.DarkBlue);
            }
            Console.WriteLine();
        }
    }
}
