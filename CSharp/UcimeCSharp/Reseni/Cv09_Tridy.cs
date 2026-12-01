namespace UcimeCSharp.Reseni;

/// <summary>
/// Cvičení 9 – Třídy a objekty. Třídy jsou tu "vnořené" do Cv09, aby se nepletly s jinými.
/// Ve skutečném projektu by každá třída měla svůj soubor (Ucet.cs, Obdelnik.cs…).
/// </summary>
public static class Cv09
{
    /// <summary>Bankovní účet.</summary>
    public class Ucet
    {
        /// <summary>Jméno majitele – jen ke čtení.</summary>
        public string Majitel { get; }

        /// <summary>Zůstatek – zvenku jen čtení, měnit ho smí jen metody Vloz/Vyber.</summary>
        public decimal Zustatek { get; private set; }

        /// <summary>Historie pohybů, např. "+100", "-30".</summary>
        public List<string> Historie { get; } = new();

        /// <summary>Konstruktor: nastav majitele. Prázdné jméno → ArgumentException.</summary>
        public Ucet(string majitel)
        {
            // ▼ řešení
            if (string.IsNullOrWhiteSpace(majitel))
                throw new ArgumentException("Majitel musí mít jméno.", nameof(majitel));
            Majitel = majitel;
            // ▲
        }

        /// <summary>Vlož částku. Částka ≤ 0 → ArgumentException. Do historie přidej "+částka".</summary>
        public void Vloz(decimal castka)
        {
            // ▼ řešení
            if (castka <= 0) throw new ArgumentException("Vkládat lze jen kladnou částku.");
            Zustatek += castka;
            Historie.Add("+" + castka);
            // ▲
        }

        /// <summary>
        /// Vyber částku. Částka ≤ 0 → ArgumentException.
        /// Nedostatek peněz → InvalidOperationException. Do historie přidej "-částka".
        /// </summary>
        public void Vyber(decimal castka)
        {
            // ▼ řešení
            if (castka <= 0) throw new ArgumentException("Vybírat lze jen kladnou částku.");
            if (castka > Zustatek) throw new InvalidOperationException("Nedostatek peněz na účtu.");
            Zustatek -= castka;
            Historie.Add("-" + castka);
            // ▲
        }

        /// <summary>Text ve tvaru "Jan: 100 Kč".</summary>
        public override string ToString()
        {
            // ▼ řešení
            return $"{Majitel}: {Zustatek} Kč";
            // ▲
        }
    }

    /// <summary>Tvar – základní (abstraktní) třída. Potomci musí umět spočítat obsah.</summary>
    public abstract class Tvar
    {
        public abstract double Obsah();
        public virtual string Popis() => $"{GetType().Name} s obsahem {Obsah():0.##}";
    }

    /// <summary>Obdélník dědí z Tvar.</summary>
    public class Obdelnik : Tvar
    {
        public double Sirka { get; }
        public double Vyska { get; }

        public Obdelnik(double sirka, double vyska)
        {
            // ▼ řešení
            Sirka = sirka;
            Vyska = vyska;
            // ▲
        }

        /// <summary>Je to čtverec? (šířka == výška)</summary>
        public bool JeCtverec
        {
            get
            {
                // ▼ řešení
                return Sirka == Vyska;
                // ▲
            }
        }

        public override double Obsah()
        {
            // ▼ řešení
            return Sirka * Vyska;
            // ▲
        }

        public double Obvod()
        {
            // ▼ řešení
            return 2 * (Sirka + Vyska);
            // ▲
        }
    }

    /// <summary>Kruh dědí z Tvar.</summary>
    public class Kruh : Tvar
    {
        public double Polomer { get; }

        public Kruh(double polomer)
        {
            // ▼ řešení
            Polomer = polomer;
            // ▲
        }

        public override double Obsah()
        {
            // ▼ řešení
            return Math.PI * Polomer * Polomer;
            // ▲
        }
    }

    /// <summary>Sečti obsahy všech tvarů (polymorfismus: každý tvar ví, jak spočítat svůj obsah).</summary>
    public static double CelkovyObsah(List<Tvar> tvary)
    {
        // ▼ řešení
        double soucet = 0;
        foreach (var t in tvary) soucet += t.Obsah();
        return soucet;
        // ▲
    }
}
