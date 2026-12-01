namespace UcimeCSharp.Engine;

/// <summary>Jedna lekce načtená ze souboru Lekce/NN_nazev.txt.</summary>
public sealed class Lekce
{
    public int Cislo { get; init; }
    public string Nazev { get; set; } = "";
    public string Popis { get; set; } = "";
    public string Uroven { get; set; } = "";
    public List<Sekce> Sekce { get; } = new();

    public IEnumerable<Otazka> Otazky => Sekce.OfType<KvizSekce>().SelectMany(k => k.Otazky);
    public int? KontrolaCislo { get; set; }
}

public abstract class Sekce
{
    public string Nadpis { get; set; } = "";
}

/// <summary>Teorie = odstavce textu a ukázky kódu.</summary>
public sealed class TeorieSekce : Sekce
{
    public List<string> Radky { get; } = new();
    public bool JeTip { get; set; }
}

/// <summary>Ukázka kódu, kterou si můžeš krok za krokem "přehrát".</summary>
public sealed class UkazkaSekce : Sekce
{
    public List<string> Kod { get; } = new();
    public List<Krok> Kroky { get; } = new();
}

public sealed class Krok
{
    public int Radek { get; init; }
    public List<(string Nazev, string Hodnota)> Promenne { get; init; } = new();
    public string Vystup { get; init; } = "";
    public string Vysvetleni { get; init; } = "";
}

public sealed class KvizSekce : Sekce
{
    public List<Otazka> Otazky { get; } = new();
}

public sealed class Otazka
{
    public string Id { get; set; } = "";
    public List<string> Zadani { get; } = new();      // text otázky, může obsahovat ``` blok kódu
    public List<(string Text, bool Spravne)> Moznosti { get; } = new();
    public string Vysvetleni { get; set; } = "";
}

public sealed class CviceniSekce : Sekce
{
    public List<string> Radky { get; } = new();
    public string Soubor { get; set; } = "";
    public int? Kontrola { get; set; }
}
