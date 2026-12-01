using System.Text;

namespace UcimeCSharp.Gui;

/// <summary>
/// GUI projekt 4 – Poznámkový blok.
/// Novinky: MenuStrip s klávesovými zkratkami, OpenFileDialog/SaveFileDialog/FontDialog,
/// StatusStrip, sledování neuložených změn a dotaz při zavírání (FormClosing).
/// Dialogy jsou "komponenty" – v návrháři je najdeš v šedém pruhu pod formulářem.
/// </summary>
public partial class G04_PoznamkovyBlokForm : Form
{
    private string? _cesta;           // null = nový, ještě neuložený soubor
    private bool _zmeneno;

    public G04_PoznamkovyBlokForm()
    {
        InitializeComponent();
        AktualizujTitulek();
        AktualizujStav();
    }

    // ---------- Soubor ----------

    private void mnuNovy_Click(object sender, EventArgs e)
    {
        if (!MuzuZahoditZmeny()) return;
        txtText.Clear();
        _cesta = null;
        _zmeneno = false;
        AktualizujTitulek();
    }

    private void mnuOtevrit_Click(object sender, EventArgs e)
    {
        if (!MuzuZahoditZmeny()) return;
        if (dlgOtevrit.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            txtText.Text = File.ReadAllText(dlgOtevrit.FileName, Encoding.UTF8);
            _cesta = dlgOtevrit.FileName;
            _zmeneno = false;
            AktualizujTitulek();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Soubor nejde otevřít:\n{ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void mnuUlozit_Click(object sender, EventArgs e) => Uloz(_cesta);

    private void mnuUlozitJako_Click(object sender, EventArgs e) => Uloz(null);

    /// <summary>Uloží soubor. Když cesta není známá, zeptá se dialogem. Vrací true při úspěchu.</summary>
    private bool Uloz(string? cesta)
    {
        if (cesta == null)
        {
            dlgUlozit.FileName = _cesta != null ? Path.GetFileName(_cesta) : "poznamka.txt";
            if (dlgUlozit.ShowDialog(this) != DialogResult.OK) return false;
            cesta = dlgUlozit.FileName;
        }
        try
        {
            File.WriteAllText(cesta, txtText.Text, Encoding.UTF8);
            _cesta = cesta;
            _zmeneno = false;
            AktualizujTitulek();
            lblStav.Text = $"Uloženo {DateTime.Now:HH:mm:ss}";
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Soubor nejde uložit:\n{ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private void mnuKonec_Click(object sender, EventArgs e) => Close();

    // FormClosing: můžeme zavření zrušit nastavením e.Cancel = true.
    private void G04_PoznamkovyBlokForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!MuzuZahoditZmeny()) e.Cancel = true;
    }

    /// <summary>Když jsou neuložené změny, zeptá se Ano/Ne/Zrušit.</summary>
    private bool MuzuZahoditZmeny()
    {
        if (!_zmeneno) return true;
        var odpoved = MessageBox.Show(this, "Dokument obsahuje neuložené změny. Uložit?", "Poznámkový blok",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        return odpoved switch
        {
            DialogResult.Yes => Uloz(_cesta),
            DialogResult.No => true,
            _ => false
        };
    }

    // ---------- Úpravy ----------

    private void mnuVyjmout_Click(object sender, EventArgs e) => txtText.Cut();
    private void mnuKopirovat_Click(object sender, EventArgs e) => txtText.Copy();
    private void mnuVlozit_Click(object sender, EventArgs e) => txtText.Paste();
    private void mnuVybratVse_Click(object sender, EventArgs e) => txtText.SelectAll();
    private void mnuDatum_Click(object sender, EventArgs e) => txtText.SelectedText = DateTime.Now.ToString("d. M. yyyy HH:mm");

    // ---------- Formát ----------

    private void mnuPismo_Click(object sender, EventArgs e)
    {
        dlgPismo.Font = txtText.Font;
        if (dlgPismo.ShowDialog(this) == DialogResult.OK) txtText.Font = dlgPismo.Font;
    }

    private void mnuZalamovat_Click(object sender, EventArgs e)
    {
        // CheckOnClick = true → položka menu se sama zaškrtne/odškrtne
        txtText.WordWrap = mnuZalamovat.Checked;
        txtText.ScrollBars = mnuZalamovat.Checked ? ScrollBars.Vertical : ScrollBars.Both;
    }

    private void mnuOAplikaci_Click(object sender, EventArgs e) =>
        MessageBox.Show(this, "Poznámkový blok – GUI projekt 4\nkurzu Učíme se C#.", "O aplikaci",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

    // ---------- Stav ----------

    private void txtText_TextChanged(object sender, EventArgs e)
    {
        if (!_zmeneno) { _zmeneno = true; AktualizujTitulek(); }
        AktualizujStav();
    }

    private void txtText_KeyUp(object sender, KeyEventArgs e) => AktualizujStav();
    private void txtText_MouseUp(object sender, MouseEventArgs e) => AktualizujStav();

    private void AktualizujStav()
    {
        int pozice = txtText.SelectionStart;
        int radek = txtText.GetLineFromCharIndex(pozice) + 1;
        int sloupec = pozice - txtText.GetFirstCharIndexOfCurrentLine() + 1;
        lblPozice.Text = $"Řádek {radek}, sloupec {sloupec}";
        int slov = txtText.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        lblZnaky.Text = $"{txtText.TextLength} znaků, {slov} slov";
    }

    private void AktualizujTitulek()
    {
        string nazev = _cesta != null ? Path.GetFileName(_cesta) : "Bez názvu";
        Text = $"{(_zmeneno ? "*" : "")}{nazev} – Poznámkový blok";
    }
}
