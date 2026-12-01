namespace UcimeCSharp.Engine;

/// <summary>
/// "Přehrávač" kódu: ukazuje, který řádek se právě provádí,
/// jaké hodnoty mají proměnné a co se vypsalo. Přesně to, co uvidíš v debuggeru
/// Visual Studia (okno Locals) při krokování klávesou F10.
/// </summary>
public static class Prehravac
{
    public static void Prehraj(UkazkaSekce ukazka, string nazevLekce)
    {
        if (ukazka.Kroky.Count == 0)
        {
            Konzole.Smaz();
            Konzole.Nadpis($"Ukázka: {ukazka.Nadpis}");
            Zvyraznovac.VypisBlok(ukazka.Kod);
            Konzole.Pokracuj();
            return;
        }

        int krok = 0;
        bool automaticky = false;
        while (true)
        {
            Vykresli(ukazka, krok, nazevLekce, automaticky);

            if (automaticky)
            {
                // V automatickém režimu čekáme 1,5 s, ale klávesa přehrávání zastaví.
                var konec = DateTime.Now.AddMilliseconds(1500);
                bool stisknuto = false;
                while (DateTime.Now < konec)
                {
                    if (!Console.IsInputRedirected && Console.KeyAvailable) { Konzole.Klavesa(); stisknuto = true; break; }
                    Thread.Sleep(50);
                }
                if (stisknuto || krok == ukazka.Kroky.Count - 1) automaticky = false;
                else { krok++; continue; }
                continue;
            }

            var k = Konzole.Klavesa();
            switch (k.Key)
            {
                case ConsoleKey.RightArrow:
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                case ConsoleKey.F10:
                    if (krok < ukazka.Kroky.Count - 1) krok++;
                    else return;
                    break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.Backspace:
                    if (krok > 0) krok--;
                    break;
                case ConsoleKey.Home:
                case ConsoleKey.R:
                    krok = 0;
                    break;
                case ConsoleKey.End:
                    krok = ukazka.Kroky.Count - 1;
                    break;
                case ConsoleKey.A:
                    automaticky = true;
                    break;
                case ConsoleKey.Escape:
                case ConsoleKey.Q:
                    return;
            }
        }
    }

    private static void Vykresli(UkazkaSekce ukazka, int index, string nazevLekce, bool automaticky)
    {
        var krok = ukazka.Kroky[index];
        var predchozi = index > 0 ? ukazka.Kroky[index - 1] : null;

        Konzole.Smaz();
        Konzole.Nadpis($"{nazevLekce} › Ukázka: {ukazka.Nadpis}");
        Konzole.Pis("  Krok ", ConsoleColor.DarkGray);
        Konzole.Pis($"{index + 1}/{ukazka.Kroky.Count}  ", ConsoleColor.White);
        Konzole.ProgressBar(index + 1, ukazka.Kroky.Count, 24);
        if (automaticky) Konzole.Pis("   ▶ přehrávám…", ConsoleColor.Green);
        Console.WriteLine();
        Console.WriteLine();

        Zvyraznovac.VypisBlok(ukazka.Kod, krok.Radek);
        Console.WriteLine();

        // --- Proměnné (jako okno Locals ve VS) ---
        Konzole.Oddelovac("Proměnné (ve VS okno Locals / Autos)");
        if (krok.Promenne.Count == 0)
            Konzole.Radek("   (zatím žádné)", ConsoleColor.DarkGray);
        foreach (var (nazev, hodnota) in krok.Promenne)
        {
            string? stara = predchozi?.Promenne.FirstOrDefault(p => p.Nazev == nazev).Hodnota;
            bool zmena = stara != hodnota;
            Konzole.Pis(zmena ? " * " : "   ", ConsoleColor.Yellow);
            Konzole.Pis($"{nazev,-14}", ConsoleColor.Cyan);
            Konzole.Pis(" = ", ConsoleColor.DarkGray);
            Konzole.Pis(hodnota, zmena ? ConsoleColor.Yellow : ConsoleColor.White);
            if (zmena && stara != null) Konzole.Pis($"   (bylo {stara})", ConsoleColor.DarkGray);
            Console.WriteLine();
        }

        // --- Výstup programu (vše vypsané až do tohoto kroku) ---
        Konzole.Oddelovac("Výstup konzole");
        var vystup = string.Concat(ukazka.Kroky.Take(index + 1).Select(k => k.Vystup.Length > 0 ? k.Vystup + "\n" : ""));
        if (vystup.Length == 0) Konzole.Radek("   (nic)", ConsoleColor.DarkGray);
        foreach (var r in vystup.TrimEnd('\n').Split('\n').Where(_ => vystup.Length > 0))
            Konzole.Radek("   " + r, ConsoleColor.White);

        // --- Vysvětlení ---
        Konzole.Oddelovac("Co se právě děje");
        Konzole.FormatovanyRadek(krok.Vysvetleni, ConsoleColor.Gray, "   ");
        Console.WriteLine();
        Konzole.Radek("[→/Enter/F10] další krok   [←] zpět   [A] přehrát automaticky   [R] od začátku   [Esc] konec",
            ConsoleColor.DarkGray);
    }
}
