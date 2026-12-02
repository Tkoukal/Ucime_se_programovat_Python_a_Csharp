using System.Diagnostics;
using System.Text;
using UcimeCSharp.Engine;
using UcimeCSharp.Kontroly;

namespace UcimeCSharp.Gui;

/// <summary>
/// Škola v okně: testy na zápočet a zkoušku (s návratem k otázkám, vysvětlením chyb a opakováním chybných)
/// a praktická část (kontrola kódu po skupinách úloh + vzorové řešení).
/// Formulář je poskládaný v kódu (ne v návrháři), aby šel číst shora dolů jako jeden příklad.
/// Engine, otázky a kontroly sdílí s konzolovou aplikací.
/// </summary>
public sealed class SkolaForm : Form
{
    private readonly Postup _postup = Postup.Nacti();
    private readonly List<Lekce> _skola = TestovyRezim.NactiSkolu();
    private readonly List<Otazka> _vsechny;

    // ── test ──
    private SkolniTest? _test;
    private int _i;
    private bool _vyhodnoceno;
    private bool _nastavuji;                 // true = měníme RadioButtony z kódu, události ignorovat

    private readonly ListBox _seznam = new() { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font("Consolas", 10) };
    private readonly Label _hlavicka = new() { Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
    private readonly TextBox _zadani = new() { Dock = DockStyle.Top, Height = 190, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10.5f), BackColor = Color.White };
    private readonly FlowLayoutPanel _moznosti = new() { Dock = DockStyle.Top, Height = 150, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
    private readonly RichTextBox _zpetna = new() { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.WhiteSmoke, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10.5f) };
    private readonly Button _btnZpet = new() { Text = "← Zpět", Width = 90 };
    private readonly Button _btnDal = new() { Text = "Další →", Width = 90 };
    private readonly Button _btnVyhodnotit = new() { Text = "Vyhodnotit test", Width = 140 };
    private readonly Button _btnOpakovat = new() { Text = "Zopakovat jen chybné", Width = 170, Visible = false };
    private readonly Label _stav = new() { AutoSize = true, Padding = new Padding(8, 8, 0, 0) };
    private readonly List<RadioButton> _radia = new();

