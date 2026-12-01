namespace UcimeCSharp.Gui
{
    partial class HlavniForm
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
            lblNadpis = new Label();
            lstProjekty = new ListBox();
            txtPopis = new TextBox();
            btnOtevrit = new Button();
            btnKonec = new Button();
            lblTip = new Label();
            SuspendLayout();
            // 
            // lblNadpis
            // 
            lblNadpis.AutoSize = true;
            lblNadpis.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblNadpis.ForeColor = Color.FromArgb(0, 99, 177);
            lblNadpis.Location = new Point(12, 9);
            lblNadpis.Name = "lblNadpis";
            lblNadpis.Size = new Size(395, 30);
            lblNadpis.TabIndex = 0;
            lblNadpis.Text = "Učíme se C# – okenní aplikace";
            // 
            // lstProjekty
            // 
            lstProjekty.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstProjekty.Font = new Font("Segoe UI", 11F);
            lstProjekty.FormattingEnabled = true;
            lstProjekty.IntegralHeight = false;
            lstProjekty.ItemHeight = 20;
            lstProjekty.Location = new Point(12, 52);
            lstProjekty.Name = "lstProjekty";
            lstProjekty.Size = new Size(330, 330);
            lstProjekty.TabIndex = 1;
            lstProjekty.SelectedIndexChanged += lstProjekty_SelectedIndexChanged;
            lstProjekty.DoubleClick += lstProjekty_DoubleClick;
            // 
            // txtPopis
            // 
            txtPopis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPopis.BackColor = SystemColors.Window;
            txtPopis.Font = new Font("Segoe UI", 10.5F);
            txtPopis.Location = new Point(352, 52);
            txtPopis.Multiline = true;
            txtPopis.Name = "txtPopis";
            txtPopis.ReadOnly = true;
            txtPopis.ScrollBars = ScrollBars.Vertical;
            txtPopis.Size = new Size(380, 283);
            txtPopis.TabIndex = 2;
            // 
            // btnOtevrit
            // 
            btnOtevrit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOtevrit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnOtevrit.Location = new Point(512, 343);
            btnOtevrit.Name = "btnOtevrit";
            btnOtevrit.Size = new Size(130, 39);
            btnOtevrit.TabIndex = 3;
            btnOtevrit.Text = "▶ Otevřít";
            btnOtevrit.UseVisualStyleBackColor = true;
            btnOtevrit.Click += btnOtevrit_Click;
            // 
            // btnKonec
            // 
            btnKonec.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnKonec.Location = new Point(648, 343);
            btnKonec.Name = "btnKonec";
            btnKonec.Size = new Size(84, 39);
            btnKonec.TabIndex = 4;
            btnKonec.Text = "Konec";
            btnKonec.UseVisualStyleBackColor = true;
            btnKonec.Click += btnKonec_Click;
            // 
            // lblTip
            // 
            lblTip.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTip.AutoSize = true;
            lblTip.ForeColor = SystemColors.GrayText;
            lblTip.Location = new Point(12, 392);
            lblTip.Name = "lblTip";
            lblTip.Size = new Size(560, 15);
            lblTip.TabIndex = 5;
            lblTip.Text = "Tip: každý formulář si otevři v návrháři (Solution Explorer → Formulare → dvojklik) a podívej se, jak je postavený.";
            // 
            // HlavniForm
            // 
            AcceptButton = btnOtevrit;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnKonec;
            ClientSize = new Size(744, 416);
            Controls.Add(lblTip);
            Controls.Add(btnKonec);
            Controls.Add(btnOtevrit);
            Controls.Add(txtPopis);
            Controls.Add(lstProjekty);
            Controls.Add(lblNadpis);
            MinimumSize = new Size(700, 400);
            Name = "HlavniForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Učíme se C# – GUI projekty";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNadpis;
        private ListBox lstProjekty;
        private TextBox txtPopis;
        private Button btnOtevrit;
        private Button btnKonec;
        private Label lblTip;
    }
}
