namespace UcimeCSharp.Projekty;

/// <summary>Projekt 5 – Správce úkolů. Procvičí: třídy, List, menu, ukládání do souboru, ošetření vstupu.</summary>
public static class P05_SpravceUkolu
{
    /// <summary>Jeden úkol. Třída drží data i chování (označení hotového).</summary>
    public class Ukol
    {
        public string Text { get; set; }
        public bool Hotovo { get; private set; }
        public DateTime Vytvoreno { get; }

        public Ukol(string text, bool hotovo = false, DateTime? vytvoreno = null)
        {
            Text = text;
            Hotovo = hotovo;
            Vytvoreno = vytvoreno ?? DateTime.Now;
        }

        public void OznacHotovo() => Hotovo = true;

        // Formát pro uložení do souboru: hotovo|datum|text
        public string NaRadek() => $"{(Hotovo ? 1 : 0)}|{Vytvoreno:O}|{Text}";

        public static Ukol ZRadku(string radek)
        {
            var c = radek.Split('|', 3);
            return new Ukol(c[2], c[0] == "1", DateTime.Parse(c[1], null, DateTimeStyles.RoundtripKind));
        }

        public override string ToString() => $"[{(Hotovo ? "x" : " ")}] {Text}  ({Vytvoreno:d. M. HH:mm})";
    }

    private static string Soubor => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "UcimeCSharp", "ukoly.txt");

    public static void Spust()
    {
        var ukoly = Nacti();
        while (true)
        {
            Console.WriteLine("\n=== ÚKOLY ===");
            if (ukoly.Count == 0) Console.WriteLine("  (žádné úkoly)");
            for (int i = 0; i < ukoly.Count; i++)
                Console.WriteLine($"  {i + 1}. {ukoly[i]}");
            Console.WriteLine("\n p) přidat   h) hotovo   s) smazat   u) uklidit hotové   k) konec");
            Console.Write("> ");
            switch ((Console.ReadLine() ?? "k").Trim().ToLower())
            {
                case "p":
                    Console.Write("Text úkolu: ");
                    string text = (Console.ReadLine() ?? "").Trim();
                    if (text.Length == 0) Console.WriteLine("Prázdný úkol nepřidám.");
                    else ukoly.Add(new Ukol(text.Replace("|", "/")));
                    break;
                case "h":
                    if (VyberIndex(ukoly.Count) is int h) ukoly[h].OznacHotovo();
                    break;
                case "s":
                    if (VyberIndex(ukoly.Count) is int s) ukoly.RemoveAt(s);
                    break;
                case "u":
                    int odstraneno = ukoly.RemoveAll(u => u.Hotovo);
                    Console.WriteLine($"Odstraněno {odstraneno} hotových úkolů.");
                    break;
                case "k":
                    Uloz(ukoly);
                    Console.WriteLine($"Uloženo do {Soubor}");
                    return;
            }
        }
    }

    private static int? VyberIndex(int pocet)
    {
        Console.Write("Číslo úkolu: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= pocet) return n - 1;
        Console.WriteLine("Takový úkol neexistuje.");
        return null;
    }

    private static List<Ukol> Nacti()
    {
        if (!File.Exists(Soubor)) return new List<Ukol>();
        var ukoly = new List<Ukol>();
        foreach (var radek in File.ReadAllLines(Soubor))
        {
            try { ukoly.Add(Ukol.ZRadku(radek)); }
            catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException)
            {
                Console.WriteLine($"Přeskakuji poškozený řádek: {radek}");
            }
        }
        return ukoly;
    }

    private static void Uloz(List<Ukol> ukoly)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Soubor)!);
        File.WriteAllLines(Soubor, ukoly.Select(u => u.NaRadek()));
    }
}
