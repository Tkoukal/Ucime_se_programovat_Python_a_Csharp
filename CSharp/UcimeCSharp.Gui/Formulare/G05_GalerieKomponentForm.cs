namespace UcimeCSharp.Gui;

/// <summary>
/// GUI projekt 5 – Galerie komponent: "Jakou komponentu na co použít?"
/// Vlevo seznam, vpravo popis, ŽIVÁ ukázka a PropertyGrid (stejné okno jako Properties ve VS),
/// ve kterém můžeš měnit vlastnosti ukázky a hned vidíš výsledek.
///
/// Komponenty se tu vytvářejí Z KÓDU (ne v návrháři) – i to je potřeba umět.
/// Návrhář ostatně dělá totéž: podívej se do libovolného *.Designer.cs.
/// </summary>
public partial class G05_GalerieKomponentForm : Form
{
    private sealed record Ukazka(string Skupina, string Nazev, string KCemu, string Vlastnosti, string Udalosti, string Kod, Func<Control> Vytvor)
    {
        public override string ToString() => $"{Skupina} › {Nazev}";
    }

    private readonly List<Ukazka> _ukazky = new()
    {
        new("Text", "Label", "Popisek – zobrazuje text, který uživatel nemění.",
            "Text, Font, ForeColor, AutoSize, TextAlign", "Click (málokdy)",
            "lblInfo.Text = \"Hotovo\";",
            () => new Label { Text = "Já jsem Label", AutoSize = true, Font = new Font("Segoe UI", 12) }),
        new("Text", "TextBox", "Vstup textu od uživatele (jednořádkový i víceřádkový).",
            "Text, Multiline, ReadOnly, PasswordChar / UseSystemPasswordChar, PlaceholderText, MaxLength",
            "TextChanged, KeyDown, Leave, Validating",
            "string jmeno = txtJmeno.Text.Trim();",
            () => new TextBox { PlaceholderText = "Napiš něco…", Width = 220 }),
        new("Text", "RichTextBox", "Text s formátováním (barvy, tučné, obrázky), umí načíst .rtf. Vhodný na logy s barvami.",
            "Text, Rtf, SelectionColor, SelectionFont, ReadOnly", "TextChanged, LinkClicked",
            "rtb.SelectionColor = Color.Red; rtb.AppendText(\"Chyba\\n\");",
            () => { var r = new RichTextBox { Width = 260, Height = 80 }; r.SelectionColor = Color.Red; r.AppendText("Červený text\n"); r.SelectionColor = Color.Green; r.AppendText("Zelený text"); return r; }),
        new("Text", "MaskedTextBox", "Vstup v pevném formátu – telefon, PSČ, datum.",
            "Mask (např. \"000 000 000\"), MaskCompleted, TextMaskFormat", "MaskInputRejected",
            "if (!mtbPsc.MaskCompleted) MessageBox.Show(\"Doplň PSČ\");",
            () => new MaskedTextBox { Mask = "000 00", Width = 100 }),
        new("Tlačítka a volby", "Button", "Spustí akci. Nejčastější komponenta vůbec.",
            "Text, Enabled, Image, DialogResult; formulář: AcceptButton (Enter), CancelButton (Esc)", "Click",
            "private void btnUlozit_Click(object sender, EventArgs e) { … }",
            () => { var b = new Button { Text = "Klikni na mě", AutoSize = true }; b.Click += (s, e) => MessageBox.Show("Kliknuto!"); return b; }),
        new("Tlačítka a volby", "CheckBox", "Ano/ne volba, nezávislá na ostatních.",
            "Checked, CheckState, ThreeState", "CheckedChanged",
            "btnOdeslat.Enabled = chkSouhlas.Checked;",
            () => new CheckBox { Text = "Souhlasím s podmínkami", AutoSize = true }),
        new("Tlačítka a volby", "RadioButton", "Výběr JEDNÉ možnosti ze skupiny. Skupinu tvoří kontejner (GroupBox/Panel).",
            "Checked, Text", "CheckedChanged",
            "if (rbHotove.Checked) platba = \"hotově\";",
            () => { var g = new GroupBox { Text = "Doprava", Width = 200, Height = 90 }; g.Controls.Add(new RadioButton { Text = "Pošta", Top = 20, Left = 10, Checked = true, AutoSize = true }); g.Controls.Add(new RadioButton { Text = "Zásilkovna", Top = 45, Left = 10, AutoSize = true }); return g; }),
        new("Výběr", "ComboBox", "Rozbalovací výběr jedné položky. DropDownStyle = DropDownList zakáže psaní vlastního textu.",
            "Items, SelectedItem, SelectedIndex, DataSource, DisplayMember, DropDownStyle", "SelectedIndexChanged",
            "cmbMesto.DataSource = mesta; var m = (Mesto)cmbMesto.SelectedItem;",
            () => { var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 }; c.Items.AddRange(new object[] { "Praha", "Brno", "Ostrava" }); c.SelectedIndex = 0; return c; }),
        new("Výběr", "ListBox", "Seznam položek, výběr jedné nebo více (SelectionMode).",
            "Items, SelectedItem(s), SelectionMode, DataSource", "SelectedIndexChanged, DoubleClick",
            "lstSoubory.Items.Add(nazev);",
            () => { var l = new ListBox { Width = 180, Height = 90, SelectionMode = SelectionMode.MultiExtended }; l.Items.AddRange(new object[] { "jablko", "hruška", "švestka", "třešně" }); return l; }),
        new("Výběr", "CheckedListBox", "Seznam se zaškrtávátky – úkoly, výběr více voleb.",
            "Items, CheckedItems, CheckOnClick", "ItemCheck",
            "foreach (var x in clbUkoly.CheckedItems) …",
            () => { var c = new CheckedListBox { Width = 180, Height = 80, CheckOnClick = true }; c.Items.AddRange(new object[] { "Nakoupit", "Uklidit", "Naprogramovat" }); return c; }),
        new("Čísla a datum", "NumericUpDown", "Bezpečné zadání čísla – uživatel nenapíše písmena, hlídá rozsah.",
            "Value (decimal), Minimum, Maximum, DecimalPlaces, Increment", "ValueChanged",
            "int pocet = (int)nudPocet.Value;",
            () => new NumericUpDown { Minimum = 0, Maximum = 100, Value = 5 }),
        new("Čísla a datum", "DateTimePicker", "Výběr data / času s kalendářem.",
            "Value, Format, CustomFormat, MinDate, MaxDate, ShowCheckBox", "ValueChanged",
            "DateTime od = dtpOd.Value.Date;",
            () => new DateTimePicker { Width = 200 }),
        new("Čísla a datum", "TrackBar", "Posuvník – hlasitost, zoom, velikost.",
            "Value, Minimum, Maximum, TickFrequency", "Scroll, ValueChanged",
            "lblZoom.Text = $\"{tbZoom.Value} %\";",
            () => new TrackBar { Maximum = 100, Value = 40, Width = 200, TickFrequency = 10 }),
        new("Čísla a datum", "ProgressBar", "Ukazatel průběhu dlouhé operace.",
            "Value, Maximum, Style (Marquee = neurčitý)", "–",
            "progress.Value = hotovo * 100 / celkem;",
            () => new ProgressBar { Value = 65, Width = 200 }),
        new("Data", "DataGridView", "Tabulka dat – zobrazení, úpravy, řazení. Nejsilnější komponenta na data.",
            "DataSource, Columns, ReadOnly, AutoSizeColumnsMode, SelectionMode, AllowUserToAddRows",
            "CellValueChanged, SelectionChanged, CellDoubleClick, DataError",
            "dgv.DataSource = new BindingSource { DataSource = produkty };",
            () =>
            {
                var d = new DataGridView { Width = 330, Height = 120, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
                d.DataSource = new[] { new { Nazev = "Jablko", Cena = 4.9m }, new { Nazev = "Rohlík", Cena = 3.5m } }.ToList();
                return d;
            }),
        new("Data", "TreeView", "Stromová struktura – složky, kategorie, XML.",
            "Nodes, SelectedNode, ImageList, CheckBoxes", "AfterSelect, BeforeExpand, NodeMouseDoubleClick",
            "var uzel = tree.Nodes.Add(\"C:\\\\\"); uzel.Nodes.Add(\"Windows\");",
            () => { var t = new TreeView { Width = 200, Height = 110 }; var k = t.Nodes.Add("Knihovna"); k.Nodes.Add("Čapek").Nodes.Add("R.U.R."); k.Nodes.Add("Němcová").Nodes.Add("Babička"); t.ExpandAll(); return t; }),
        new("Data", "ListView", "Seznam s ikonami a sloupci (jako Průzkumník Windows). View = Details pro tabulku.",
            "Items, Columns, View, SmallImageList, FullRowSelect", "SelectedIndexChanged, ItemActivate, ColumnClick",
            "lv.Items.Add(new ListViewItem(new[] { soubor.Name, soubor.Length.ToString() }));",
            () => { var l = new ListView { View = View.Details, Width = 300, Height = 100, FullRowSelect = true }; l.Columns.Add("Soubor", 150); l.Columns.Add("Velikost", 100); l.Items.Add(new ListViewItem(new[] { "faktura.pdf", "120 KB" })); l.Items.Add(new ListViewItem(new[] { "foto.jpg", "2,1 MB" })); return l; }),
        new("Kontejnery", "Panel / GroupBox", "Seskupení komponent. GroupBox má rámeček s nadpisem. Panel umí AutoScroll.",
            "Controls, Dock, Padding, AutoScroll, BorderStyle", "–",
            "panel.Controls.Add(new Button());",
            () => { var g = new GroupBox { Text = "Adresa", Width = 220, Height = 80 }; g.Controls.Add(new TextBox { Left = 10, Top = 25, Width = 190, PlaceholderText = "Ulice" }); return g; }),
        new("Kontejnery", "TabControl", "Záložky – víc obrazovek v jednom okně (nastavení, karty).",
            "TabPages, SelectedTab, SelectedIndex", "SelectedIndexChanged",
            "tabControl.SelectedTab = tabNastaveni;",
            () => { var t = new TabControl { Width = 260, Height = 100 }; t.TabPages.Add("Obecné"); t.TabPages.Add("Vzhled"); t.TabPages.Add("O aplikaci"); return t; }),
        new("Kontejnery", "SplitContainer", "Dva panely s posuvnou přepážkou (strom vlevo, obsah vpravo).",
            "Orientation, SplitterDistance, Panel1, Panel2, FixedPanel", "SplitterMoved",
            "split.Panel1.Controls.Add(tree);",
            () => { var s = new SplitContainer { Width = 300, Height = 100, BorderStyle = BorderStyle.FixedSingle }; s.Panel1.Controls.Add(new Label { Text = "Panel1", Dock = DockStyle.Fill }); s.Panel2.Controls.Add(new Label { Text = "Panel2", Dock = DockStyle.Fill }); return s; }),
        new("Kontejnery", "TableLayoutPanel / FlowLayoutPanel", "Automatické rozložení do mřížky / do řádku. Okno se pak hezky přizpůsobí velikosti.",
            "ColumnCount, RowCount, ColumnStyles (%), FlowDirection, WrapContents", "–",
            "tlp.Controls.Add(btn, sloupec, radek);",
            () => { var f = new FlowLayoutPanel { Width = 300, Height = 70, BorderStyle = BorderStyle.FixedSingle }; for (int i = 1; i <= 6; i++) f.Controls.Add(new Button { Text = $"Tlačítko {i}", AutoSize = true }); return f; }),
        new("Grafika", "PictureBox", "Zobrazení obrázku (jpg, png, gif).",
            "Image, ImageLocation, SizeMode (Zoom!)", "Click, Paint",
            "pic.Image = Image.FromFile(cesta); pic.SizeMode = PictureBoxSizeMode.Zoom;",
            () => { var p = new PictureBox { Width = 120, Height = 80, BorderStyle = BorderStyle.FixedSingle, Image = SystemIcons.Information.ToBitmap(), SizeMode = PictureBoxSizeMode.CenterImage }; return p; }),
        new("Okno a menu", "MenuStrip / ContextMenuStrip / ToolStrip / StatusStrip",
            "Hlavní menu, menu na pravé tlačítko, panel nástrojů a stavový řádek. Viz projekt 4 – Poznámkový blok.",
            "Items, ShortcutKeys, Checked, CheckOnClick; u ovládacích prvků vlastnost ContextMenuStrip", "Click (na položce)",
            "mnuUlozit.ShortcutKeys = Keys.Control | Keys.S;",
            () => { var l = new Label { Text = "Klikni sem PRAVÝM tlačítkem", AutoSize = true, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(10) }; var m = new ContextMenuStrip(); m.Items.Add("Kopírovat"); m.Items.Add("Vložit"); m.Items.Add("-"); m.Items.Add("Vlastnosti"); l.ContextMenuStrip = m; return l; }),
        new("Neviditelné komponenty", "Timer", "Opakovaně spouští kód v intervalu (hodiny, animace, automatické ukládání). Běží v UI vlákně.",
            "Interval (ms), Enabled", "Tick",
            "timer.Interval = 1000; timer.Tick += (s, e) => lblCas.Text = DateTime.Now.ToLongTimeString(); timer.Start();",
            () => { var l = new Label { AutoSize = true, Font = new Font("Consolas", 20) }; var t = new System.Windows.Forms.Timer { Interval = 500 }; t.Tick += (s, e) => l.Text = DateTime.Now.ToString("HH:mm:ss"); t.Start(); l.Disposed += (s, e) => t.Dispose(); l.Text = DateTime.Now.ToString("HH:mm:ss"); return l; }),
        new("Neviditelné komponenty", "Dialogy: OpenFileDialog, SaveFileDialog, FolderBrowserDialog, ColorDialog, FontDialog",
            "Standardní okna Windows pro výběr souboru, složky, barvy a písma.",
            "FileName, Filter (\"Text|*.txt|Vše|*.*\"), InitialDirectory, SelectedPath, Color", "ShowDialog() vrací DialogResult.OK",
            "if (dlgOtevrit.ShowDialog() == DialogResult.OK) text = File.ReadAllText(dlgOtevrit.FileName);",
            () => { var b = new Button { Text = "Vyber barvu…", AutoSize = true }; b.Click += (s, e) => { using var d = new ColorDialog(); if (d.ShowDialog() == DialogResult.OK) b.BackColor = d.Color; }; return b; }),
        new("Neviditelné komponenty", "ToolTip, ErrorProvider, NotifyIcon",
            "ToolTip = bublina s nápovědou po najetí myší. ErrorProvider = červený vykřičník u špatně vyplněného pole. NotifyIcon = ikona v oznamovací oblasti (u hodin).",
            "ToolTip: SetToolTip(ovladaciPrvek, text); ErrorProvider: SetError(prvek, text)", "Validating (u políčka)",
            "errorProvider.SetError(txtEmail, txtEmail.Text.Contains('@') ? \"\" : \"Neplatný e-mail\");",
            () =>
            {
                var t = new TextBox { Width = 200, PlaceholderText = "e-mail (bez @ zčervená)" };
                var ep = new ErrorProvider();
                var tip = new ToolTip();
                tip.SetToolTip(t, "Sem napiš e-mailovou adresu");
                t.TextChanged += (s, e) => ep.SetError(t, t.Text.Length > 0 && !t.Text.Contains('@') ? "Chybí zavináč" : "");
                t.Disposed += (s, e) => { ep.Dispose(); tip.Dispose(); };
                return t;
            }),
    };

