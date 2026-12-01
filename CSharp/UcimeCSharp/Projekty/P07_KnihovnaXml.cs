using System.Xml.Linq;

namespace UcimeCSharp.Projekty;

/// <summary>Projekt 7 – Knihovna v XML. Procvičí: XDocument, LINQ to XML, hledání, úpravy a uložení.</summary>
public static class P07_KnihovnaXml
{
    public static void Spust()
    {
        string cesta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UcimeCSharp_knihovna.xml");
        if (!File.Exists(cesta)) File.Copy(Data.Cesta("knihovna.xml"), cesta);

        XDocument doc;
        try { doc = XDocument.Load(cesta); }
        catch (System.Xml.XmlException ex)
        {
            Console.WriteLine($"Soubor {cesta} není platné XML: {ex.Message} (řádek {ex.LineNumber})");
            return;
        }

        while (true)
        {
            var knihy = doc.Root!.Elements("kniha").ToList();
            Console.WriteLine($"\n=== KNIHOVNA ===  ({knihy.Count} knih)  {cesta}");
            Console.WriteLine(" 1) Vypsat   2) Hledat   3) Přidat   4) Smazat   5) Statistika   0) Uložit a konec");
            Console.Write("> ");
            switch ((Console.ReadLine() ?? "0").Trim())
            {
                case "1":
                    Vypis(knihy.OrderBy(k => (int)k.Attribute("rok")!));
                    break;
                case "2":
                    Console.Write("Hledaný text (název nebo autor): ");
                    string co = (Console.ReadLine() ?? "").Trim();
                    Vypis(knihy.Where(k =>
                        ((string?)k.Element("nazev") ?? "").Contains(co, StringComparison.CurrentCultureIgnoreCase) ||
                        ((string?)k.Element("autor") ?? "").Contains(co, StringComparison.CurrentCultureIgnoreCase)));
                    break;
                case "3":
                    Console.Write("Název: "); string nazev = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Autor: "); string autor = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Žánr: "); string zanr = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Rok: ");
                    if (nazev.Length == 0 || !int.TryParse(Console.ReadLine(), out int rok))
                    {
                        Console.WriteLine("Neplatný vstup."); break;
                    }
                    int noveId = knihy.Count == 0 ? 1 : knihy.Max(k => (int)k.Attribute("id")!) + 1;
                    doc.Root.Add(new XElement("kniha",
                        new XAttribute("id", noveId), new XAttribute("rok", rok),
                        new XElement("nazev", nazev), new XElement("autor", autor), new XElement("zanr", zanr)));
                    Console.WriteLine($"Přidáno s id {noveId}.");
                    break;
                case "4":
                    Console.Write("Id knihy ke smazání: ");
                    string id = (Console.ReadLine() ?? "").Trim();
                    var kniha = knihy.FirstOrDefault(k => (string?)k.Attribute("id") == id);
                    if (kniha == null) Console.WriteLine("Taková kniha není.");
                    else { kniha.Remove(); Console.WriteLine("Smazáno."); }
                    break;
                case "5":
                    foreach (var g in knihy.GroupBy(k => (string?)k.Element("autor") ?? "?").OrderByDescending(g => g.Count()))
                        Console.WriteLine($"  {g.Key,-25} {g.Count()} knih, {g.Min(k => (int)k.Attribute("rok")!)}–{g.Max(k => (int)k.Attribute("rok")!)}");
                    break;
                case "0":
                    doc.Save(cesta);
                    Console.WriteLine("Uloženo.");
                    return;
            }
        }
    }

    private static void Vypis(IEnumerable<XElement> knihy)
    {
        foreach (var k in knihy)
            Console.WriteLine($"  [{k.Attribute("id")?.Value,2}] {k.Element("nazev")?.Value,-32} {k.Element("autor")?.Value,-20} {k.Attribute("rok")?.Value}  ({k.Element("zanr")?.Value})");
    }
}
