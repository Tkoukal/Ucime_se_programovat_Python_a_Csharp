namespace UcimeCSharp.Projekty;

/// <summary>Projekt 3 – Převodník jednotek. Procvičí: metody, parametry, návratové hodnoty, menu.</summary>
public static class P03_Prevodnik
{
    // Každý převod je samostatná malá metoda – snadno se testuje a znovu používá.
    public static double KmNaMile(double km) => km * 0.621371;
    public static double MileNaKm(double mile) => mile / 0.621371;
    public static double CelsiusNaFahrenheit(double c) => c * 9 / 5 + 32;
    public static double FahrenheitNaCelsius(double f) => (f - 32) * 5 / 9;
    public static double KgNaLibry(double kg) => kg * 2.20462;
    public static double LibryNaKg(double lb) => lb / 2.20462;

    public static void Spust()
    {
        // Seznam převodů: popis + metoda (delegát Func<double, double>)
        var prevody = new List<(string Popis, string Z, string Na, Func<double, double> Prevod)>
        {
            ("Kilometry → míle", "km", "mi", KmNaMile),
            ("Míle → kilometry", "mi", "km", MileNaKm),
            ("°C → °F", "°C", "°F", CelsiusNaFahrenheit),
            ("°F → °C", "°F", "°C", FahrenheitNaCelsius),
            ("Kilogramy → libry", "kg", "lb", KgNaLibry),
            ("Libry → kilogramy", "lb", "kg", LibryNaKg),
        };

        while (true)
        {
            Console.WriteLine("\n=== PŘEVODNÍK JEDNOTEK ===");
            for (int i = 0; i < prevody.Count; i++)
                Console.WriteLine($" {i + 1}) {prevody[i].Popis}");
            Console.WriteLine(" 0) Konec");

            int volba = (int)Katalog.NactiCislo("Volba: ");
            if (volba == 0) return;
            if (volba < 1 || volba > prevody.Count) { Console.WriteLine("Neplatná volba."); continue; }

            var p = prevody[volba - 1];
            double hodnota = Katalog.NactiCislo($"Hodnota v {p.Z}: ");
            Console.WriteLine($"  {hodnota} {p.Z} = {p.Prevod(hodnota):0.###} {p.Na}");
        }
    }
}
