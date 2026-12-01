namespace UcimeCSharp.Gui
{
    partial class G01_PozdravForm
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
            lblJmeno = new Label();
            txtJmeno = new TextBox();
            btnPozdrav = new Button();
            lblVysledek = new Label();
            SuspendLayout();
            // 
            // lblJmeno
            // 
            lblJmeno.AutoSize = true;
            lblJmeno.Location = new Point(20, 24);
            lblJmeno.Name = "lblJmeno";
            lblJmeno.Size = new Size(102, 15);
            lblJmeno.TabIndex = 0;
            lblJmeno.Text = "Jak se jmenuješ?";
            // 
            // txtJmeno
            // 
            txtJmeno.Location = new Point(20, 45);
            txtJmeno.Name = "txtJmeno";
            txtJmeno.PlaceholderText = "např. Tomáš";
            txtJmeno.Size = new Size(220, 23);
            txtJmeno.TabIndex = 1;
            txtJmeno.TextChanged += txtJmeno_TextChanged;
            // 
            // btnPozdrav
            // 
            btnPozdrav.Enabled = false;
            btnPozdrav.Location = new Point(250, 44);
            btnPozdrav.Name = "btnPozdrav";
            btnPozdrav.Size = new Size(100, 25);
            btnPozdrav.TabIndex = 2;
            btnPozdrav.Text = "Pozdravit";
            btnPozdrav.UseVisualStyleBackColor = true;
            btnPozdrav.Click += btnPozdrav_Click;
            // 
            // lblVysledek
            // 
            lblVysledek.AutoSize = true;
            lblVysledek.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblVysledek.Location = new Point(20, 90);
            lblVysledek.Name = "lblVysledek";
            lblVysledek.Size = new Size(0, 25);
            lblVysledek.TabIndex = 3;
            // 
            // G01_PozdravForm
            // 
            AcceptButton = btnPozdrav;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 141);
            Controls.Add(lblVysledek);
            Controls.Add(btnPozdrav);
            Controls.Add(txtJmeno);
            Controls.Add(lblJmeno);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "G01_PozdravForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Projekt 1 – Pozdrav";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJmeno;
        private TextBox txtJmeno;
        private Button btnPozdrav;
        private Label lblVysledek;
    }
}
