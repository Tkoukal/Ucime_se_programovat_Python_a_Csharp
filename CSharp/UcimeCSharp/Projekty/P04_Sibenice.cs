namespace UcimeCSharp.Projekty;

/// <summary>Projekt 4 – Šibenice. Procvičí: pole, HashSet, řetězce, cyklus hry.</summary>
public static class P04_Sibenice
{
    private static readonly string[] Slova =
    {
        "programátor", "proměnná", "cyklus", "podmínka", "výjimka", "kompilátor",
        "debugger", "metoda", "třída", "rozhraní", "kolekce", "řetězec"
    };

    public static void Spust()
    {
        string slovo = Slova[Random.Shared.Next(Slova.Length)];
        var uhodnuta = new HashSet<char>();
        var spatna = new HashSet<char>();
        int zivoty = 7;

        Console.WriteLine("=== ŠIBENICE ===  (téma: programování)");
        while (zivoty > 0)
        {
            // Zobrazení slova: uhodnutá písmena, ostatní jako _
            string zobrazeni = string.Join(" ", slovo.Select(z => uhodnuta.Contains(z) ? z : '_'));
            Console.WriteLine();
            Console.WriteLine($"  {zobrazeni}");
            Console.WriteLine($"  Životy: {new string('♥', zivoty)}   Špatně: {string.Join(", ", spatna)}");

            if (slovo.All(uhodnuta.Contains))
            {
                Console.WriteLine($"  🎉 Vyhrál jsi! Slovo bylo \"{slovo}\".");
                return;
            }

            Console.Write("  Písmeno: ");
            string vstup = (Console.ReadLine() ?? "").Trim().ToLower();
            if (vstup.Length != 1 || !char.IsLetter(vstup[0]))
            {
                Console.WriteLine("  Zadej jedno písmeno.");
                continue;
            }

            char pismeno = vstup[0];
            if (uhodnuta.Contains(pismeno) || spatna.Contains(pismeno))
                Console.WriteLine("  To už jsi zkoušel.");
            else if (slovo.Contains(pismeno))
                uhodnuta.Add(pismeno);
            else
            {
                spatna.Add(pismeno);
                zivoty--;
            }
        }
        Console.WriteLine($"  💀 Prohrál jsi. Slovo bylo \"{slovo}\".");
    }
}
