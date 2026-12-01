namespace UcimeCSharp.Gui;

/// <summary>
/// GUI projekt 1 – Pozdrav. Nejjednodušší formulář: Label, TextBox, Button.
///
/// Jak vznikl (zkus si to sám v CvicnyForm):
///  1) Toolbox (Ctrl+Alt+X) → přetáhnout Label, TextBox, Button a druhý Label.
///  2) Každou komponentu vybrat a v okně Properties (F4) nastavit (Name) a Text.
///     Pojmenování: lbl = Label, txt = TextBox, btn = Button, chk = CheckBox…
///  3) Dvojklik na tlačítko → VS vytvořil metodu btnPozdrav_Click a napojil ji na událost Click.
/// </summary>
public partial class G01_PozdravForm : Form
{
    private int _pocetPozdravu;

    public G01_PozdravForm()
    {
        InitializeComponent();   // vytvoří komponenty podle návrháře (G01_PozdravForm.Designer.cs)
    }

    // Tuhle metodu vytvořil dvojklik na tlačítko v návrháři.
    private void btnPozdrav_Click(object sender, EventArgs e)
    {
        string jmeno = txtJmeno.Text.Trim();

        if (jmeno.Length == 0)
        {
            // Validace: upozorníme uživatele a vrátíme kurzor do políčka.
            lblVysledek.ForeColor = Color.Firebrick;
            lblVysledek.Text = "Nejdřív napiš své jméno.";
            txtJmeno.Focus();
            return;
        }

        _pocetPozdravu++;
        lblVysledek.ForeColor = Color.SeaGreen;
        lblVysledek.Text = $"Ahoj, {jmeno}! 👋  (pozdrav č. {_pocetPozdravu})";
    }

    // Událost TextChanged: tlačítko je povolené, jen když je v políčku nějaký text.
    private void txtJmeno_TextChanged(object sender, EventArgs e)
    {
        btnPozdrav.Enabled = txtJmeno.Text.Trim().Length > 0;
    }
}
