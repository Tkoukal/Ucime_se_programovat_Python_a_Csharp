namespace UcimeCSharp.Gui;

/// <summary>
/// GUI projekt 3 – Převodník jednotek.
/// Novinky: ComboBox, NumericUpDown, okamžitý přepočet (událost ValueChanged), Anchor.
/// Zkus okno roztáhnout: komponenty s Anchor = Left, Right se roztahují s ním.
/// </summary>
public partial class G03_PrevodnikForm : Form
{
    // Každá jednotka má převod do základní jednotky a zpět (u teploty to není jen násobení!).
    private sealed record Jednotka(string Nazev, Func<double, double> DoZakladu, Func<double, double> ZeZakladu)
    {
        public override string ToString() => Nazev;
        public static Jednotka Nasobek(string nazev, double koef) => new(nazev, x => x * koef, x => x / koef);
    }

    private readonly Dictionary<string, Jednotka[]> _veliciny = new()
    {
        ["Délka"] = new[]
        {
            Jednotka.Nasobek("milimetr (mm)", 0.001), Jednotka.Nasobek("centimetr (cm)", 0.01),
            Jednotka.Nasobek("metr (m)", 1), Jednotka.Nasobek("kilometr (km)", 1000),
            Jednotka.Nasobek("palec (in)", 0.0254), Jednotka.Nasobek("stopa (ft)", 0.3048),
            Jednotka.Nasobek("míle (mi)", 1609.344)
        },
        ["Hmotnost"] = new[]
        {
            Jednotka.Nasobek("gram (g)", 0.001), Jednotka.Nasobek("kilogram (kg)", 1),
            Jednotka.Nasobek("tuna (t)", 1000), Jednotka.Nasobek("libra (lb)", 0.45359237),
            Jednotka.Nasobek("unce (oz)", 0.028349523)
        },
        ["Teplota"] = new[]
        {
            new Jednotka("Celsius (°C)", c => c, c => c),
            new Jednotka("Fahrenheit (°F)", f => (f - 32) * 5 / 9, c => c * 9 / 5 + 32),
            new Jednotka("Kelvin (K)", k => k - 273.15, c => c + 273.15)
        },
        ["Data"] = new[]
        {
            Jednotka.Nasobek("bajt (B)", 1), Jednotka.Nasobek("kilobajt (KB)", 1024),
            Jednotka.Nasobek("megabajt (MB)", 1024 * 1024), Jednotka.Nasobek("gigabajt (GB)", 1024d * 1024 * 1024),
            Jednotka.Nasobek("terabajt (TB)", 1024d * 1024 * 1024 * 1024)
        },
    };

    public G03_PrevodnikForm()
    {
        InitializeComponent();
        cmbVelicina.Items.AddRange(_veliciny.Keys.ToArray<object>());
        cmbVelicina.SelectedIndex = 0;     // vyvolá cmbVelicina_SelectedIndexChanged
    }

    private void cmbVelicina_SelectedIndexChanged(object sender, EventArgs e)
    {
        var jednotky = _veliciny[(string)cmbVelicina.SelectedItem!];
        cmbZ.Items.Clear();
        cmbNa.Items.Clear();
        cmbZ.Items.AddRange(jednotky);
        cmbNa.Items.AddRange(jednotky);
        cmbZ.SelectedIndex = 0;
        cmbNa.SelectedIndex = Math.Min(1, jednotky.Length - 1);
        // Teplota může být záporná, ostatní ne:
        nudHodnota.Minimum = (string)cmbVelicina.SelectedItem! == "Teplota" ? -273.15m : 0;
        Prepocitej();
    }

    // Jedna metoda obsluhuje ValueChanged i SelectedIndexChanged obou ComboBoxů.
    private void Zmena(object sender, EventArgs e) => Prepocitej();

    private void Prepocitej()
    {
        if (cmbZ.SelectedItem is not Jednotka z || cmbNa.SelectedItem is not Jednotka na) return;
        double hodnota = (double)nudHodnota.Value;
        double vysledek = na.ZeZakladu(z.DoZakladu(hodnota));
        lblVysledek.Text = $"{hodnota:G10} {Zkratka(z)} = {vysledek:#,0.######} {Zkratka(na)}";
    }

    private static string Zkratka(Jednotka j)
    {
        int a = j.Nazev.IndexOf('('), b = j.Nazev.IndexOf(')');
        return a >= 0 && b > a ? j.Nazev[(a + 1)..b] : j.Nazev;
    }

    private void btnProhodit_Click(object sender, EventArgs e)
    {
        (cmbZ.SelectedIndex, cmbNa.SelectedIndex) = (cmbNa.SelectedIndex, cmbZ.SelectedIndex);
    }

    private void btnKopirovat_Click(object sender, EventArgs e)
    {
        Clipboard.SetText(lblVysledek.Text);    // schránka Windows
        lblStav.Text = "Zkopírováno do schránky ✔";
    }
}