    public G05_GalerieKomponentForm()
    {
        InitializeComponent();
        foreach (var u in _ukazky) lstKomponenty.Items.Add(u);
        lstKomponenty.SelectedIndex = 0;
    }

    private void lstKomponenty_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstKomponenty.SelectedItem is not Ukazka u) return;

        lblNazev.Text = u.Nazev;
        txtPopis.Text =
            $"K ČEMU:{Environment.NewLine}{u.KCemu}{Environment.NewLine}{Environment.NewLine}" +
            $"DŮLEŽITÉ VLASTNOSTI:{Environment.NewLine}{u.Vlastnosti}{Environment.NewLine}{Environment.NewLine}" +
            $"DŮLEŽITÉ UDÁLOSTI:{Environment.NewLine}{u.Udalosti}{Environment.NewLine}{Environment.NewLine}" +
            $"PŘÍKLAD KÓDU:{Environment.NewLine}{u.Kod}";

        // Starou ukázku zahodíme (Dispose uvolní i timery a další prostředky).
        foreach (Control c in pnlUkazka.Controls.Cast<Control>().ToList()) c.Dispose();
        pnlUkazka.Controls.Clear();

        var ukazka = u.Vytvor();
        ukazka.Location = new Point(15, 15);
        pnlUkazka.Controls.Add(ukazka);
        propertyGrid.SelectedObject = ukazka;     // PropertyGrid = okno Properties z VS
    }
}
