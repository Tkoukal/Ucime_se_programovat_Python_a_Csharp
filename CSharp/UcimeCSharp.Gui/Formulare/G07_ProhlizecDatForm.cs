using System.Data;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace UcimeCSharp.Gui;

/// <summary>
/// GUI projekt 7 (nejtěžší) – Prohlížeč CSV a XML.
///  - TreeView s LÍNÝM načítáním složek (podsložky se načtou až při rozbalení)
///  - DataGridView napojený přes BindingSource na DataTable (řazení kliknutím na sloupec zdarma)
///  - filtr přes BindingSource.Filter (syntaxe podobná SQL)
///  - ASYNCHRONNÍ načítání (async/await + Task.Run) – okno nezamrzne ani u velkého souboru
///  - export do CSV a XML, drag &amp; drop souboru do okna, ošetření chyb
/// </summary>
public partial class G07_ProhlizecDatForm : Form
{
    private static readonly CultureInfo Cz = CultureInfo.GetCultureInfo("cs-CZ");
    private const string Zastupce = "…";        // dočasný uzel, aby šlo složku rozbalit
    private string? _aktualniSoubor;
    private readonly BindingSource _binding = new();

    public G07_ProhlizecDatForm()
    {
        InitializeComponent();
        dgvData.DataSource = _binding;
        NaplnStrom();
    }

    // ================= Strom složek =================

