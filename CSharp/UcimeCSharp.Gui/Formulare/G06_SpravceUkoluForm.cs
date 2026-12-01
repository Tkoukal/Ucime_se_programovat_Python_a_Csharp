using System.Text.Json;

namespace UcimeCSharp.Gui;

/// <summary>
/// GUI projekt 6 – Správce úkolů.
/// Důležitá myšlenka: DATA (List&lt;Ukol&gt;) jsou oddělená od ZOBRAZENÍ (CheckedListBox).
/// Formulář data jen zobrazuje a posílá do nich změny. Data se ukládají do JSON v AppData.
/// </summary>
public partial class G06_SpravceUkoluForm : Form
{
    public class Ukol
    {
        public string Text { get; set; } = "";
        public bool Hotovo { get; set; }
        public DateTime Vytvoreno { get; set; } = DateTime.Now;
        public DateTime? Termin { get; set; }

        public override string ToString()
        {
            string termin = Termin is DateTime t ? $"  [do {t:d. M.}]" : "";
            string pozde = Termin < DateTime.Today && !Hotovo ? "  ⚠ PO TERMÍNU" : "";
            return Text + termin + pozde;
        }
    }

    private List<Ukol> _ukoly = new();
    private bool _nacitam;   // při plnění seznamu nechceme reagovat na ItemCheck

    private static string Soubor => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "UcimeCSharp", "ukoly_gui.json");

    public G06_SpravceUkoluForm()
    {
        InitializeComponent();
    }

    // Load = formulář se právě poprvé zobrazuje. Vhodné místo na načtení dat.
    private void G06_SpravceUkoluForm_Load(object sender, EventArgs e)
    {
        try
        {
            if (File.Exists(Soubor))
                _ukoly = JsonSerializer.Deserialize<List<Ukol>>(File.ReadAllText(Soubor)) ?? new();
        }
        catch (JsonException)
        {
            MessageBox.Show(this, "Soubor s úkoly je poškozený, začínám s prázdným seznamem.", "Úkoly",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Obnov();
    }

    private void G06_SpravceUkoluForm_FormClosing(object sender, FormClosingEventArgs e) => Uloz();

    private void btnPridat_Click(object sender, EventArgs e)
    {
        string text = txtNovy.Text.Trim();
        if (text.Length == 0)
        {
            errorProvider.SetError(txtNovy, "Napiš text úkolu.");
            return;
        }
        errorProvider.SetError(txtNovy, "");
        _ukoly.Add(new Ukol { Text = text, Termin = dtpTermin.Checked ? dtpTermin.Value.Date : null });
        txtNovy.Clear();
        txtNovy.Focus();
        Obnov();
        Uloz();
    }

    private void clbUkoly_ItemCheck(object sender, ItemCheckEventArgs e)
    {
        if (_nacitam) return;
        // ItemCheck nastává PŘED změnou – nová hodnota je v e.NewValue
        _ukoly[e.Index].Hotovo = e.NewValue == CheckState.Checked;
        BeginInvoke(new Action(() => { AktualizujStav(); Uloz(); }));   // po dokončení změny
    }

    private void btnSmazat_Click(object sender, EventArgs e)
    {
        int i = clbUkoly.SelectedIndex;
        if (i < 0) return;
        if (MessageBox.Show(this, $"Smazat úkol „{_ukoly[i].Text}“?", "Smazat", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        _ukoly.RemoveAt(i);
        Obnov();
        Uloz();
    }

    private void btnUklidit_Click(object sender, EventArgs e)
    {
        int pocet = _ukoly.RemoveAll(u => u.Hotovo);
        Obnov();
        Uloz();
        lblStav.Text = $"Odstraněno {pocet} hotových úkolů.";
    }

    private void cmbRazeni_SelectedIndexChanged(object sender, EventArgs e)
    {
        _ukoly = cmbRazeni.SelectedIndex switch
        {
            1 => _ukoly.OrderBy(u => u.Termin ?? DateTime.MaxValue).ToList(),
            2 => _ukoly.OrderBy(u => u.Text, StringComparer.CurrentCultureIgnoreCase).ToList(),
            3 => _ukoly.OrderBy(u => u.Hotovo).ThenBy(u => u.Vytvoreno).ToList(),
            _ => _ukoly.OrderBy(u => u.Vytvoreno).ToList()
        };
        Obnov();
    }

    private void clbUkoly_SelectedIndexChanged(object sender, EventArgs e) =>
        btnSmazat.Enabled = clbUkoly.SelectedIndex >= 0;

    /// <summary>Překreslí seznam podle dat.</summary>
    private void Obnov()
    {
        _nacitam = true;
        clbUkoly.BeginUpdate();          // bez blikání při velkém počtu položek
        clbUkoly.Items.Clear();
        foreach (var u in _ukoly) clbUkoly.Items.Add(u, u.Hotovo);
        clbUkoly.EndUpdate();
        _nacitam = false;
        btnSmazat.Enabled = false;
        AktualizujStav();
    }

    private void AktualizujStav()
    {
        int hotovo = _ukoly.Count(u => u.Hotovo);
        lblStav.Text = $"Hotovo {hotovo} z {_ukoly.Count}";
        progress.Maximum = Math.Max(1, _ukoly.Count);
        progress.Value = hotovo;
        btnUklidit.Enabled = hotovo > 0;
    }

    private void Uloz()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Soubor)!);
            File.WriteAllText(Soubor, JsonSerializer.Serialize(_ukoly, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (IOException ex)
        {
            lblStav.Text = "Nepodařilo se uložit: " + ex.Message;
        }
    }
}
