namespace UcimeCSharp.Gui;

/// <summary>
/// Rozcestník GUI projektů. Projekty jsou seřazené od nejlehčího po nejtěžší.
/// Vzhled formuláře je v HlavniForm.Designer.cs (upravuj ho v návrháři), logika je tady.
/// </summary>
public partial class HlavniForm : Form
{
    private sealed record GuiProjekt(string Nazev, int Obtiznost, string Popis, Func<Form> Vytvor)
    {
        // ListBox zobrazuje to, co vrací ToString()
        public override string ToString() => Obtiznost == 0 ? $"🎓  {Nazev}" : $"{new string('★', Obtiznost)}{new string('☆', 5 - Obtiznost)}  {Nazev}";
    }

    private readonly List<GuiProjekt> _projekty = new()
    {
        new("Škola – zápočet a zkouška", 0,
            "Test na zápočet a zkoušku s návratem k otázkám, vysvětlením chyb a opakováním toho, co se nepovedlo. " +
            "Dále praktická část: kontrola kódu po skupinách úloh a vzorové řešení.\r\n\r\n" +
            "Otázky, postup i výsledky jsou společné s konzolovou aplikací.",
            () => new SkolaForm()),
        new("Pozdrav – první formulář", 1,
            "Label, TextBox, Button a událost Click.\r\n\r\n" +
            "Co se naučíš: přetáhnout komponentu z Toolboxu, nastavit vlastnosti v okně Properties (F4), " +
            "dvojklikem na tlačítko vytvořit obsluhu události a z kódu měnit Text.",
            () => new G01_PozdravForm()),
        new("Kalkulačka", 1,
            "Víc tlačítek s jednou společnou obsluhou události, převod textu na číslo, ošetření chyb.\r\n\r\n" +
            "Co se naučíš: parametr sender, TryParse ve formuláři, MessageBox, AcceptButton (Enter).",
            () => new G02_KalkulackaForm()),
        new("Převodník jednotek", 2,
            "ComboBox, NumericUpDown, okamžitý přepočet při změně hodnoty.\r\n\r\n" +
            "Co se naučíš: události SelectedIndexChanged / ValueChanged, Anchor (roztahování okna), GroupBox.",
            () => new G03_PrevodnikForm()),
        new("Poznámkový blok", 3,
            "MenuStrip, víceřádkový TextBox, otevření a uložení souboru, dotaz na neuložené změny.\r\n\r\n" +
            "Co se naučíš: OpenFileDialog, SaveFileDialog, FontDialog, StatusStrip, klávesové zkratky, FormClosing.",
            () => new G04_PoznamkovyBlokForm()),
        new("Galerie komponent", 3,
            "Přehled nejpoužívanějších komponent: k čemu slouží, živá ukázka a PropertyGrid, ve kterém si můžeš měnit jejich vlastnosti.\r\n\r\n" +
            "Co se naučíš: jakou komponentu na co použít; vytváření ovládacích prvků z kódu.",
            () => new G05_GalerieKomponentForm()),
        new("Správce úkolů", 4,
            "CheckedListBox, ukládání do JSON v AppData, povolování/zakazování tlačítek podle stavu.\r\n\r\n" +
            "Co se naučíš: oddělit data (List<Ukol>) od zobrazení, Load/FormClosing, validace vstupu.",
            () => new G06_SpravceUkoluForm()),
        new("Prohlížeč CSV a XML", 5,
            "Pokročilé GUI: strom složek, tabulka DataGridView, filtr, řazení, asynchronní načítání, export.\r\n\r\n" +
            "Co se naučíš: TreeView s líným načítáním, DataGridView + BindingSource + DataTable, async/await v GUI, " +
            "SplitContainer, ToolStrip, ošetření chyb při čtení souborů.",
            () => new G07_ProhlizecDatForm()),
        new("Tvoje cvičení", 1,
            "Prázdný formulář pro tebe. Otevři CvicnyForm.cs v návrháři a postupuj podle zadání v lekci 14.",
            () => new CvicnyForm()),
    };

    public HlavniForm()
    {
        InitializeComponent();
        foreach (var p in _projekty) lstProjekty.Items.Add(p);
        lstProjekty.SelectedIndex = 0;
    }

    private void lstProjekty_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstProjekty.SelectedItem is GuiProjekt p)
            txtPopis.Text = p.Popis;
    }

    private void btnOtevrit_Click(object sender, EventArgs e)
    {
        if (lstProjekty.SelectedItem is not GuiProjekt p) return;
        // Show() = nemodální okno (můžeš přepínat), ShowDialog() = modální (blokuje rodiče).
        var okno = p.Vytvor();
        okno.Show(this);
    }

    private void lstProjekty_DoubleClick(object sender, EventArgs e) => btnOtevrit_Click(sender, e);

    private void btnKonec_Click(object sender, EventArgs e) => Close();
}
