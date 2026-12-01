namespace UcimeCSharp.Gui
{
    partial class G05_GalerieKomponentForm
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
            splitHlavni = new SplitContainer();
            lstKomponenty = new ListBox();
            splitPravy = new SplitContainer();
            lblNazev = new Label();
            txtPopis = new TextBox();
            pnlUkazka = new Panel();
            lblUkazka = new Label();
            propertyGrid = new PropertyGrid();
            lblVlastnosti = new Label();
            ((System.ComponentModel.ISupportInitialize)splitHlavni).BeginInit();
            splitHlavni.Panel1.SuspendLayout();
            splitHlavni.Panel2.SuspendLayout();
            splitHlavni.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitPravy).BeginInit();
            splitPravy.Panel1.SuspendLayout();
            splitPravy.Panel2.SuspendLayout();
            splitPravy.SuspendLayout();
            SuspendLayout();
            // 
            // splitHlavni
            // 
            splitHlavni.Dock = DockStyle.Fill;
            splitHlavni.FixedPanel = FixedPanel.Panel1;
            splitHlavni.Location = new Point(0, 0);
            splitHlavni.Name = "splitHlavni";
            // 
            // splitHlavni.Panel1
            // 
            splitHlavni.Panel1.Controls.Add(lstKomponenty);
            // 
            // splitHlavni.Panel2
            // 
            splitHlavni.Panel2.Controls.Add(splitPravy);
            splitHlavni.Size = new Size(1084, 621);
            splitHlavni.SplitterDistance = 300;
            splitHlavni.TabIndex = 0;
            // 
            // lstKomponenty
            // 
            lstKomponenty.Dock = DockStyle.Fill;
            lstKomponenty.Font = new Font("Segoe UI", 10F);
            lstKomponenty.FormattingEnabled = true;
            lstKomponenty.IntegralHeight = false;
            lstKomponenty.ItemHeight = 17;
            lstKomponenty.Location = new Point(0, 0);
            lstKomponenty.Name = "lstKomponenty";
            lstKomponenty.Size = new Size(300, 621);
            lstKomponenty.TabIndex = 0;
            lstKomponenty.SelectedIndexChanged += lstKomponenty_SelectedIndexChanged;
            // 
            // splitPravy
            // 
            splitPravy.Dock = DockStyle.Fill;
            splitPravy.FixedPanel = FixedPanel.Panel2;
            splitPravy.Location = new Point(0, 0);
            splitPravy.Name = "splitPravy";
            // 
            // splitPravy.Panel1
            // 
            splitPravy.Panel1.Controls.Add(pnlUkazka);
            splitPravy.Panel1.Controls.Add(lblUkazka);
            splitPravy.Panel1.Controls.Add(txtPopis);
            splitPravy.Panel1.Controls.Add(lblNazev);
            // 
            // splitPravy.Panel2
            // 
            splitPravy.Panel2.Controls.Add(propertyGrid);
            splitPravy.Panel2.Controls.Add(lblVlastnosti);
            splitPravy.Size = new Size(780, 621);
            splitPravy.SplitterDistance = 480;
            splitPravy.TabIndex = 0;
            // 
            // lblNazev
            // 
            lblNazev.Dock = DockStyle.Top;
            lblNazev.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblNazev.ForeColor = Color.FromArgb(0, 99, 177);
            lblNazev.Location = new Point(0, 0);
            lblNazev.Name = "lblNazev";
            lblNazev.Padding = new Padding(8, 0, 0, 0);
            lblNazev.Size = new Size(480, 40);
            lblNazev.TabIndex = 0;
            lblNazev.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPopis
            // 
            txtPopis.BackColor = SystemColors.Window;
            txtPopis.Dock = DockStyle.Top;
            txtPopis.Font = new Font("Segoe UI", 10F);
            txtPopis.Location = new Point(0, 40);
            txtPopis.Multiline = true;
            txtPopis.Name = "txtPopis";
            txtPopis.ReadOnly = true;
            txtPopis.ScrollBars = ScrollBars.Vertical;
            txtPopis.Size = new Size(480, 300);
            txtPopis.TabIndex = 1;
            // 
            // lblUkazka
            // 
            lblUkazka.Dock = DockStyle.Top;
            lblUkazka.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUkazka.Location = new Point(0, 340);
            lblUkazka.Name = "lblUkazka";
            lblUkazka.Padding = new Padding(8, 0, 0, 0);
            lblUkazka.Size = new Size(480, 28);
            lblUkazka.TabIndex = 2;
            lblUkazka.Text = "Živá ukázka (vyzkoušej ji):";
            lblUkazka.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlUkazka
            // 
            pnlUkazka.AutoScroll = true;
            pnlUkazka.BackColor = Color.WhiteSmoke;
            pnlUkazka.BorderStyle = BorderStyle.FixedSingle;
            pnlUkazka.Dock = DockStyle.Fill;
            pnlUkazka.Location = new Point(0, 368);
            pnlUkazka.Name = "pnlUkazka";
            pnlUkazka.Size = new Size(480, 253);
            pnlUkazka.TabIndex = 3;
            // 
            // lblVlastnosti
            // 
            lblVlastnosti.Dock = DockStyle.Top;
            lblVlastnosti.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVlastnosti.Location = new Point(0, 0);
            lblVlastnosti.Name = "lblVlastnosti";
            lblVlastnosti.Size = new Size(296, 40);
            lblVlastnosti.TabIndex = 0;
            lblVlastnosti.Text = "Vlastnosti ukázky (jako okno Properties ve VS – zkus je měnit):";
            // 
            // propertyGrid
            // 
            propertyGrid.Dock = DockStyle.Fill;
            propertyGrid.Location = new Point(0, 40);
            propertyGrid.Name = "propertyGrid";
            propertyGrid.Size = new Size(296, 581);
            propertyGrid.TabIndex = 1;
            // 
            // G05_GalerieKomponentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 621);
            Controls.Add(splitHlavni);
            Name = "G05_GalerieKomponentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Projekt 5 – Galerie komponent: jakou komponentu na co?";
            splitHlavni.Panel1.ResumeLayout(false);
            splitHlavni.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitHlavni).EndInit();
            splitHlavni.ResumeLayout(false);
            splitPravy.Panel1.ResumeLayout(false);
            splitPravy.Panel1.PerformLayout();
            splitPravy.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPravy).EndInit();
            splitPravy.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitHlavni;
        private ListBox lstKomponenty;
        private SplitContainer splitPravy;
        private Label lblNazev;
        private TextBox txtPopis;
        private Panel pnlUkazka;
        private Label lblUkazka;
        private PropertyGrid propertyGrid;
        private Label lblVlastnosti;
    }
}
