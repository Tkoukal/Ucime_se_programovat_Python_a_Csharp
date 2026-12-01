namespace UcimeCSharp.Gui;

/// <summary>
/// GUI projekt 2 – Kalkulačka.
/// Hlavní myšlenka: 10 číselných tlačítek má JEDNU společnou obsluhu (Cislice_Click).
/// Které tlačítko bylo stisknuto, poznáme z parametru sender.
/// (V návrháři: vyber tlačítko → Properties → ikona blesku ⚡ (Events) → Click → vybrat existující metodu.)
/// </summary>
public partial class G02_KalkulackaForm : Form
{
    private decimal? _prvniCislo;        // null = zatím nezadáno
    private string? _operace;
    private bool _novyVstup = true;      // další číslice začne nové číslo

    public G02_KalkulackaForm()
    {
        InitializeComponent();
    }

    private void Cislice_Click(object sender, EventArgs e)
    {
        var tlacitko = (Button)sender;            // sender = komponenta, která událost vyvolala
        if (_novyVstup || txtDisplej.Text == "0")
        {
            txtDisplej.Text = tlacitko.Text;
            _novyVstup = false;
        }
        else if (txtDisplej.Text.Length < 16)
        {
            txtDisplej.Text += tlacitko.Text;
        }
    }

    private void btnCarka_Click(object sender, EventArgs e)
    {
        if (_novyVstup) { txtDisplej.Text = "0"; _novyVstup = false; }
        if (!txtDisplej.Text.Contains(',')) txtDisplej.Text += ",";
    }

    private void Operace_Click(object sender, EventArgs e)
    {
        if (_prvniCislo != null && !_novyVstup) Spocitej();   // řetězení: 2 + 3 + 4
        _prvniCislo = Displej();
        _operace = ((Button)sender).Text;
        lblHistorie.Text = $"{_prvniCislo} {_operace}";
        _novyVstup = true;
    }

    private void btnRovnaSe_Click(object sender, EventArgs e)
    {
        if (_prvniCislo == null || _operace == null) return;
        lblHistorie.Text = $"{_prvniCislo} {_operace} {Displej()} =";
        Spocitej();
        _prvniCislo = null;
        _operace = null;
    }

    private void Spocitej()
    {
        decimal a = _prvniCislo ?? 0;
        decimal b = Displej();
        try
        {
            decimal vysledek = _operace switch
            {
                "+" => a + b,
                "−" => a - b,
                "×" => a * b,
                "÷" => a / b,           // decimal při dělení nulou vyhodí DivideByZeroException
                _ => b
            };
            txtDisplej.Text = vysledek.ToString("0.##########");
        }
        catch (DivideByZeroException)
        {
            MessageBox.Show("Nulou dělit nelze.", "Kalkulačka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDisplej.Text = "0";
        }
        catch (OverflowException)
        {
            MessageBox.Show("Číslo je příliš velké.", "Kalkulačka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDisplej.Text = "0";
        }
        _novyVstup = true;
    }

    private decimal Displej() =>
        decimal.TryParse(txtDisplej.Text, out var cislo) ? cislo : 0;   // čte se podle jazyka Windows (desetinná čárka)

    private void btnSmazat_Click(object sender, EventArgs e)
    {
        txtDisplej.Text = "0";
        lblHistorie.Text = "";
        _prvniCislo = null;
        _operace = null;
        _novyVstup = true;
    }

    private void btnZnamenko_Click(object sender, EventArgs e) =>
        txtDisplej.Text = (-Displej()).ToString("0.##########");

    private void btnZpet_Click(object sender, EventArgs e)
    {
        if (_novyVstup) return;
        txtDisplej.Text = txtDisplej.Text.Length > 1 ? txtDisplej.Text[..^1] : "0";
    }

    private void btnProcenta_Click(object sender, EventArgs e)
    {
        // 200 + 10 % = 220 → procento se počítá z prvního čísla
        decimal zaklad = _prvniCislo ?? 1;
        txtDisplej.Text = (zaklad * Displej() / 100).ToString("0.##########");
    }

    // KeyPreview = true → formulář dostane klávesy dřív než tlačítka. Kalkulačka tak jde ovládat klávesnicí.
    private void G02_KalkulackaForm_KeyPress(object sender, KeyPressEventArgs e)
    {
        Button? cil = e.KeyChar switch
        {
            >= '0' and <= '9' => tlpTlacitka.Controls.OfType<Button>().FirstOrDefault(b => b.Text == e.KeyChar.ToString()),
            '+' => btnPlus,
            '-' => btnMinus,
            '*' => btnKrat,
            '/' => btnDeleno,
            ',' or '.' => btnCarka,
            '\r' or '=' => btnRovnaSe,
            '\b' => btnZpet,
            (char)27 => btnSmazat,
            _ => null
        };
        if (cil != null)
        {
            cil.PerformClick();
            e.Handled = true;
        }
    }
}