    private void NaplnStrom()
    {
        treeSlozky.Nodes.Clear();
        PridejKoren("📚 Data kurzu", Path.Combine(AppContext.BaseDirectory, "Data"));
        PridejKoren("📄 Dokumenty", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
        PridejKoren("🖥 Plocha", Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
        foreach (var disk in DriveInfo.GetDrives().Where(d => d.IsReady))
            PridejKoren($"💽 {disk.Name}", disk.RootDirectory.FullName);
        if (treeSlozky.Nodes.Count > 0) treeSlozky.Nodes[0].Expand();
    }

    private void PridejKoren(string text, string cesta)
    {
        if (!Directory.Exists(cesta)) return;
        var uzel = new TreeNode(text) { Tag = cesta };
        uzel.Nodes.Add(Zastupce);
        treeSlozky.Nodes.Add(uzel);
    }

    // BeforeExpand: těsně před rozbalením načteme obsah složky.
    private void treeSlozky_BeforeExpand(object sender, TreeViewCancelEventArgs e)
    {
        var uzel = e.Node!;
        if (uzel.Nodes.Count != 1 || uzel.Nodes[0].Text != Zastupce) return;   // už načteno

        uzel.Nodes.Clear();
        string slozka = (string)uzel.Tag!;
        try
        {
            foreach (var d in new DirectoryInfo(slozka).EnumerateDirectories()
                         .Where(d => !d.Attributes.HasFlag(FileAttributes.Hidden) && !d.Attributes.HasFlag(FileAttributes.System))
                         .OrderBy(d => d.Name))
            {
                var pod = new TreeNode("📁 " + d.Name) { Tag = d.FullName };
                pod.Nodes.Add(Zastupce);
                uzel.Nodes.Add(pod);
            }
            foreach (var f in new DirectoryInfo(slozka).EnumerateFiles()
                         .Where(f => f.Extension.Equals(".csv", StringComparison.OrdinalIgnoreCase) || f.Extension.Equals(".xml", StringComparison.OrdinalIgnoreCase))
                         .OrderBy(f => f.Name))
            {
                uzel.Nodes.Add(new TreeNode((f.Extension.ToLower() == ".csv" ? "📊 " : "🧾 ") + f.Name) { Tag = f.FullName, ForeColor = Color.DarkBlue });
            }
        }
        catch (UnauthorizedAccessException)
        {
            uzel.Nodes.Add(new TreeNode("⛔ přístup odepřen") { ForeColor = Color.Gray });
        }
        catch (IOException ex)
        {
            uzel.Nodes.Add(new TreeNode("⚠ " + ex.Message) { ForeColor = Color.Gray });
        }
    }

    private async void treeSlozky_AfterSelect(object sender, TreeViewEventArgs e)
    {
        if (e.Node?.Tag is string cesta && File.Exists(cesta))
            await NactiSouborAsync(cesta);
    }

    // ================= Načítání =================

    /// <summary>
    /// async void je v pořádku JEN u obsluhy událostí. Všude jinde vracej Task.
    /// </summary>
    private async Task NactiSouborAsync(string cesta)
    {
        NastavNacitani(true, $"Načítám {Path.GetFileName(cesta)}…");
        try
        {
            // Task.Run = práce poběží na jiném vlákně, UI vlákno mezitím kreslí okno.
            DataTable tabulka = await Task.Run(() =>
                Path.GetExtension(cesta).Equals(".xml", StringComparison.OrdinalIgnoreCase)
                    ? NactiXml(cesta)
                    : NactiCsv(cesta));

            // Po await jsme zpět v UI vlákně – smíme sahat na ovládací prvky.
            _binding.DataSource = tabulka;
            _binding.RemoveFilter();
            tstFiltr.Text = "";
            dgvData.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader);
            _aktualniSoubor = cesta;
            Text = $"Prohlížeč dat – {Path.GetFileName(cesta)}";
            NastavNacitani(false, $"Načteno: {cesta}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Xml.XmlException or FormatException)
        {
            NastavNacitani(false, "Chyba při načítání.");
            MessageBox.Show(this, $"Soubor se nepodařilo načíst:\n\n{ex.Message}", "Chyba",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        AktualizujPocet();
    }

    private void NastavNacitani(bool nacitam, string zprava)
    {
        progress.Visible = nacitam;
        progress.Style = ProgressBarStyle.Marquee;
        treeSlozky.Enabled = !nacitam;
        lblStav.Text = zprava;
        UseWaitCursor = nacitam;
    }

    /// <summary>CSV → DataTable. Oddělovač (; nebo , nebo tab) se pozná z hlavičky.</summary>
    private static DataTable NactiCsv(string cesta)
    {
        var radky = File.ReadAllLines(cesta, Encoding.UTF8).Where(r => !string.IsNullOrWhiteSpace(r)).ToList();
        var tabulka = new DataTable(Path.GetFileNameWithoutExtension(cesta));
        if (radky.Count == 0) return tabulka;

        char oddelovac = new[] { ';', '\t', ',' }.OrderByDescending(c => radky[0].Count(z => z == c)).First();
        var hlavicka = radky[0].Split(oddelovac);
        var data = radky.Skip(1).Select(r => r.Split(oddelovac)).ToList();

        for (int i = 0; i < hlavicka.Length; i++)
        {
            string nazev = UnikatniNazev(tabulka, string.IsNullOrWhiteSpace(hlavicka[i]) ? $"Sloupec{i + 1}" : hlavicka[i].Trim());
            // Když jsou všechny hodnoty čísla, sloupec bude číselný → správné řazení (10 > 9).
            bool cisla = data.All(r => i >= r.Length || string.IsNullOrWhiteSpace(r[i]) || decimal.TryParse(r[i], NumberStyles.Number, Cz, out _));
            tabulka.Columns.Add(nazev, cisla && data.Count > 0 ? typeof(decimal) : typeof(string));
        }

        foreach (var hodnoty in data)
        {
            var radek = tabulka.NewRow();
            for (int i = 0; i < tabulka.Columns.Count && i < hodnoty.Length; i++)
            {
                if (tabulka.Columns[i].DataType == typeof(decimal))
                    radek[i] = decimal.TryParse(hodnoty[i], NumberStyles.Number, Cz, out var d) ? d : DBNull.Value;
                else
                    radek[i] = hodnoty[i].Trim();
            }
            tabulka.Rows.Add(radek);
        }
        return tabulka;
    }

    /// <summary>
    /// XML → DataTable. Řádky = potomci kořene, sloupce = atributy + podřízené elementy.
    /// Funguje pro "tabulková" XML jako knihovna.xml nebo kontakty.xml.
    /// </summary>
    private static DataTable NactiXml(string cesta)
    {
        var doc = XDocument.Load(cesta);
        var tabulka = new DataTable(doc.Root?.Name.LocalName ?? "data");
        var zaznamy = doc.Root?.Elements().ToList() ?? new();

        var sloupce = zaznamy
            .SelectMany(z => z.Attributes().Select(a => "@" + a.Name.LocalName)
                .Concat(z.Elements().Select(e => e.Name.LocalName)))
            .Distinct()
            .ToList();
        foreach (var s in sloupce) tabulka.Columns.Add(s);

        foreach (var z in zaznamy)
        {
            var radek = tabulka.NewRow();
            foreach (var s in sloupce)
                radek[s] = s.StartsWith('@') ? (string?)z.Attribute(s[1..]) ?? "" : (string?)z.Element(s) ?? "";
            tabulka.Rows.Add(radek);
        }
        return tabulka;
    }

    private static string UnikatniNazev(DataTable t, string nazev)
    {
        string vysledek = nazev;
        for (int i = 2; t.Columns.Contains(vysledek); i++) vysledek = $"{nazev}_{i}";
        return vysledek;
    }

    // ================= Filtr =================

    private void tstFiltr_TextChanged(object sender, EventArgs e)
    {
        if (_binding.DataSource is not DataTable tabulka) return;
        string text = tstFiltr.Text.Trim();
        if (text.Length == 0) { _binding.RemoveFilter(); AktualizujPocet(); return; }

        // Filtr ve stylu SQL: hledáme text v každém sloupci (převedeném na string).
        // Speciální znaky LIKE (* % [ ]) se escapují do hranatých závorek, apostrof se zdvojí.
        var sb = new StringBuilder();
        foreach (char c in text)
            sb.Append(c switch { '*' or '%' or '[' or ']' => $"[{c}]", '\'' => "''", _ => c.ToString() });
        string hledany = sb.ToString();
        _binding.Filter = string.Join(" OR ", tabulka.Columns.Cast<DataColumn>()
            .Select(c => $"CONVERT([{c.ColumnName.Replace("]", "\\]")}], 'System.String') LIKE '%{hledany}%'"));
        AktualizujPocet();
    }

    private void tsbVymazatFiltr_Click(object sender, EventArgs e) => tstFiltr.Text = "";

    private void AktualizujPocet()
    {
        int celkem = (_binding.DataSource as DataTable)?.Rows.Count ?? 0;
        lblPocet.Text = $"{_binding.Count} / {celkem} řádků";
    }

    // ================= Menu a toolbar =================

    private async void mnuOtevrit_Click(object sender, EventArgs e)
    {
        if (dlgOtevrit.ShowDialog(this) == DialogResult.OK)
            await NactiSouborAsync(dlgOtevrit.FileName);
    }

    private async void tsbObnovit_Click(object sender, EventArgs e)
    {
        if (_aktualniSoubor != null) await NactiSouborAsync(_aktualniSoubor);
    }

    private void mnuExportCsv_Click(object sender, EventArgs e)
    {
        if (!MamData(out var radky, out var sloupce)) return;
        dlgUlozit.Filter = "CSV (*.csv)|*.csv";
        dlgUlozit.FileName = Path.GetFileNameWithoutExtension(_aktualniSoubor ?? "export") + "_export.csv";
        if (dlgUlozit.ShowDialog(this) != DialogResult.OK) return;

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", sloupce.Select(c => c.ColumnName)));
        foreach (var r in radky)
            sb.AppendLine(string.Join(";", sloupce.Select(c => Convert.ToString(r[c], Cz)?.Replace(';', ','))));
        UlozSoubor(dlgUlozit.FileName, sb.ToString());
    }

    private void mnuExportXml_Click(object sender, EventArgs e)
    {
        if (!MamData(out var radky, out var sloupce)) return;
        dlgUlozit.Filter = "XML (*.xml)|*.xml";
        dlgUlozit.FileName = Path.GetFileNameWithoutExtension(_aktualniSoubor ?? "export") + "_export.xml";
        if (dlgUlozit.ShowDialog(this) != DialogResult.OK) return;

        var koren = new XElement("data",
            radky.Select(r => new XElement("zaznam",
                sloupce.Select(c => c.ColumnName.StartsWith('@')
                    ? (XObject)new XAttribute(BezpecnyNazev(c.ColumnName[1..]), Convert.ToString(r[c], CultureInfo.InvariantCulture) ?? "")
                    : new XElement(BezpecnyNazev(c.ColumnName), Convert.ToString(r[c], CultureInfo.InvariantCulture))))));
        UlozSoubor(dlgUlozit.FileName, new XDocument(new XDeclaration("1.0", "utf-8", null), koren).ToString());
    }

    /// <summary>XML jména nesmí obsahovat mezery a nesmí začínat číslem.</summary>
    private static string BezpecnyNazev(string nazev)
    {
        var sb = new StringBuilder();
        foreach (char c in nazev) sb.Append(char.IsLetterOrDigit(c) || c == '_' || c == '-' ? c : '_');
        if (sb.Length == 0 || !char.IsLetter(sb[0])) sb.Insert(0, '_');
        return sb.ToString();
    }

    /// <summary>Exportujeme jen to, co je vidět (po filtru a v pořadí podle řazení).</summary>
    private bool MamData(out List<DataRow> radky, out List<DataColumn> sloupce)
    {
        radky = _binding.List.Cast<DataRowView>().Select(v => v.Row).ToList();
        sloupce = (_binding.DataSource as DataTable)?.Columns.Cast<DataColumn>().ToList() ?? new();
        if (sloupce.Count > 0) return true;
        MessageBox.Show(this, "Nejdřív otevři nějaký soubor.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private void UlozSoubor(string cesta, string obsah)
    {
        try
        {
            File.WriteAllText(cesta, obsah, Encoding.UTF8);
            lblStav.Text = $"Exportováno: {cesta}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Export selhal", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void mnuKonec_Click(object sender, EventArgs e) => Close();

    // ================= Drag & drop =================

    private void G07_ProhlizecDatForm_DragEnter(object sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void G07_ProhlizecDatForm_DragDrop(object sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } soubory)
            await NactiSouborAsync(soubory[0]);
    }

    // DataError: když uživatel do číselného sloupce napíše text, místo pádu ukážeme hlášku.
    private void dgvData_DataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        lblStav.Text = $"Neplatná hodnota ve sloupci {dgvData.Columns[e.ColumnIndex].HeaderText}: {e.Exception?.Message}";
        e.ThrowException = false;
    }
}
