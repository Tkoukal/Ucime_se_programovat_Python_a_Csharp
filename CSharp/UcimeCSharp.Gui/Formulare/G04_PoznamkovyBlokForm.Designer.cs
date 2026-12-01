namespace UcimeCSharp.Gui
{
    partial class G04_PoznamkovyBlokForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            mnuSoubor = new ToolStripMenuItem();
            mnuNovy = new ToolStripMenuItem();
            mnuOtevrit = new ToolStripMenuItem();
            mnuUlozit = new ToolStripMenuItem();
            mnuUlozitJako = new ToolStripMenuItem();
            sep1 = new ToolStripSeparator();
            mnuKonec = new ToolStripMenuItem();
            mnuUpravy = new ToolStripMenuItem();
            mnuVyjmout = new ToolStripMenuItem();
            mnuKopirovat = new ToolStripMenuItem();
            mnuVlozit = new ToolStripMenuItem();
            sep2 = new ToolStripSeparator();
            mnuVybratVse = new ToolStripMenuItem();
            mnuDatum = new ToolStripMenuItem();
            mnuFormat = new ToolStripMenuItem();
            mnuPismo = new ToolStripMenuItem();
            mnuZalamovat = new ToolStripMenuItem();
            mnuNapoveda = new ToolStripMenuItem();
            mnuOAplikaci = new ToolStripMenuItem();
            txtText = new TextBox();
            statusStrip = new StatusStrip();
            lblPozice = new ToolStripStatusLabel();
            lblZnaky = new ToolStripStatusLabel();
            lblStav = new ToolStripStatusLabel();
            dlgOtevrit = new OpenFileDialog();
            dlgUlozit = new SaveFileDialog();
            dlgPismo = new FontDialog();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuSoubor, mnuUpravy, mnuFormat, mnuNapoveda });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(684, 24);
            menuStrip.TabIndex = 0;
            // 
            // mnuSoubor
            // 
            mnuSoubor.DropDownItems.AddRange(new ToolStripItem[] { mnuNovy, mnuOtevrit, mnuUlozit, mnuUlozitJako, sep1, mnuKonec });
            mnuSoubor.Name = "mnuSoubor";
            mnuSoubor.Size = new Size(60, 20);
            mnuSoubor.Text = "&Soubor";
            // 
            // mnuNovy
            // 
            mnuNovy.ShortcutKeys = Keys.Control | Keys.N;
            mnuNovy.Name = "mnuNovy";
            mnuNovy.Size = new Size(220, 22);
            mnuNovy.Text = "&Nový";
            mnuNovy.Click += mnuNovy_Click;
            // 
            // mnuOtevrit
            // 
            mnuOtevrit.ShortcutKeys = Keys.Control | Keys.O;
            mnuOtevrit.Name = "mnuOtevrit";
            mnuOtevrit.Size = new Size(220, 22);
            mnuOtevrit.Text = "&Otevřít…";
            mnuOtevrit.Click += mnuOtevrit_Click;
            // 
            // mnuUlozit
            // 
            mnuUlozit.ShortcutKeys = Keys.Control | Keys.S;
            mnuUlozit.Name = "mnuUlozit";
            mnuUlozit.Size = new Size(220, 22);
            mnuUlozit.Text = "&Uložit";
            mnuUlozit.Click += mnuUlozit_Click;
            // 
            // mnuUlozitJako
            // 
            mnuUlozitJako.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            mnuUlozitJako.Name = "mnuUlozitJako";
            mnuUlozitJako.Size = new Size(220, 22);
            mnuUlozitJako.Text = "Uložit &jako…";
            mnuUlozitJako.Click += mnuUlozitJako_Click;
            // 
            // sep1
            // 
            sep1.Name = "sep1";
            sep1.Size = new Size(220, 6);
            // 
            // mnuKonec
            // 
            mnuKonec.Name = "mnuKonec";
            mnuKonec.Size = new Size(220, 22);
            mnuKonec.Text = "&Konec";
            mnuKonec.Click += mnuKonec_Click;
            // 
            // mnuUpravy
            // 
            mnuUpravy.DropDownItems.AddRange(new ToolStripItem[] { mnuVyjmout, mnuKopirovat, mnuVlozit, sep2, mnuVybratVse, mnuDatum });
            mnuUpravy.Name = "mnuUpravy";
            mnuUpravy.Size = new Size(60, 20);
            mnuUpravy.Text = "Ú&pravy";
            // 
            // mnuVyjmout
            // 
            mnuVyjmout.ShortcutKeys = Keys.Control | Keys.X;
            mnuVyjmout.Name = "mnuVyjmout";
            mnuVyjmout.Size = new Size(220, 22);
            mnuVyjmout.Text = "Vyj&mout";
            mnuVyjmout.Click += mnuVyjmout_Click;
            // 
            // mnuKopirovat
            // 
            mnuKopirovat.ShortcutKeys = Keys.Control | Keys.C;
            mnuKopirovat.Name = "mnuKopirovat";
            mnuKopirovat.Size = new Size(220, 22);
            mnuKopirovat.Text = "&Kopírovat";
            mnuKopirovat.Click += mnuKopirovat_Click;
            // 
            // mnuVlozit
            // 
            mnuVlozit.ShortcutKeys = Keys.Control | Keys.V;
            mnuVlozit.Name = "mnuVlozit";
            mnuVlozit.Size = new Size(220, 22);
            mnuVlozit.Text = "&Vložit";
            mnuVlozit.Click += mnuVlozit_Click;
            // 
            // sep2
            // 
            sep2.Name = "sep2";
            sep2.Size = new Size(220, 6);
            // 
            // mnuVybratVse
            // 
            mnuVybratVse.ShortcutKeys = Keys.Control | Keys.A;
            mnuVybratVse.Name = "mnuVybratVse";
            mnuVybratVse.Size = new Size(220, 22);
            mnuVybratVse.Text = "Vybrat &vše";
            mnuVybratVse.Click += mnuVybratVse_Click;
            // 
            // mnuDatum
            // 
            mnuDatum.ShortcutKeys = Keys.F5;
            mnuDatum.Name = "mnuDatum";
            mnuDatum.Size = new Size(220, 22);
            mnuDatum.Text = "&Datum a čas";
            mnuDatum.Click += mnuDatum_Click;
            // 
            // mnuFormat
            // 
            mnuFormat.DropDownItems.AddRange(new ToolStripItem[] { mnuPismo, mnuZalamovat });
            mnuFormat.Name = "mnuFormat";
            mnuFormat.Size = new Size(60, 20);
            mnuFormat.Text = "&Formát";
            // 
            // mnuPismo
            // 
            mnuPismo.Name = "mnuPismo";
            mnuPismo.Size = new Size(220, 22);
            mnuPismo.Text = "&Písmo…";
            mnuPismo.Click += mnuPismo_Click;
            // 
            // mnuZalamovat
            // 
            mnuZalamovat.Checked = true;
            mnuZalamovat.CheckOnClick = true;
            mnuZalamovat.CheckState = CheckState.Checked;
            mnuZalamovat.Name = "mnuZalamovat";
            mnuZalamovat.Size = new Size(220, 22);
            mnuZalamovat.Text = "&Zalamovat řádky";
            mnuZalamovat.Click += mnuZalamovat_Click;
            // 
            // mnuNapoveda
            // 
            mnuNapoveda.DropDownItems.AddRange(new ToolStripItem[] { mnuOAplikaci });
            mnuNapoveda.Name = "mnuNapoveda";
            mnuNapoveda.Size = new Size(60, 20);
            mnuNapoveda.Text = "&Nápověda";
            // 
            // mnuOAplikaci
            // 
            mnuOAplikaci.Name = "mnuOAplikaci";
            mnuOAplikaci.Size = new Size(220, 22);
            mnuOAplikaci.Text = "&O aplikaci";
            mnuOAplikaci.Click += mnuOAplikaci_Click;
            // 
            // txtText
            // 
            txtText.AcceptsTab = true;
            txtText.Dock = DockStyle.Fill;
            txtText.Font = new Font("Consolas", 11F);
            txtText.HideSelection = false;
            txtText.Location = new Point(0, 24);
            txtText.MaxLength = 0;
            txtText.Multiline = true;
            txtText.Name = "txtText";
            txtText.ScrollBars = ScrollBars.Vertical;
            txtText.Size = new Size(684, 395);
            txtText.TabIndex = 1;
            txtText.TextChanged += txtText_TextChanged;
            txtText.KeyUp += txtText_KeyUp;
            txtText.MouseUp += txtText_MouseUp;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblPozice, lblZnaky, lblStav });
            statusStrip.Location = new Point(0, 419);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(684, 22);
            statusStrip.TabIndex = 2;
            // 
            // lblPozice
            // 
            lblPozice.Name = "lblPozice";
            lblPozice.Size = new Size(120, 17);
            lblPozice.Text = "Řádek 1, sloupec 1";
            // 
            // lblZnaky
            // 
            lblZnaky.Name = "lblZnaky";
            lblZnaky.Size = new Size(100, 17);
            lblZnaky.Text = "0 znaků";
            // 
            // lblStav
            // 
            lblStav.Name = "lblStav";
            lblStav.Size = new Size(449, 17);
            lblStav.Spring = true;
            lblStav.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dlgOtevrit
            // 
            dlgOtevrit.Filter = "Textové soubory (*.txt)|*.txt|CSV (*.csv)|*.csv|Všechny soubory (*.*)|*.*";
            dlgOtevrit.Title = "Otevřít soubor";
            // 
            // dlgUlozit
            // 
            dlgUlozit.DefaultExt = "txt";
            dlgUlozit.Filter = "Textové soubory (*.txt)|*.txt|Všechny soubory (*.*)|*.*";
            dlgUlozit.Title = "Uložit soubor";
            // 
            // G04_PoznamkovyBlokForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 441);
            Controls.Add(txtText);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "G04_PoznamkovyBlokForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Poznámkový blok";
            FormClosing += G04_PoznamkovyBlokForm_FormClosing;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuSoubor;
        private ToolStripMenuItem mnuNovy;
        private ToolStripMenuItem mnuOtevrit;
        private ToolStripMenuItem mnuUlozit;
        private ToolStripMenuItem mnuUlozitJako;
        private ToolStripSeparator sep1;
        private ToolStripMenuItem mnuKonec;
        private ToolStripMenuItem mnuUpravy;
        private ToolStripMenuItem mnuVyjmout;
        private ToolStripMenuItem mnuKopirovat;
        private ToolStripMenuItem mnuVlozit;
        private ToolStripSeparator sep2;
        private ToolStripMenuItem mnuVybratVse;
        private ToolStripMenuItem mnuDatum;
        private ToolStripMenuItem mnuFormat;
        private ToolStripMenuItem mnuPismo;
        private ToolStripMenuItem mnuZalamovat;
        private ToolStripMenuItem mnuNapoveda;
        private ToolStripMenuItem mnuOAplikaci;
        private TextBox txtText;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblPozice;
        private ToolStripStatusLabel lblZnaky;
        private ToolStripStatusLabel lblStav;
        private OpenFileDialog dlgOtevrit;
        private SaveFileDialog dlgUlozit;
        private FontDialog dlgPismo;
    }
}
