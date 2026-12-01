namespace UcimeCSharp.Gui
{
    partial class G03_PrevodnikForm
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
            grpVstup = new GroupBox();
            lblVelicina = new Label();
            cmbVelicina = new ComboBox();
            lblHodnota = new Label();
            nudHodnota = new NumericUpDown();
            lblZ = new Label();
            cmbZ = new ComboBox();
            btnProhodit = new Button();
            lblNa = new Label();
            cmbNa = new ComboBox();
            lblVysledek = new Label();
            btnKopirovat = new Button();
            lblStav = new Label();
            grpVstup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHodnota).BeginInit();
            SuspendLayout();
            // 
            // grpVstup
            // 
            grpVstup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpVstup.Controls.Add(lblVelicina);
            grpVstup.Controls.Add(cmbVelicina);
            grpVstup.Controls.Add(lblHodnota);
            grpVstup.Controls.Add(nudHodnota);
            grpVstup.Controls.Add(lblZ);
            grpVstup.Controls.Add(cmbZ);
            grpVstup.Controls.Add(btnProhodit);
            grpVstup.Controls.Add(lblNa);
            grpVstup.Controls.Add(cmbNa);
            grpVstup.Location = new Point(12, 12);
            grpVstup.Name = "grpVstup";
            grpVstup.Size = new Size(460, 160);
            grpVstup.TabIndex = 0;
            grpVstup.TabStop = false;
            grpVstup.Text = "Co převádíš";
            // 
            // lblVelicina
            // 
            lblVelicina.AutoSize = true;
            lblVelicina.Location = new Point(15, 28);
            lblVelicina.Name = "lblVelicina";
            lblVelicina.Size = new Size(51, 15);
            lblVelicina.TabIndex = 0;
            lblVelicina.Text = "Veličina:";
            // 
            // cmbVelicina
            // 
            cmbVelicina.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVelicina.FormattingEnabled = true;
            cmbVelicina.Location = new Point(90, 25);
            cmbVelicina.Name = "cmbVelicina";
            cmbVelicina.Size = new Size(160, 23);
            cmbVelicina.TabIndex = 1;
            cmbVelicina.SelectedIndexChanged += cmbVelicina_SelectedIndexChanged;
            // 
            // lblHodnota
            // 
            lblHodnota.AutoSize = true;
            lblHodnota.Location = new Point(15, 60);
            lblHodnota.Name = "lblHodnota";
            lblHodnota.Size = new Size(55, 15);
            lblHodnota.TabIndex = 2;
            lblHodnota.Text = "Hodnota:";
            // 
            // nudHodnota
            // 
            nudHodnota.DecimalPlaces = 2;
            nudHodnota.Location = new Point(90, 57);
            nudHodnota.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudHodnota.Name = "nudHodnota";
            nudHodnota.Size = new Size(160, 23);
            nudHodnota.TabIndex = 3;
            nudHodnota.ThousandsSeparator = true;
            nudHodnota.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudHodnota.ValueChanged += Zmena;
            // 
            // lblZ
            // 
            lblZ.AutoSize = true;
            lblZ.Location = new Point(15, 93);
            lblZ.Name = "lblZ";
            lblZ.Size = new Size(17, 15);
            lblZ.TabIndex = 4;
            lblZ.Text = "Z:";
            // 
            // cmbZ
            // 
            cmbZ.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbZ.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbZ.FormattingEnabled = true;
            cmbZ.Location = new Point(90, 90);
            cmbZ.Name = "cmbZ";
            cmbZ.Size = new Size(260, 23);
            cmbZ.TabIndex = 5;
            cmbZ.SelectedIndexChanged += Zmena;
            // 
            // btnProhodit
            // 
            btnProhodit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProhodit.Location = new Point(360, 89);
            btnProhodit.Name = "btnProhodit";
            btnProhodit.Size = new Size(85, 57);
            btnProhodit.TabIndex = 8;
            btnProhodit.Text = "⇅ Prohodit";
            btnProhodit.UseVisualStyleBackColor = true;
            btnProhodit.Click += btnProhodit_Click;
            // 
            // lblNa
            // 
            lblNa.AutoSize = true;
            lblNa.Location = new Point(15, 126);
            lblNa.Name = "lblNa";
            lblNa.Size = new Size(24, 15);
            lblNa.TabIndex = 6;
            lblNa.Text = "Na:";
            // 
            // cmbNa
            // 
            cmbNa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbNa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNa.FormattingEnabled = true;
            cmbNa.Location = new Point(90, 123);
            cmbNa.Name = "cmbNa";
            cmbNa.Size = new Size(260, 23);
            cmbNa.TabIndex = 7;
            cmbNa.SelectedIndexChanged += Zmena;
            // 
            // lblVysledek
            // 
            lblVysledek.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblVysledek.BackColor = Color.FromArgb(240, 248, 255);
            lblVysledek.BorderStyle = BorderStyle.FixedSingle;
            lblVysledek.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblVysledek.Location = new Point(12, 185);
            lblVysledek.Name = "lblVysledek";
            lblVysledek.Size = new Size(460, 50);
            lblVysledek.TabIndex = 1;
            lblVysledek.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnKopirovat
            // 
            btnKopirovat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKopirovat.Location = new Point(352, 245);
            btnKopirovat.Name = "btnKopirovat";
            btnKopirovat.Size = new Size(120, 27);
            btnKopirovat.TabIndex = 2;
            btnKopirovat.Text = "Kopírovat";
            btnKopirovat.UseVisualStyleBackColor = true;
            btnKopirovat.Click += btnKopirovat_Click;
            // 
            // lblStav
            // 
            lblStav.AutoSize = true;
            lblStav.ForeColor = Color.SeaGreen;
            lblStav.Location = new Point(12, 251);
            lblStav.Name = "lblStav";
            lblStav.Size = new Size(0, 15);
            lblStav.TabIndex = 3;
            // 
            // G03_PrevodnikForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 286);
            Controls.Add(lblStav);
            Controls.Add(btnKopirovat);
            Controls.Add(lblVysledek);
            Controls.Add(grpVstup);
            MinimumSize = new Size(500, 325);
            Name = "G03_PrevodnikForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Projekt 3 – Převodník jednotek";
            grpVstup.ResumeLayout(false);
            grpVstup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudHodnota).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpVstup;
        private Label lblVelicina;
        private ComboBox cmbVelicina;
        private Label lblHodnota;
        private NumericUpDown nudHodnota;
        private Label lblZ;
        private ComboBox cmbZ;
        private Button btnProhodit;
        private Label lblNa;
        private ComboBox cmbNa;
        private Label lblVysledek;
        private Button btnKopirovat;
        private Label lblStav;
    }
}
