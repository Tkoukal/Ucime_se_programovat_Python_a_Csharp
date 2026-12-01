namespace UcimeCSharp.Projekty;

/// <summary>Projekt 1 – Kalkulačka. Procvičí: vstup, převod textu na číslo, switch, cyklus.</summary>
public static class P01_Kalkulacka
{
    public static void Spust()
    {
        Console.WriteLine("=== KALKULAČKA ===  (napiš \"konec\" pro ukončení)");
        while (true)
        {
            Console.WriteLine();
            double a = Katalog.NactiCislo("První číslo: ");
            Console.Write("Operace (+ - * / ^): ");
            string op = (Console.ReadLine() ?? "").Trim();
            if (op == "konec") return;
            double b = Katalog.NactiCislo("Druhé číslo: ");

            // switch výraz: každá větev vrací hodnotu
            string vysledek = op switch
            {
                "+" => (a + b).ToString(),
                "-" => (a - b).ToString(),
                "*" => (a * b).ToString(),
                "/" when b == 0 => "Nulou dělit nelze!",
                "/" => (a / b).ToString(),
                "^" => Math.Pow(a, b).ToString(),
                _ => $"Neznámá operace '{op}'"
            };
            Console.WriteLine($"Výsledek: {vysledek}");

            Console.Write("Pokračovat? (a/n): ");
            if ((Console.ReadLine() ?? "n").Trim().ToLower() != "a") return;
        }
    }
}
