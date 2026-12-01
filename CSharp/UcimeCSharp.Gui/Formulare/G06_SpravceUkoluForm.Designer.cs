namespace UcimeCSharp.Gui
{
    partial class G06_SpravceUkoluForm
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
            components = new System.ComponentModel.Container();
            txtNovy = new TextBox();
            dtpTermin = new DateTimePicker();
            btnPridat = new Button();
            clbUkoly = new CheckedListBox();
            btnSmazat = new Button();
            btnUklidit = new Button();
            lblRazeni = new Label();
            cmbRazeni = new ComboBox();
            progress = new ProgressBar();
            lblStav = new Label();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // txtNovy
            // 
            txtNovy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNovy.Font = new Font("Segoe UI", 11F);
            txtNovy.Location = new Point(12, 12);
            txtNovy.Name = "txtNovy";
            txtNovy.PlaceholderText = "Nový úkol…";
            txtNovy.Size = new Size(290, 27);
            txtNovy.TabIndex = 0;
            // 
            // dtpTermin
            // 
            dtpTermin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpTermin.Checked = false;
            dtpTermin.Format = DateTimePickerFormat.Short;
            dtpTermin.Location = new Point(312, 14);
            dtpTermin.Name = "dtpTermin";
            dtpTermin.ShowCheckBox = true;
            dtpTermin.Size = new Size(120, 23);
            dtpTermin.TabIndex = 1;
            // 
            // btnPridat
            // 
            btnPridat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPridat.Location = new Point(442, 12);
            btnPridat.Name = "btnPridat";
            btnPridat.Size = new Size(90, 27);
            btnPridat.TabIndex = 2;
            btnPridat.Text = "+ Přidat";
            btnPridat.UseVisualStyleBackColor = true;
            btnPridat.Click += btnPridat_Click;
            // 
            // clbUkoly
            // 
            clbUkoly.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            clbUkoly.CheckOnClick = true;
            clbUkoly.Font = new Font("Segoe UI", 11F);
            clbUkoly.FormattingEnabled = true;
            clbUkoly.IntegralHeight = false;
            clbUkoly.Location = new Point(12, 50);
            clbUkoly.Name = "clbUkoly";
            clbUkoly.Size = new Size(520, 290);
            clbUkoly.TabIndex = 3;
            clbUkoly.ItemCheck += clbUkoly_ItemCheck;
            clbUkoly.SelectedIndexChanged += clbUkoly_SelectedIndexChanged;
            // 
            // btnSmazat
            // 
            btnSmazat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSmazat.Enabled = false;
            btnSmazat.Location = new Point(12, 350);
            btnSmazat.Name = "btnSmazat";
            btnSmazat.Size = new Size(100, 27);
            btnSmazat.TabIndex = 4;
            btnSmazat.Text = "Smazat";
            btnSmazat.UseVisualStyleBackColor = true;
            btnSmazat.Click += btnSmazat_Click;
            // 
            // btnUklidit
            // 
            btnUklidit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUklidit.Location = new Point(118, 350);
            btnUklidit.Name = "btnUklidit";
            btnUklidit.Size = new Size(130, 27);
            btnUklidit.TabIndex = 5;
            btnUklidit.Text = "Uklidit hotové";
            btnUklidit.UseVisualStyleBackColor = true;
            btnUklidit.Click += btnUklidit_Click;
            // 
            // lblRazeni
            // 
            lblRazeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblRazeni.AutoSize = true;
            lblRazeni.Location = new Point(323, 356);
            lblRazeni.Name = "lblRazeni";
            lblRazeni.Size = new Size(45, 15);
            lblRazeni.TabIndex = 6;
            lblRazeni.Text = "Řazení:";
            // 
            // cmbRazeni
            // 
            cmbRazeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmbRazeni.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRazeni.FormattingEnabled = true;
            cmbRazeni.Items.AddRange(new object[] { "podle vytvoření", "podle termínu", "abecedně", "nehotové nahoře" });
            cmbRazeni.Location = new Point(374, 352);
            cmbRazeni.Name = "cmbRazeni";
            cmbRazeni.Size = new Size(158, 23);
            cmbRazeni.TabIndex = 7;
            cmbRazeni.SelectedIndexChanged += cmbRazeni_SelectedIndexChanged;
            // 
            // progress
            // 
            progress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progress.Location = new Point(12, 388);
            progress.Name = "progress";
            progress.Size = new Size(380, 18);
            progress.TabIndex = 8;
            // 
            // lblStav
            // 
            lblStav.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblStav.Location = new Point(398, 388);
            lblStav.Name = "lblStav";
            lblStav.Size = new Size(134, 18);
            lblStav.TabIndex = 9;
            lblStav.TextAlign = ContentAlignment.MiddleRight;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // G06_SpravceUkoluForm
            // 
            AcceptButton = btnPridat;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 416);
            Controls.Add(lblStav);
            Controls.Add(progress);
            Controls.Add(cmbRazeni);
            Controls.Add(lblRazeni);
            Controls.Add(btnUklidit);
            Controls.Add(btnSmazat);
            Controls.Add(clbUkoly);
            Controls.Add(btnPridat);
            Controls.Add(dtpTermin);
            Controls.Add(txtNovy);
            MinimumSize = new Size(560, 400);
            Name = "G06_SpravceUkoluForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Projekt 6 – Správce úkolů";
            FormClosing += G06_SpravceUkoluForm_FormClosing;
            Load += G06_SpravceUkoluForm_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNovy;
        private DateTimePicker dtpTermin;
        private Button btnPridat;
        private CheckedListBox clbUkoly;
        private Button btnSmazat;
        private Button btnUklidit;
        private Label lblRazeni;
        private ComboBox cmbRazeni;
        private ProgressBar progress;
        private Label lblStav;
        private ErrorProvider errorProvider;
    }
}
