using System.Text.Json;

namespace UcimeCSharp.Engine;

/// <summary>
/// Ukládá tvůj postup do JSON souboru v %APPDATA%\UcimeCSharp\postup.json.
/// (Mimochodem ukázka: Environment.GetFolderPath + System.Text.Json.)
/// </summary>
public sealed class Postup
{
    public HashSet<int> ProctenaTeorie { get; set; } = new();
    public HashSet<int> DokonceneLekce { get; set; } = new();
    public int PosledniLekce { get; set; } = 1;
    public Dictionary<string, StavOtazky> Otazky { get; set; } = new();
    public Dictionary<int, StavCviceni> Cviceni { get; set; } = new();
    public List<DateTime> DnyUceni { get; set; } = new();
    public List<TestovyRezim.Vysledek> VysledkyTestu { get; set; } = new();
    /// <summary>Skupiny úloh praktické části (Škola), které už prošly všemi kontrolami.</summary>
    public HashSet<int> SkolaHotoveSkupiny { get; set; } = new();

    public static string Cesta
    {
        get
        {
            string slozka = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "UcimeCSharp");
            Directory.CreateDirectory(slozka);
            return Path.Combine(slozka, "postup.json");
        }
    }

    private static readonly JsonSerializerOptions Moznosti = new() { WriteIndented = true };

    public static Postup Nacti()
    {
        try
        {
            if (File.Exists(Cesta))
                return JsonSerializer.Deserialize<Postup>(File.ReadAllText(Cesta)) ?? new Postup();
        }
        catch (JsonException)
        {
            // Poškozený soubor: nezačneme padat, jen začneme znovu.
            Konzole.Chyba("Soubor s postupem byl poškozený, začínám s čistým postupem.");
        }
        return new Postup();
    }

    public void Uloz()
    {
        var dnes = DateTime.Today;
        if (!DnyUceni.Contains(dnes)) DnyUceni.Add(dnes);
        File.WriteAllText(Cesta, JsonSerializer.Serialize(this, Moznosti));
    }

    /// <summary>Kolik dní v řadě se učíš (včetně dneška nebo včerejška).</summary>
    public int SerieDni()
    {
        var dny = DnyUceni.Select(d => d.Date).ToHashSet();
        var den = DateTime.Today;
        if (!dny.Contains(den)) den = den.AddDays(-1);
        int serie = 0;
        while (dny.Contains(den)) { serie++; den = den.AddDays(-1); }
        return serie;
    }

    public StavOtazky Otazka(string id)
    {
        if (!Otazky.TryGetValue(id, out var stav))
        {
            stav = new StavOtazky();
            Otazky[id] = stav;
        }
        return stav;
    }
}

/// <summary>
/// Stav otázky pro opakování metodou "Leitnerových krabiček":
/// správná odpověď posune otázku do vyšší krabičky (opakuje se později),
/// špatná ji vrátí do krabičky 0 (opakuje se hned).
/// </summary>
public sealed class StavOtazky
{
    public int Krabicka { get; set; }
    public int Spravne { get; set; }
    public int Spatne { get; set; }
    public DateTime? Naposledy { get; set; }

    private static readonly int[] IntervalDni = { 0, 1, 3, 7, 14, 30 };

    public bool JeKopakovani()
    {
        if (Naposledy == null) return true;
        int interval = IntervalDni[Math.Min(Krabicka, IntervalDni.Length - 1)];
        return Naposledy.Value.Date.AddDays(interval) <= DateTime.Today;
    }

    public void Zaznamenej(bool spravne)
    {
        Naposledy = DateTime.Now;
        if (spravne) { Spravne++; Krabicka = Math.Min(Krabicka + 1, IntervalDni.Length - 1); }
        else { Spatne++; Krabicka = 0; }
    }
}

public sealed class StavCviceni
{
    public int Splneno { get; set; }
    public int Celkem { get; set; }
    public DateTime Naposledy { get; set; }
    public bool Hotovo => Celkem > 0 && Splneno == Celkem;
}