    // ── praktická část ──
    private readonly ListBox _skupiny = new() { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font("Segoe UI", 10.5f) };
    private readonly RichTextBox _vystup = new() { Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Consolas", 10), BackColor = Color.White };

    public SkolaForm()
    {
        _vsechny = _skola.Where(l => l.Cislo is 91 or 92).SelectMany(l => l.Otazky).ToList();

        Text = "Škola – zápočet a zkouška";
        Font = new Font("Segoe UI", 10);
        Size = new Size(1100, 760);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;

        var karty = new TabControl { Dock = DockStyle.Fill };
        karty.TabPages.Add(PostavTest());
        karty.TabPages.Add(PostavPrakticke());
        karty.TabPages.Add(PostavTahak());
        Controls.Add(karty);

        if (_vsechny.Count == 0)
            MessageBox.Show("Složka Skola s otázkami nebyla nalezena (zkontroluj, že se zkopírovala do výstupní složky).",
                "Chybí otázky", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        ObnovZobrazeni();
        ObnovSkupiny();
    }

    // ═════════════════════════ záložka TEST ═════════════════════════

    private TabPage PostavTest()
    {
        var strana = new TabPage("Test");

        // horní lišta: výběr testu
        var horni = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
        horni.Controls.Add(Tlacitko("Cvičný zápočet (20)", 170, () => Zacni(new SkolniTest("Zápočet", TestovyRezim.Vyber(Otazky(91), 20)))));
        horni.Controls.Add(Tlacitko("Zkouška (30)", 120, () => Zacni(new SkolniTest("Zkouška", TestovyRezim.Vyber(_vsechny, 30)))));
        horni.Controls.Add(Tlacitko("Procvičování (10, hned vysvětlení)", 250, () => Zacni(new SkolniTest("Procvičování", TestovyRezim.Vyber(_vsechny, 10), hned: true))));
        horni.Controls.Add(Tlacitko("Jen nepovedené", 140, () =>
        {
            var nepovedene = SkolniTest.NepovedeneZPostupu(_vsechny, _postup);
            if (nepovedene.Count == 0) { MessageBox.Show("Žádné nepovedené otázky nemáš. Zkus nejdřív nějaký test.", "Škola"); return; }
            Zacni(new SkolniTest("Nepovedené otázky", nepovedene.OrderBy(_ => Random.Shared.Next()).ToList(), hned: true));
        }));
        horni.Controls.Add(_stav);

        // levý seznam otázek (klikem se vrátíš na libovolnou otázku)
        var levy = new Panel { Dock = DockStyle.Left, Width = 230, Padding = new Padding(6) };
        levy.Controls.Add(_seznam);
        levy.Controls.Add(new Label { Text = "Otázky (klikni = přejít):", Dock = DockStyle.Top, Height = 24 });
        _seznam.SelectedIndexChanged += (_, _) =>
        {
            if (_test != null && _seznam.SelectedIndex >= 0 && _seznam.SelectedIndex != _i) { _i = _seznam.SelectedIndex; ObnovZobrazeni(); }
        };

        // dolní lišta s tlačítky
        var dolni = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(6) };
        dolni.Controls.AddRange(new Control[] { _btnZpet, _btnDal, _btnVyhodnotit, _btnOpakovat });
        _btnZpet.Click += (_, _) => { if (_test != null && _i > 0) { _i--; ObnovZobrazeni(); } };
        _btnDal.Click += (_, _) => { if (_test != null && _i < _test.Pocet - 1) { _i++; ObnovZobrazeni(); } };
        _btnVyhodnotit.Click += (_, _) => Vyhodnot();
        _btnOpakovat.Click += (_, _) => { if (_test != null) Zacni(_test.OpakovaniChybnych()); };

        // střed: zadání, možnosti, zpětná vazba
        var stred = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
        stred.Controls.Add(_zpetna);        // Fill přidáváme první, ať zabere zbytek
        stred.Controls.Add(_moznosti);
        stred.Controls.Add(_zadani);
        stred.Controls.Add(_hlavicka);

        strana.Controls.Add(stred);
        strana.Controls.Add(levy);
        strana.Controls.Add(dolni);
        strana.Controls.Add(horni);
        return strana;
    }

    private List<Otazka> Otazky(int cisloLekce) => _skola.First(l => l.Cislo == cisloLekce).Otazky.ToList();

    private static Button Tlacitko(string text, int sirka, Action akce)
    {
        var b = new Button { Text = text, Width = sirka, Height = 32 };
        b.Click += (_, _) => akce();
        return b;
    }

    private void Zacni(SkolniTest test)
    {
        if (_test != null && !_vyhodnoceno && _test.Zodpovezeno > 0 &&
            MessageBox.Show("Rozepsaný test se zahodí. Začít nový?", "Nový test", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        _test = test;
        _i = 0;
        _vyhodnoceno = false;
        ObnovZobrazeni();
    }

    private void Vyhodnot()
    {
        if (_test == null || _vyhodnoceno) return;
        int bez = _test.Pocet - _test.Zodpovezeno;
        if (bez > 0 && MessageBox.Show($"Bez odpovědi je {bez} otázek (počítají se jako chyba). Opravdu vyhodnotit?",
                "Vyhodnotit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        _vyhodnoceno = true;
        _test.ZapisDoPostupu(_postup);
        _i = _test.Chybne.Count > 0 ? _test.Polozky.IndexOf(_test.Chybne[0]) : 0;
        ObnovZobrazeni();
        string zprava = $"Správně {_test.Spravne}/{_test.Pocet} ({_test.Podil:P0}), známka {_test.Znamka}.";
        if (_test.Chybne.Count > 0) zprava += "\n\nU každé chybné otázky (označené ✘ vlevo) vidíš správnou odpověď a vysvětlení. Tlačítkem „Zopakovat jen chybné“ si je projdeš znovu.";
        MessageBox.Show(zprava, "Výsledek: " + _test.Nazev, MessageBoxButtons.OK,
            _test.Znamka <= 3 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    /// <summary>Překreslí celý test podle stavu (_test, _i, _vyhodnoceno).</summary>
    private void ObnovZobrazeni()
    {
        _nastavuji = true;
        try
        {
            _moznosti.Controls.Clear();
            _radia.Clear();
            _zpetna.Clear();

            if (_test == null)
            {
                _hlavicka.Text = "Vyber nahoře test.";
                _zadani.Text = "Cvičný zápočet = 20 otázek, výsledek až na konci.\r\nZkouška = 30 otázek.\r\nProcvičování = po každé odpovědi hned vysvětlení.\r\n\r\n" +
                               "Odpověď můžeš kdykoli změnit a vrátit se k libovolné otázce (seznam vlevo nebo tlačítko Zpět). " +
                               "Po vyhodnocení si můžeš zopakovat jen chybné otázky, klidně dokola.";
                _stav.Text = "";
                _seznam.Items.Clear();
                foreach (var b in new Control[] { _btnZpet, _btnDal, _btnVyhodnotit, _btnOpakovat }) b.Enabled = false;
                _btnOpakovat.Visible = false;
                return;
            }

            var p = _test.Polozky[_i];
            _hlavicka.Text = $"{_test.Nazev}   –   otázka {_i + 1} z {_test.Pocet}";
            _zadani.Text = ZadaniText(p.Otazka);
            _stav.Text = _vyhodnoceno
                ? $"Výsledek: {_test.Spravne}/{_test.Pocet}, známka {_test.Znamka}"
                : $"Odpovězeno {_test.Zodpovezeno}/{_test.Pocet}";

            for (int m = 0; m < p.Moznosti.Count; m++)
            {
                var r = new RadioButton
                {
                    Text = $"{(char)('A' + m)})  {p.Moznosti[m].Text.Replace("`", "")}",
                    AutoSize = false, Width = Math.Max(300, _moznosti.ClientSize.Width - 30), Height = 34,
                    Tag = m, Checked = p.Odpoved == m, Enabled = !_vyhodnoceno
                };
                r.CheckedChanged += Radio_CheckedChanged;
                _moznosti.Controls.Add(r);
                _radia.Add(r);
            }

            if (_vyhodnoceno || (_test.Hned && p.Zodpovezeno)) UkazVysvetleni(p);

            _seznam.Items.Clear();
            for (int k = 0; k < _test.Pocet; k++)
            {
                var q = _test.Polozky[k];
                string znak = _vyhodnoceno ? (q.JeSpravne ? "✔" : "✘") : (q.Zodpovezeno ? "●" : "○");
                string odp = q.Zodpovezeno ? ((char)('A' + q.Odpoved!.Value)).ToString() : "–";
                _seznam.Items.Add($"{znak} {k + 1,2}.  {odp}");
            }
            _seznam.SelectedIndex = _i;

            _btnZpet.Enabled = _i > 0;
            _btnDal.Enabled = _i < _test.Pocet - 1;
            _btnVyhodnotit.Enabled = !_vyhodnoceno;
            _btnOpakovat.Visible = _vyhodnoceno && _test.Chybne.Count > 0;
            _btnOpakovat.Enabled = true;
        }
        finally { _nastavuji = false; }
    }

    private void Radio_CheckedChanged(object? sender, EventArgs e)
    {
        if (_nastavuji || _test == null || _vyhodnoceno || sender is not RadioButton { Checked: true } r) return;
        _test.Polozky[_i].Odpoved = (int)r.Tag!;
        ObnovZobrazeni();                    // aktualizuje seznam, počítadlo a případné vysvětlení
    }

    private void UkazVysvetleni(SkolniTest.Polozka p)
    {
        Pis(p.JeSpravne ? "✔ Správně!\n\n" : $"✘ Špatně. Správná odpověď je {(char)('A' + p.Moznosti.FindIndex(m => m.Spravne))}) {p.SpravnaMoznost.Text.Replace("`", "")}\n\n",
            p.JeSpravne ? Color.DarkGreen : Color.Firebrick, true);
        if (!p.Zodpovezeno) _zpetna.Text = "Bez odpovědi.\n\nSprávná odpověď: " + p.SpravnaMoznost.Text.Replace("`", "") + "\n\n";
        Pis("Proč: " + p.Otazka.Vysvetleni.Replace("`", ""), Color.Black, false);
    }

    private void Pis(string text, Color barva, bool tucne)
    {
        _zpetna.SelectionStart = _zpetna.TextLength;
        _zpetna.SelectionColor = barva;
        _zpetna.SelectionFont = new Font(_zpetna.Font, tucne ? FontStyle.Bold : FontStyle.Regular);
        _zpetna.AppendText(text);
    }

    private static string ZadaniText(Otazka o)
    {
        // v zadání je text a bloky kódu v ```; značky ``` v okně nepotřebujeme
        var sb = new StringBuilder();
        foreach (var r in o.Zadani)
        {
            if (r == "```") { sb.AppendLine(); continue; }
            sb.AppendLine(r.Replace("`", "").Replace("**", ""));
        }
        return sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n").Trim();
    }

    // ═════════════════════════ záložka PRAKTICKÁ ČÁST ═════════════════════════

    private TabPage PostavPrakticke()
    {
        var strana = new TabPage("Praktická část");

        var info = new Label
        {
            Dock = DockStyle.Top, Height = 52, Padding = new Padding(8, 6, 8, 0),
            Text = "Piš kód do souboru Cviceni/Cv14_Skola.cs. Kontrola testuje PŘELOŽENÝ kód: po úpravě ulož soubor a spusť aplikaci znovu (F5). " +
                   "Skupinu můžeš kontrolovat kolikrát chceš."
        };

        var levy = new Panel { Dock = DockStyle.Left, Width = 330, Padding = new Padding(6) };
        levy.Controls.Add(_skupiny);
        levy.Controls.Add(new Label { Text = "Skupiny úloh:", Dock = DockStyle.Top, Height = 24 });

        var tlacitka = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
        tlacitka.Controls.Add(Tlacitko("Zkontrolovat vybranou", 170, () => Zkontroluj(VybranaSkupina())));
        tlacitka.Controls.Add(Tlacitko("Jen nehotové", 120, () => ZkontrolujVic(nehotove: true)));
        tlacitka.Controls.Add(Tlacitko("Všechno", 90, () => ZkontrolujVic(nehotove: false)));
        tlacitka.Controls.Add(Tlacitko("Vzorové řešení + vysvětlení", 210, UkazReseni));
        tlacitka.Controls.Add(Tlacitko("Otevřít Cv14_Skola.cs", 180, OtevriSoubor));

        var stred = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
        stred.Controls.Add(_vystup);
        stred.Controls.Add(tlacitka);

        strana.Controls.Add(stred);
        strana.Controls.Add(levy);
        strana.Controls.Add(info);
        _skupiny.DoubleClick += (_, _) => Zkontroluj(VybranaSkupina());
        _skupiny.SelectedIndexChanged += (_, _) =>
        {
            // po výběru skupiny hned ukáže, co se v ní procvičuje
            if (VybranaSkupina() is int n) { _vystup.Clear(); Vypis(Kontrola14.Skupiny.First(s => s.Cislo == n).Vysvetleni, Color.DimGray); }
        };
        return strana;
    }

    private int? VybranaSkupina() => _skupiny.SelectedIndex >= 0 ? Kontrola14.Skupiny[_skupiny.SelectedIndex].Cislo : null;

    private void ObnovSkupiny()
    {
        int vybrano = _skupiny.SelectedIndex;
        _skupiny.Items.Clear();
        foreach (var (cislo, nazev, _) in Kontrola14.Skupiny)
            _skupiny.Items.Add($"{(_postup.SkolaHotoveSkupiny.Contains(cislo) ? "✔" : "○")}  {cislo}) {nazev}");
        if (_skupiny.Items.Count > 0) _skupiny.SelectedIndex = Math.Max(0, vybrano);
    }

    private void Vypis(string text, Color barva, bool tucne = false)
    {
        _vystup.SelectionStart = _vystup.TextLength;
        _vystup.SelectionColor = barva;
        _vystup.SelectionFont = new Font(_vystup.Font, tucne ? FontStyle.Bold : FontStyle.Regular);
        _vystup.AppendText(text + Environment.NewLine);
    }

    private void Zkontroluj(int? skupina, bool vymazat = true)
    {
        if (skupina == null) return;
        var (cislo, nazev, vysvetleni) = Kontrola14.Skupiny.First(s => s.Cislo == skupina);
        if (vymazat) _vystup.Clear();
        Vypis($"═══ {cislo}) {nazev} ═══", Color.DarkBlue, true);

        Tester tester;
        Cursor = Cursors.WaitCursor;
        try { tester = TestovyRezim.SpustSkupinu(cislo, _postup, bezKonzole: true); }
        finally { Cursor = Cursors.Default; }

        foreach (var (znak, popis, detail) in tester.Zaznam)
        {
            Vypis($"  {znak} {popis}", znak == '✔' ? Color.DarkGreen : znak == '○' ? Color.Gray : Color.Firebrick);
            if (detail != null) Vypis("        " + detail, znak == '○' ? Color.Gray : Color.DarkOrange);
        }
        Vypis($"\n  Splněno {tester.Uspesne}/{tester.Celkem}", Color.Black, true);
        if (tester.Uspesne == tester.Celkem) Vypis("  ✔ Skupina je hotová! 🎉", Color.DarkGreen, true);
        else
        {
            Vypis("\n  💡 Nápověda: " + vysvetleni, Color.DarkSlateBlue);
            Vypis("  (Vzorové řešení: tlačítko „Vzorové řešení + vysvětlení“.)", Color.Gray);
        }
        Vypis("", Color.Black);
        ObnovSkupiny();
        _skupiny.SelectedIndex = Kontrola14.Skupiny.ToList().FindIndex(s => s.Cislo == cislo);
    }

    private void ZkontrolujVic(bool nehotove)
    {
        _vystup.Clear();
        foreach (var s in Kontrola14.Skupiny)
            if (!nehotove || !_postup.SkolaHotoveSkupiny.Contains(s.Cislo)) Zkontroluj(s.Cislo, vymazat: false);
    }

    private void UkazReseni()
    {
        if (VybranaSkupina() is not int n) return;
        var skupina = Kontrola14.Skupiny.First(s => s.Cislo == n);
        var reseni = SkolniReseni.Nacti();
        _vystup.Clear();
        Vypis($"Vzorové řešení: {skupina.Nazev}", Color.DarkGreen, true);
        Vypis("", Color.Black);
        Vypis("📘 " + skupina.Vysvetleni, Color.DarkSlateBlue);
        Vypis("", Color.Black);
        if (reseni.TryGetValue(n, out var kod))
            foreach (var r in kod) Vypis(r, r.TrimStart().StartsWith("//") ? Color.DarkGreen : Color.Black);
        else Vypis("(soubor se vzorovým řešením se nenašel)", Color.Firebrick);
    }

    private void OtevriSoubor()
    {
        // projdeme složky směrem nahoru od spuštěné aplikace a hledáme zdrojový soubor
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            string cesta = Path.Combine(dir.FullName, "UcimeCSharp", "Cviceni", "Cv14_Skola.cs");
            if (File.Exists(cesta))
            {
                try { Process.Start(new ProcessStartInfo(cesta) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show(ex.Message + "\n\nOtevři soubor ručně:\n" + cesta, "Soubor se nepodařilo otevřít"); }
                return;
            }
            dir = dir.Parent;
        }
        MessageBox.Show("Soubor nenalezen. Otevři ve Visual Studiu: UcimeCSharp → Cviceni → Cv14_Skola.cs.", "Škola");
    }

    // ═════════════════════════ záložka TAHÁK ═════════════════════════

    private TabPage PostavTahak()
    {
        var strana = new TabPage("Tahák");
        var vyber = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
        var text = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Segoe UI", 10.5f), BackColor = Color.White };
        foreach (var l in _skola.Where(l => l.Cislo is 91 or 92)) vyber.Items.Add(l);
        vyber.DisplayMember = nameof(Lekce.Nazev);
        vyber.SelectedIndexChanged += (_, _) =>
        {
            text.Clear();
            if (vyber.SelectedItem is not Lekce l) return;
            foreach (var s in l.Sekce.OfType<TeorieSekce>())
            {
                text.SelectionFont = new Font("Segoe UI", 13, FontStyle.Bold);
                text.AppendText("\n" + s.Nadpis + "\n");
                text.SelectionFont = new Font("Segoe UI", 10.5f);
                foreach (var r in s.Radky)
                    text.AppendText(r.Replace("`", "").Replace("**", "").TrimStart('#', ' ') + "\n");
            }
        };
        strana.Controls.Add(text);
        strana.Controls.Add(vyber);
        if (vyber.Items.Count > 0) vyber.SelectedIndex = 0;
        return strana;
    }
}
