using System.Text.Json;

namespace UcimeCSharp.Projekty;

/// <summary>Projekt 6 – Evidence výdajů. Procvičí: CSV, record, LINQ (GroupBy, Sum), validace vstupu, JSON export.</summary>
public static class P06_EvidenceVydaju
{
    public record Vydaj(DateTime Datum, string Kategorie, string Popis, decimal Castka);

    private static readonly CultureInfo Cz = CultureInfo.GetCultureInfo("cs-CZ");

    public static void Spust()
    {
        // Pracujeme s kopií v Dokumentech, aby se ukázková data nepřepsala.
        string cesta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UcimeCSharp_vydaje.csv");
        if (!File.Exists(cesta)) File.Copy(Data.Cesta("vydaje.csv"), cesta);
        var vydaje = NactiCsv(cesta);

        while (true)
        {
            Console.WriteLine($"\n=== EVIDENCE VÝDAJŮ ===  ({vydaje.Count} záznamů, soubor {cesta})");
            Console.WriteLine(" 1) Vypsat všechny   2) Součty podle kategorií   3) Součty podle měsíců");
            Console.WriteLine(" 4) Přidat výdaj     5) Nejdražší 3 výdaje        6) Export do JSON   0) Uložit a konec");
            Console.Write("> ");
            switch ((Console.ReadLine() ?? "0").Trim())
            {
                case "1":
                    Console.WriteLine($"{"Datum",-12}{"Kategorie",-12}{"Popis",-20}{"Částka",12}");
                    Console.WriteLine(new string('-', 56));
                    foreach (var v in vydaje.OrderBy(v => v.Datum))
                        Console.WriteLine($"{v.Datum:dd.MM.yyyy}  {v.Kategorie,-12}{v.Popis,-20}{v.Castka.ToString("N2", Cz),12}");
                    Console.WriteLine(new string('-', 56));
                    Console.WriteLine($"{"CELKEM",-44}{vydaje.Sum(v => v.Castka).ToString("N2", Cz),12}");
                    break;

                case "2":
                    decimal celkem = vydaje.Sum(v => v.Castka);
                    foreach (var g in vydaje.GroupBy(v => v.Kategorie).OrderByDescending(g => g.Sum(v => v.Castka)))
                    {
                        decimal suma = g.Sum(v => v.Castka);
                        int sloupec = celkem == 0 ? 0 : (int)(suma / celkem * 40);
                        Console.WriteLine($"{g.Key,-10} {suma.ToString("N2", Cz),12} Kč  {new string('█', sloupec)}");
                    }
                    break;

                case "3":
                    foreach (var g in vydaje.GroupBy(v => new { v.Datum.Year, v.Datum.Month }).OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month))
                        Console.WriteLine($"{g.Key.Month:00}/{g.Key.Year}  {g.Sum(v => v.Castka).ToString("N2", Cz),12} Kč  ({g.Count()} výdajů)");
                    break;

                case "4":
                    var novy = NactiVydaj();
                    if (novy != null) { vydaje.Add(novy); Console.WriteLine("Přidáno."); }
                    break;

                case "5":
                    foreach (var v in vydaje.OrderByDescending(v => v.Castka).Take(3))
                        Console.WriteLine($"  {v.Castka.ToString("N2", Cz)} Kč – {v.Popis} ({v.Datum:d. M. yyyy})");
                    break;

                case "6":
                    string json = Path.ChangeExtension(cesta, ".json");
                    var prehled = vydaje.GroupBy(v => v.Kategorie).ToDictionary(g => g.Key, g => g.Sum(v => v.Castka));
                    File.WriteAllText(json, JsonSerializer.Serialize(new { Vygenerovano = DateTime.Now, Prehled = prehled, Vydaje = vydaje },
                        new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
                    Console.WriteLine($"Uloženo: {json}");
                    break;

                case "0":
                    UlozCsv(cesta, vydaje);
                    Console.WriteLine("Uloženo.");
                    return;
            }
        }
    }

    public static List<Vydaj> NactiCsv(string cesta)
    {
        var vysledek = new List<Vydaj>();
        int cisloRadku = 1;
        foreach (var radek in File.ReadLines(cesta).Skip(1))
        {
            cisloRadku++;
            if (string.IsNullOrWhiteSpace(radek)) continue;
            var s = radek.Split(';');
            if (s.Length == 4
                && DateTime.TryParse(s[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out var datum)
                && decimal.TryParse(s[3], NumberStyles.Number, Cz, out var castka))
                vysledek.Add(new Vydaj(datum, s[1], s[2], castka));
            else
                Console.WriteLine($"⚠ Řádek {cisloRadku} je neplatný, přeskakuji: {radek}");
        }
        return vysledek;
    }

    public static void UlozCsv(string cesta, IEnumerable<Vydaj> vydaje)
    {
        var radky = new List<string> { "Datum;Kategorie;Popis;Castka" };
        radky.AddRange(vydaje.OrderBy(v => v.Datum).Select(v =>
            $"{v.Datum:yyyy-MM-dd};{v.Kategorie};{v.Popis.Replace(';', ',')};{v.Castka.ToString("0.00", Cz)}"));
        File.WriteAllLines(cesta, radky);
    }

    private static Vydaj? NactiVydaj()
    {
        Console.Write("Datum (např. 24.12.2026, prázdné = dnes): ");
        string d = Console.ReadLine() ?? "";
        DateTime datum = DateTime.Today;
        if (d.Trim().Length > 0 && !DateTime.TryParse(d, Cz, DateTimeStyles.None, out datum))
        {
            Console.WriteLine("Neplatné datum."); return null;
        }
        Console.Write("Kategorie: ");
        string kategorie = (Console.ReadLine() ?? "").Trim();
        Console.Write("Popis: ");
        string popis = (Console.ReadLine() ?? "").Trim();
        Console.Write("Částka: ");
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, Cz, out decimal castka) || castka <= 0)
        {
            Console.WriteLine("Neplatná částka."); return null;
        }
        if (kategorie.Length == 0) kategorie = "Ostatní";
        return new Vydaj(datum, kategorie, popis, castka);
    }
}
