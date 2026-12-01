namespace UcimeCSharp.Engine;

/// <summary>
/// Načítá lekce z textových souborů. Formát je popsán v Lekce/_FORMAT.txt,
/// takže si můžeš snadno přidat vlastní lekci.
/// </summary>
public static class ParserLekci
{
    public static List<Lekce> NactiVse(string slozka)
    {
        var lekce = new List<Lekce>();
        if (!Directory.Exists(slozka)) return lekce;

        foreach (var soubor in Directory.GetFiles(slozka, "*.txt").OrderBy(f => f))
        {
            string jmeno = Path.GetFileName(soubor);
            if (jmeno.StartsWith('_')) continue;            // _FORMAT.txt apod.
            if (!int.TryParse(jmeno.Split('_')[0], out int cislo)) continue;
            try
            {
                lekce.Add(Nacti(cislo, File.ReadAllLines(soubor, Encoding.UTF8)));
            }
            catch (Exception ex)
            {
                // Chybu v jedné lekci jen ohlásíme - ostatní lekce fungují dál.
                Konzole.Chyba($"Lekci {jmeno} se nepodařilo načíst: {ex.Message}");
            }
        }
        return lekce;
    }

    public static Lekce Nacti(int cislo, string[] radky)
    {
        var lekce = new Lekce { Cislo = cislo };
        Sekce? aktualni = null;
        Otazka? otazka = null;
        bool vKodu = false;
        int citacOtazek = 0;

        foreach (var surovy in radky)
        {
            string radek = surovy.TrimEnd('\r');

            // --- uvnitř bloku ``` ---
            if (vKodu)
            {
                if (radek.Trim() == "```")
                {
                    vKodu = false;
                    if (aktualni is TeorieSekce t1) t1.Radky.Add("```");
                    else if (aktualni is CviceniSekce c1) c1.Radky.Add("```");
                    else if (otazka != null) otazka.Zadani.Add("```");
                    continue;
                }
                switch (aktualni)
                {
                    case UkazkaSekce u: u.Kod.Add(radek); break;
                    case TeorieSekce t: t.Radky.Add(radek); break;
                    case CviceniSekce c: c.Radky.Add(radek); break;
                    case KvizSekce when otazka != null: otazka.Zadani.Add(radek); break;
                }
                continue;
            }

            if (radek.Trim().StartsWith("```"))
            {
                vKodu = true;
                if (aktualni is TeorieSekce t2) t2.Radky.Add("```");
                else if (aktualni is CviceniSekce c2) c2.Radky.Add("```");
                else if (aktualni is KvizSekce && otazka != null) otazka.Zadani.Add("```");
                continue;
            }

            // --- hlavička lekce ---
            if (aktualni == null && radek.StartsWith('@'))
            {
                var (klic, hodnota) = RozdelDirektivu(radek);
                switch (klic)
                {
                    case "nazev": lekce.Nazev = hodnota; break;
                    case "popis": lekce.Popis = hodnota; break;
                    case "uroven": lekce.Uroven = hodnota; break;
                }
                continue;
            }

            // --- nová sekce ---
            if (radek.StartsWith("==="))
            {
                string hlavicka = radek.Trim('=', ' ');
                int mezera = hlavicka.IndexOf(' ');
                string typ = (mezera < 0 ? hlavicka : hlavicka[..mezera]).ToUpperInvariant();
                string nadpis = mezera < 0 ? "" : hlavicka[(mezera + 1)..].Trim();
                otazka = null;
                aktualni = typ switch
                {
                    "TEORIE" => new TeorieSekce { Nadpis = nadpis },
                    "TIP" => new TeorieSekce { Nadpis = nadpis, JeTip = true },
                    "UKAZKA" => new UkazkaSekce { Nadpis = nadpis },
                    "KVIZ" => new KvizSekce { Nadpis = nadpis },
                    "CVICENI" => new CviceniSekce { Nadpis = nadpis },
                    _ => throw new FormatException($"Neznámý typ sekce '{typ}'")
                };
                lekce.Sekce.Add(aktualni);
                continue;
            }

            switch (aktualni)
            {
                case TeorieSekce t:
                    t.Radky.Add(radek);
                    break;

                case UkazkaSekce u when radek.StartsWith('>'):
                    u.Kroky.Add(ParsujKrok(radek[1..]));
                    break;

                case KvizSekce k:
                    if (radek.StartsWith("? "))
                    {
                        citacOtazek++;
                        otazka = new Otazka { Id = $"{cislo:00}-{citacOtazek}" };
                        otazka.Zadani.Add(radek[2..]);
                        k.Otazky.Add(otazka);
                    }
                    else if (otazka != null && radek.StartsWith("+ "))
                        otazka.Moznosti.Add((radek[2..], true));
                    else if (otazka != null && radek.StartsWith("- "))
                        otazka.Moznosti.Add((radek[2..], false));
                    else if (otazka != null && radek.StartsWith("! "))
                        otazka.Vysvetleni = radek[2..];
                    else if (otazka != null && radek.Length > 0)
                        otazka.Zadani.Add(radek);
                    break;

                case CviceniSekce c:
                    if (radek.StartsWith('@'))
                    {
                        var (klic, hodnota) = RozdelDirektivu(radek);
                        if (klic == "soubor") c.Soubor = hodnota;
                        if (klic == "kontrola" && int.TryParse(hodnota, out int n))
                        {
                            c.Kontrola = n;
                            lekce.KontrolaCislo = n;
                        }
                    }
                    else c.Radky.Add(radek);
                    break;
            }
        }

        // Ořízneme prázdné řádky na konci sekcí.
        foreach (var s in lekce.Sekce)
        {
            var seznam = s switch { TeorieSekce t => t.Radky, CviceniSekce c => c.Radky, _ => null };
            while (seznam is { Count: > 0 } && string.IsNullOrWhiteSpace(seznam[^1])) seznam.RemoveAt(seznam.Count - 1);
            while (seznam is { Count: > 0 } && string.IsNullOrWhiteSpace(seznam[0])) seznam.RemoveAt(0);
        }
        return lekce;
    }

    private static (string klic, string hodnota) RozdelDirektivu(string radek)
    {
        int mezera = radek.IndexOf(' ');
        if (mezera < 0) return (radek[1..].ToLowerInvariant(), "");
        return (radek[1..mezera].ToLowerInvariant(), radek[(mezera + 1)..].Trim());
    }

    // Formát kroku:  > číslo_řádku | a=1; b=2 | výstup | vysvětlení
    private static Krok ParsujKrok(string text)
    {
        var casti = text.Split('|', 4);
        if (casti.Length < 4) throw new FormatException($"Krok musí mít 4 části oddělené '|': {text}");

        var promenne = new List<(string, string)>();
        foreach (var p in casti[1].Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            int rovna = p.IndexOf('=');
            if (rovna > 0) promenne.Add((p[..rovna].Trim(), p[(rovna + 1)..].Trim()));
        }

        return new Krok
        {
            Radek = int.Parse(casti[0].Trim()),
            Promenne = promenne,
            Vystup = casti[2].Trim().Replace("\\n", "\n"),
            Vysvetleni = casti[3].Trim()
        };
    }
}
