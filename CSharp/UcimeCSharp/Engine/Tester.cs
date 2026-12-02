using System.Diagnostics;

namespace UcimeCSharp.Engine;

/// <summary>
/// Malý "testovací framework" pro kontrolu cvičení.
/// Ve skutečných projektech se používá xUnit / NUnit / MSTest - princip je stejný:
/// zavolej kód, porovnej výsledek s očekávanou hodnotou, nahlas rozdíl.
/// </summary>
public sealed class Tester
{
    public int Uspesne { get; private set; }
    public int Neuspesne { get; private set; }
    public int Nevyreseno { get; private set; }
    public int Celkem => Uspesne + Neuspesne + Nevyreseno;

    /// <summary>Když je true a běží debugger, zastaví se před každým testem (Debugger.Break).</summary>
    public bool ZastavitVDebuggeru { get; set; }
    public bool Tichy { get; set; }

    /// <summary>Když je true, Tester nic nevypisuje do konzole (používá GUI) a výsledky jen zapisuje do Zaznam.</summary>
    public bool BezKonzole { get; set; }

    /// <summary>Záznam všech kontrol: znak (✔ ✘ ○ ⏱), popis a případný detail chyby.</summary>
    public List<(char Znak, string Popis, string? Detail)> Zaznam { get; } = new();

    private const int LimitMs = 3000;

    public void Over<T>(string popis, Func<T> akce, T ocekavano)
    {
        Spust(popis, () =>
        {
            T vysledek = akce();
            if (Rovna(vysledek, ocekavano)) return null;
            return $"očekáváno {Zobraz(ocekavano)}, ale vrátilo se {Zobraz(vysledek)}";
        });
    }

    public void OverPlati(string popis, Func<bool> podminka, string coSeOcekava = "podmínka měla platit")
    {
        Spust(popis, () => podminka() ? null : coSeOcekava);
    }

    public void OverVyjimku<TVyjimka>(string popis, Action akce) where TVyjimka : Exception
    {
        Spust(popis, () =>
        {
            try
            {
                akce();
                return $"očekávala se výjimka {typeof(TVyjimka).Name}, ale žádná nenastala";
            }
            catch (TVyjimka)
            {
                return null; // správně!
            }
            catch (NotImplementedException) { throw; }
            catch (Exception ex)
            {
                return $"očekávala se výjimka {typeof(TVyjimka).Name}, ale přišla {ex.GetType().Name}: {ex.Message}";
            }
        });
    }

    /// <summary>Ověří, co kód vypíše do konzole (Console.WriteLine).</summary>
    public void OverVystup(string popis, Action akce, string ocekavanyVystup)
    {
        Spust(popis, () =>
        {
            var puvodni = Console.Out;
            var zachyceno = new StringWriter();
            Console.SetOut(zachyceno);
            try { akce(); }
            finally { Console.SetOut(puvodni); }
            string skutecny = zachyceno.ToString().Replace("\r\n", "\n").TrimEnd('\n');
            string ocekavany = ocekavanyVystup.Replace("\r\n", "\n").TrimEnd('\n');
            if (skutecny == ocekavany) return null;
            return $"výstup se liší.\n         očekáváno: {Zobraz(ocekavany)}\n         vypsáno:   {Zobraz(skutecny)}";
        });
    }

