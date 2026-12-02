using System.Text.RegularExpressions;

namespace UcimeCSharp.Engine;

/// <summary>Načte vzorové řešení praktické části ze souboru Skola/Cv14_reseni.txt a rozdělí ho na skupiny úloh.</summary>
public static class SkolniReseni
{
    private static readonly Regex Hlavicka = new(@"^\s*// ─+ (\d+)\) (.+?) ─+\s*$");

    public static Dictionary<int, List<string>> Nacti()
    {
        var vysledek = new Dictionary<int, List<string>>();
        string soubor = Path.Combine(AppContext.BaseDirectory, "Skola", "Cv14_reseni.txt");
        if (!File.Exists(soubor)) return vysledek;

        List<string>? aktualni = null;
        foreach (var radek in File.ReadAllLines(soubor, Encoding.UTF8))
        {
            var m = Hlavicka.Match(radek);
            if (m.Success)
            {
                aktualni = new List<string>();
                vysledek[int.Parse(m.Groups[1].Value)] = aktualni;
                continue;
            }
            string t = radek.Trim();
            if (aktualni == null || t == "// ▼ řešení" || t == "// ▲") continue;
            aktualni.Add(radek);
        }
        foreach (var kod in vysledek.Values)
        {
            while (kod.Count > 0 && string.IsNullOrWhiteSpace(kod[0])) kod.RemoveAt(0);
            while (kod.Count > 0 && string.IsNullOrWhiteSpace(kod[^1])) kod.RemoveAt(kod.Count - 1);
        }
        // poslední skupina by jinak nesla i závěrečnou složenou závorku třídy
        if (vysledek.Count > 0)
        {
            var posledni = vysledek[vysledek.Keys.Max()];
            if (posledni.Count > 0 && posledni[^1].Trim() == "}") posledni.RemoveAt(posledni.Count - 1);
            while (posledni.Count > 0 && string.IsNullOrWhiteSpace(posledni[^1])) posledni.RemoveAt(posledni.Count - 1);
        }
        return vysledek;
    }
}
