namespace UcimeCSharp.Projekty;

/// <summary>Projekt 2 – Hádání čísla. Procvičí: Random, while, podmínky, počítadlo.</summary>
public static class P02_HadaniCisla
{
    public static void Spust()
    {
        Console.WriteLine("=== HÁDÁNÍ ČÍSLA ===");
        Console.WriteLine("Obtížnost: 1) 1–10   2) 1–100   3) 1–1000");
        int max = (Console.ReadLine() ?? "2").Trim() switch { "1" => 10, "3" => 1000, _ => 100 };

        int tajne = Random.Shared.Next(1, max + 1);
        int pokusy = 0;
        Console.WriteLine($"Myslím si číslo od 1 do {max}. Hádej!");

        while (true)
        {
            int tip = (int)Katalog.NactiCislo("Tvůj tip: ");
            pokusy++;
            if (tip < tajne) Console.WriteLine("  ↑ Moje číslo je VĚTŠÍ.");
            else if (tip > tajne) Console.WriteLine("  ↓ Moje číslo je MENŠÍ.");
            else
            {
                Console.WriteLine($"  🎉 Uhodl jsi na {pokusy}. pokus!");
                // Optimální strategie (půlení intervalu) potřebuje log2(max) pokusů:
                int optimum = (int)Math.Ceiling(Math.Log2(max));
                Console.WriteLine(pokusy <= optimum
                    ? "  Skvělé – hraješ jako binární vyhledávání!"
                    : $"  Tip: zkus vždy půlit interval, pak stačí max. {optimum} pokusů.");
                return;
            }
        }
    }
}
