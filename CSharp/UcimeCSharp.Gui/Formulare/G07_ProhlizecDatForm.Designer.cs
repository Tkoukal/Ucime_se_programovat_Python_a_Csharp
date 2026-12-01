namespace UcimeCSharp.Gui
{
    partial class G07_ProhlizecDatForm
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
            mnuOtevrit = new ToolStripMenuItem();
            mnuExportCsv = new ToolStripMenuItem();
            mnuExportXml = new ToolStripMenuItem();
            sep1 = new ToolStripSeparator();
            mnuKonec = new ToolStripMenuItem();
            toolStrip = new ToolStrip();
            tsbOtevrit = new ToolStripButton();
            tsbObnovit = new ToolStripButton();
            sep2 = new ToolStripSeparator();
            tslFiltr = new ToolStripLabel();
            tstFiltr = new ToolStripTextBox();
            tsbVymazatFiltr = new ToolStripButton();
            splitContainer = new SplitContainer();
            treeSlozky = new TreeView();
            dgvData = new DataGridView();
            statusStrip = new StatusStrip();
            lblStav = new ToolStripStatusLabel();
            progress = new ToolStripProgressBar();
            lblPocet = new ToolStripStatusLabel();
            dlgOtevrit = new OpenFileDialog();
            dlgUlozit = new SaveFileDialog();
            menuStrip.SuspendLayout();
            toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuSoubor });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1000, 24);
            menuStrip.TabIndex = 0;
            // 
            // mnuSoubor
            // 
            mnuSoubor.DropDownItems.AddRange(new ToolStripItem[] { mnuOtevrit, mnuExportCsv, mnuExportXml, sep1, mnuKonec });
            mnuSoubor.Name = "mnuSoubor";
            mnuSoubor.Size = new Size(57, 20);
            mnuSoubor.Text = "&Soubor";
            // 
            // mnuOtevrit
            // 
            mnuOtevrit.Name = "mnuOtevrit";
            mnuOtevrit.ShortcutKeys = Keys.Control | Keys.O;
            mnuOtevrit.Size = new Size(230, 22);
            mnuOtevrit.Text = "&Otevřít soubor…";
            mnuOtevrit.Click += mnuOtevrit_Click;
            // 
            // mnuExportCsv
            // 
            mnuExportCsv.Name = "mnuExportCsv";
            mnuExportCsv.Size = new Size(230, 22);
            mnuExportCsv.Text = "Exportovat jako &CSV…";
            mnuExportCsv.Click += mnuExportCsv_Click;
            // 
            // mnuExportXml
            // 
            mnuExportXml.Name = "mnuExportXml";
            mnuExportXml.Size = new Size(230, 22);
            mnuExportXml.Text = "Exportovat jako &XML…";
            mnuExportXml.Click += mnuExportXml_Click;
            // 
            // sep1
            // 
            sep1.Name = "sep1";
            sep1.Size = new Size(227, 6);
            // 
            // mnuKonec
            // 
            mnuKonec.Name = "mnuKonec";
            mnuKonec.Size = new Size(230, 22);
            mnuKonec.Text = "&Konec";
            mnuKonec.Click += mnuKonec_Click;
            // 
            // toolStrip
            // 
            toolStrip.Items.AddRange(new ToolStripItem[] { tsbOtevrit, tsbObnovit, sep2, tslFiltr, tstFiltr, tsbVymazatFiltr });
            toolStrip.Location = new Point(0, 24);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(1000, 25);
            toolStrip.TabIndex = 1;
            // 
            // tsbOtevrit
            // 
            tsbOtevrit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbOtevrit.Name = "tsbOtevrit";
            tsbOtevrit.Size = new Size(60, 22);
            tsbOtevrit.Text = "📂 Otevřít";
            tsbOtevrit.ToolTipText = "Otevřít soubor (Ctrl+O)";
            tsbOtevrit.Click += mnuOtevrit_Click;
            // 
            // tsbObnovit
            // 
            tsbObnovit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbObnovit.Name = "tsbObnovit";
            tsbObnovit.Size = new Size(65, 22);
            tsbObnovit.Text = "🔄 Obnovit";
            tsbObnovit.ToolTipText = "Znovu načíst aktuální soubor";
            tsbObnovit.Click += tsbObnovit_Click;
            // 
            // sep2
            // 
            sep2.Name = "sep2";
            sep2.Size = new Size(6, 25);
            // 
            // tslFiltr
            // 
            tslFiltr.Name = "tslFiltr";
            tslFiltr.Size = new Size(36, 22);
            tslFiltr.Text = "Filtr:";
            // 
            // tstFiltr
            // 
            tstFiltr.Name = "tstFiltr";
            tstFiltr.Size = new Size(220, 25);
            tstFiltr.ToolTipText = "Zobrazí jen řádky, které obsahují zadaný text";
            tstFiltr.TextChanged += tstFiltr_TextChanged;
            // 
            // tsbVymazatFiltr
            // 
            tsbVymazatFiltr.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbVymazatFiltr.Name = "tsbVymazatFiltr";
            tsbVymazatFiltr.Size = new Size(23, 22);
            tsbVymazatFiltr.Text = "✖";
            tsbVymazatFiltr.ToolTipText = "Zrušit filtr";
            tsbVymazatFiltr.Click += tsbVymazatFiltr_Click;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.FixedPanel = FixedPanel.Panel1;
            splitContainer.Location = new Point(0, 49);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(treeSlozky);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(dgvData);
            splitContainer.Size = new Size(1000, 489);
            splitContainer.SplitterDistance = 280;
            splitContainer.TabIndex = 2;
            // 
            // treeSlozky
            // 
            treeSlozky.Dock = DockStyle.Fill;
            treeSlozky.HideSelection = false;
            treeSlozky.Location = new Point(0, 0);
            treeSlozky.Name = "treeSlozky";
            treeSlozky.Size = new Size(280, 489);
            treeSlozky.TabIndex = 0;
            treeSlozky.BeforeExpand += treeSlozky_BeforeExpand;
            treeSlozky.AfterSelect += treeSlozky_AfterSelect;
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 255) };
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Dock = DockStyle.Fill;
            dgvData.Location = new Point(0, 0);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 30;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(716, 489);
            dgvData.TabIndex = 0;
            dgvData.DataError += dgvData_DataError;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStav, progress, lblPocet });
            statusStrip.Location = new Point(0, 538);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1000, 22);
            statusStrip.TabIndex = 3;
            // 
            // lblStav
            // 
            lblStav.Name = "lblStav";
            lblStav.Size = new Size(735, 17);
            lblStav.Spring = true;
            lblStav.Text = "Vyber vlevo soubor CSV nebo XML (nebo ho sem přetáhni myší).";
            lblStav.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progress
            // 
            progress.Name = "progress";
            progress.Size = new Size(100, 16);
            progress.Visible = false;
            // 
            // lblPocet
            // 
            lblPocet.Name = "lblPocet";
            lblPocet.Size = new Size(80, 17);
            lblPocet.Text = "0 / 0 řádků";
            // 
            // dlgOtevrit
            // 
            dlgOtevrit.Filter = "Data (*.csv;*.xml)|*.csv;*.xml|CSV (*.csv)|*.csv|XML (*.xml)|*.xml|Všechny soubory (*.*)|*.*";
            dlgOtevrit.Title = "Otevřít data";
            // 
            // dlgUlozit
            // 
            dlgUlozit.Title = "Exportovat";
            // 
            // G07_ProhlizecDatForm
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 560);
            Controls.Add(splitContainer);
            Controls.Add(statusStrip);
            Controls.Add(toolStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "G07_ProhlizecDatForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Projekt 7 – Prohlížeč CSV a XML";
            DragDrop += G07_ProhlizecDatForm_DragDrop;
            DragEnter += G07_ProhlizecDatForm_DragEnter;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuSoubor;
        private ToolStripMenuItem mnuOtevrit;
        private ToolStripMenuItem mnuExportCsv;
        private ToolStripMenuItem mnuExportXml;
        private ToolStripSeparator sep1;
        private ToolStripMenuItem mnuKonec;
        private ToolStrip toolStrip;
        private ToolStripButton tsbOtevrit;
        private ToolStripButton tsbObnovit;
        private ToolStripSeparator sep2;
        private ToolStripLabel tslFiltr;
        private ToolStripTextBox tstFiltr;
        private ToolStripButton tsbVymazatFiltr;
        private SplitContainer splitContainer;
        private TreeView treeSlozky;
        private DataGridView dgvData;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStav;
        private ToolStripProgressBar progress;
        private ToolStripStatusLabel lblPocet;
        private OpenFileDialog dlgOtevrit;
        private SaveFileDialog dlgUlozit;
    }
}