    /// <summary>Spustí jeden test v samostatném vlákně (kvůli nekonečným cyklům) a vyhodnotí ho.</summary>
    private void Spust(string popis, Func<string?> test)
    {
        string? chyba = null;
        Exception? vyjimka = null;

        var vlakno = new Thread(() =>
        {
            try
            {
                if (ZastavitVDebuggeru && Debugger.IsAttached)
                {
                    // ▼▼▼ Debugger se zastavil tady. Stiskni F11 (Step Into) pro skok do tvého kódu. ▼▼▼
                    Debugger.Break();
                }
                chyba = test();
            }
            catch (Exception ex) { vyjimka = ex; }
        }) { IsBackground = true };

        vlakno.Start();
        bool dobehlo = ZastavitVDebuggeru ? vlakno.Join(Timeout.Infinite) : vlakno.Join(LimitMs);

        if (!dobehlo)
        {
            Neuspesne++;
            Vypis('⏱', popis, ConsoleColor.Red,
                $"test běžel déle než {LimitMs / 1000} s - nemáš tam nekonečný cyklus? (zkontroluj podmínku cyklu)");
            return;
        }

        if (vyjimka is NotImplementedException)
        {
            Nevyreseno++;
            Vypis('○', popis, ConsoleColor.DarkGray, "ještě není napsáno (throw new NotImplementedException())");
        }
        else if (vyjimka != null)
        {
            Neuspesne++;
            Vypis('✘', popis, ConsoleColor.Red,
                $"spadlo na výjimce {vyjimka.GetType().Name}: {vyjimka.Message}{MistoChyby(vyjimka)}");
        }
        else if (chyba != null)
        {
            Neuspesne++;
            Vypis('✘', popis, ConsoleColor.Red, chyba);
        }
        else
        {
            Uspesne++;
            Vypis('✔', popis, ConsoleColor.Green, null);
        }
    }

    private void Vypis(char znak, string popis, ConsoleColor barva, string? detail)
    {
        Zaznam.Add((znak, popis, detail));
        if (BezKonzole) return;
        if (Tichy && barva == ConsoleColor.Green) return;
        Konzole.Pis($"  {znak} ", barva);
        Konzole.Radek(popis, barva == ConsoleColor.Green ? ConsoleColor.Gray : ConsoleColor.White);
        if (detail != null) Konzole.Radek("       " + detail, barva == ConsoleColor.DarkGray ? ConsoleColor.DarkGray : ConsoleColor.Yellow);
    }

    /// <summary>Najde v StackTrace první řádek, který vede do tvého cvičení (soubor + číslo řádku).</summary>
    private static string MistoChyby(Exception ex)
    {
        var trace = new StackTrace(ex, true);
        foreach (var frame in trace.GetFrames())
        {
            string? soubor = frame.GetFileName();
            if (soubor != null && (soubor.Contains("Cviceni") || soubor.Contains("Reseni")))
                return $"\n         ↳ v {Path.GetFileName(soubor)}, řádek {frame.GetFileLineNumber()} " +
                       $"(metoda {frame.GetMethod()?.Name}) - dej tam breakpoint (F9) a spusť znovu (F5)";
        }
        return "";
    }

    private static bool Rovna<T>(T a, T b)
    {
        if (a is null || b is null) return a is null && b is null;
        if (a is double da && b is double db) return Math.Abs(da - db) < 1e-6;
        if (a is System.Collections.IDictionary dA && b is System.Collections.IDictionary dB)
        {
            if (dA.Count != dB.Count) return false;
            foreach (var klic in dA.Keys)
                if (!dB.Contains(klic) || !Rovna(dA[klic], dB[klic])) return false;
            return true;
        }
        if (a is System.Collections.IEnumerable ea && b is System.Collections.IEnumerable eb && a is not string)
            return ea.Cast<object?>().SequenceEqual(eb.Cast<object?>(), new PorovnavacPolozek());
        return EqualityComparer<T>.Default.Equals(a, b);
    }

    private sealed class PorovnavacPolozek : IEqualityComparer<object?>
    {
        public new bool Equals(object? x, object? y) => Rovna(x, y);
        public int GetHashCode(object? obj) => 0;
    }

    public static string Zobraz(object? hodnota) => hodnota switch
    {
        null => "null",
        string s => "\"" + s.Replace("\n", "\\n") + "\"",
        char c => $"'{c}'",
        double d => d.ToString(CultureInfo.InvariantCulture),
        bool b => b ? "true" : "false",
        System.Collections.IDictionary dict =>
            "{ " + string.Join(", ", dict.Keys.Cast<object>().OrderBy(k => k.ToString()).Select(k => $"{Zobraz(k)}: {Zobraz(dict[k])}")) + " }",
        System.Collections.IEnumerable e => "[" + string.Join(", ", e.Cast<object?>().Select(Zobraz)) + "]",
        _ => hodnota.ToString() ?? ""
    };
}
