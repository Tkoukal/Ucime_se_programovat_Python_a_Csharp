namespace UcimeCSharp.Gui
{
    partial class G02_KalkulackaForm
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
            txtDisplej = new TextBox();
            lblHistorie = new Label();
            tlpTlacitka = new TableLayoutPanel();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnDeleno = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnKrat = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnMinus = new Button();
            btn0 = new Button();
            btnCarka = new Button();
            btnRovnaSe = new Button();
            btnPlus = new Button();
            btnSmazat = new Button();
            btnZnamenko = new Button();
            btnZpet = new Button();
            btnProcenta = new Button();
            tlpTlacitka.SuspendLayout();
            SuspendLayout();
            // 
            // txtDisplej
            // 
            txtDisplej.Dock = DockStyle.Top;
            txtDisplej.Font = new Font("Consolas", 24F);
            txtDisplej.Location = new Point(10, 31);
            txtDisplej.Name = "txtDisplej";
            txtDisplej.ReadOnly = true;
            txtDisplej.Size = new Size(300, 45);
            txtDisplej.TabIndex = 1;
            txtDisplej.TabStop = false;
            txtDisplej.Text = "0";
            txtDisplej.TextAlign = HorizontalAlignment.Right;
            // 
            // lblHistorie
            // 
            lblHistorie.Dock = DockStyle.Top;
            lblHistorie.ForeColor = SystemColors.GrayText;
            lblHistorie.Location = new Point(10, 10);
            lblHistorie.Name = "lblHistorie";
            lblHistorie.Size = new Size(300, 21);
            lblHistorie.TabIndex = 0;
            lblHistorie.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tlpTlacitka
            // 
            tlpTlacitka.ColumnCount = 4;
            tlpTlacitka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTlacitka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTlacitka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTlacitka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTlacitka.Controls.Add(btn7, 0, 0);
            tlpTlacitka.Controls.Add(btn8, 1, 0);
            tlpTlacitka.Controls.Add(btn9, 2, 0);
            tlpTlacitka.Controls.Add(btnDeleno, 3, 0);
            tlpTlacitka.Controls.Add(btn4, 0, 1);
            tlpTlacitka.Controls.Add(btn5, 1, 1);
            tlpTlacitka.Controls.Add(btn6, 2, 1);
            tlpTlacitka.Controls.Add(btnKrat, 3, 1);
            tlpTlacitka.Controls.Add(btn1, 0, 2);
            tlpTlacitka.Controls.Add(btn2, 1, 2);
            tlpTlacitka.Controls.Add(btn3, 2, 2);
            tlpTlacitka.Controls.Add(btnMinus, 3, 2);
            tlpTlacitka.Controls.Add(btn0, 0, 3);
            tlpTlacitka.Controls.Add(btnCarka, 1, 3);
            tlpTlacitka.Controls.Add(btnRovnaSe, 2, 3);
            tlpTlacitka.Controls.Add(btnPlus, 3, 3);
            tlpTlacitka.Controls.Add(btnSmazat, 0, 4);
            tlpTlacitka.Controls.Add(btnZnamenko, 1, 4);
            tlpTlacitka.Controls.Add(btnZpet, 2, 4);
            tlpTlacitka.Controls.Add(btnProcenta, 3, 4);
            tlpTlacitka.Dock = DockStyle.Fill;
            tlpTlacitka.Location = new Point(10, 76);
            tlpTlacitka.Name = "tlpTlacitka";
            tlpTlacitka.RowCount = 5;
            tlpTlacitka.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpTlacitka.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpTlacitka.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpTlacitka.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpTlacitka.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpTlacitka.Size = new Size(300, 275);
            tlpTlacitka.TabIndex = 2;
            // 
            // btn7
            // 
            btn7.Dock = DockStyle.Fill;
            btn7.Font = new Font("Segoe UI", 14F);
            btn7.Location = new Point(3, 3);
            btn7.Name = "btn7";
            btn7.Size = new Size(69, 49);
            btn7.TabIndex = 0;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Cislice_Click;
            // 
            // btn8
            // 
            btn8.Dock = DockStyle.Fill;
            btn8.Font = new Font("Segoe UI", 14F);
            btn8.Location = new Point(78, 3);
            btn8.Name = "btn8";
            btn8.Size = new Size(69, 49);
            btn8.TabIndex = 1;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Cislice_Click;
            // 
            // btn9
            // 
            btn9.Dock = DockStyle.Fill;
            btn9.Font = new Font("Segoe UI", 14F);
            btn9.Location = new Point(153, 3);
            btn9.Name = "btn9";
            btn9.Size = new Size(69, 49);
            btn9.TabIndex = 2;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Cislice_Click;
            // 
            // btnDeleno
            // 
            btnDeleno.BackColor = Color.FromArgb(230, 240, 255);
            btnDeleno.Dock = DockStyle.Fill;
            btnDeleno.Font = new Font("Segoe UI", 14F);
            btnDeleno.Location = new Point(228, 3);
            btnDeleno.Name = "btnDeleno";
            btnDeleno.Size = new Size(69, 49);
            btnDeleno.TabIndex = 3;
            btnDeleno.Text = "÷";
            btnDeleno.UseVisualStyleBackColor = false;
            btnDeleno.Click += Operace_Click;
            // 
            // btn4
            // 
            btn4.Dock = DockStyle.Fill;
            btn4.Font = new Font("Segoe UI", 14F);
            btn4.Location = new Point(3, 58);
            btn4.Name = "btn4";
            btn4.Size = new Size(69, 49);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Cislice_Click;
            // 
            // btn5
            // 
            btn5.Dock = DockStyle.Fill;
            btn5.Font = new Font("Segoe UI", 14F);
            btn5.Location = new Point(78, 58);
            btn5.Name = "btn5";
            btn5.Size = new Size(69, 49);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Cislice_Click;
            // 
            // btn6
            // 
            btn6.Dock = DockStyle.Fill;
            btn6.Font = new Font("Segoe UI", 14F);
            btn6.Location = new Point(153, 58);
            btn6.Name = "btn6";
            btn6.Size = new Size(69, 49);
            btn6.TabIndex = 6;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Cislice_Click;
            // 
            // btnKrat
            // 
            btnKrat.BackColor = Color.FromArgb(230, 240, 255);
            btnKrat.Dock = DockStyle.Fill;
            btnKrat.Font = new Font("Segoe UI", 14F);
            btnKrat.Location = new Point(228, 58);
            btnKrat.Name = "btnKrat";
            btnKrat.Size = new Size(69, 49);
            btnKrat.TabIndex = 7;
            btnKrat.Text = "×";
            btnKrat.UseVisualStyleBackColor = false;
            btnKrat.Click += Operace_Click;
            // 
            // btn1
            // 
            btn1.Dock = DockStyle.Fill;
            btn1.Font = new Font("Segoe UI", 14F);
            btn1.Location = new Point(3, 113);
            btn1.Name = "btn1";
            btn1.Size = new Size(69, 49);
            btn1.TabIndex = 8;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Cislice_Click;
            // 
            // btn2
            // 
            btn2.Dock = DockStyle.Fill;
            btn2.Font = new Font("Segoe UI", 14F);
            btn2.Location = new Point(78, 113);
            btn2.Name = "btn2";
            btn2.Size = new Size(69, 49);
            btn2.TabIndex = 9;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Cislice_Click;
            // 
            // btn3
            // 
            btn3.Dock = DockStyle.Fill;
            btn3.Font = new Font("Segoe UI", 14F);
            btn3.Location = new Point(153, 113);
            btn3.Name = "btn3";
            btn3.Size = new Size(69, 49);
            btn3.TabIndex = 10;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Cislice_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.FromArgb(230, 240, 255);
            btnMinus.Dock = DockStyle.Fill;
            btnMinus.Font = new Font("Segoe UI", 14F);
            btnMinus.Location = new Point(228, 113);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(69, 49);
            btnMinus.TabIndex = 11;
            btnMinus.Text = "−";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += Operace_Click;
            // 
            // btn0
            // 
            btn0.Dock = DockStyle.Fill;
            btn0.Font = new Font("Segoe UI", 14F);
            btn0.Location = new Point(3, 168);
            btn0.Name = "btn0";
            btn0.Size = new Size(69, 49);
            btn0.TabIndex = 12;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Cislice_Click;
            // 
            // btnCarka
            // 
            btnCarka.Dock = DockStyle.Fill;
            btnCarka.Font = new Font("Segoe UI", 14F);
            btnCarka.Location = new Point(78, 168);
            btnCarka.Name = "btnCarka";
            btnCarka.Size = new Size(69, 49);
            btnCarka.TabIndex = 13;
            btnCarka.Text = ",";
            btnCarka.UseVisualStyleBackColor = true;
            btnCarka.Click += btnCarka_Click;
            // 
            // btnRovnaSe
            // 
            btnRovnaSe.BackColor = Color.FromArgb(0, 120, 215);
            btnRovnaSe.ForeColor = Color.White;
            btnRovnaSe.Dock = DockStyle.Fill;
            btnRovnaSe.Font = new Font("Segoe UI", 14F);
            btnRovnaSe.Location = new Point(153, 168);
            btnRovnaSe.Name = "btnRovnaSe";
            btnRovnaSe.Size = new Size(69, 49);
            btnRovnaSe.TabIndex = 14;
            btnRovnaSe.Text = "=";
            btnRovnaSe.UseVisualStyleBackColor = false;
            btnRovnaSe.Click += btnRovnaSe_Click;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.FromArgb(230, 240, 255);
            btnPlus.Dock = DockStyle.Fill;
            btnPlus.Font = new Font("Segoe UI", 14F);
            btnPlus.Location = new Point(228, 168);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(69, 49);
            btnPlus.TabIndex = 15;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += Operace_Click;
            // 
            // btnSmazat
            // 
            btnSmazat.Dock = DockStyle.Fill;
            btnSmazat.Font = new Font("Segoe UI", 14F);
            btnSmazat.Location = new Point(3, 223);
            btnSmazat.Name = "btnSmazat";
            btnSmazat.Size = new Size(69, 49);
            btnSmazat.TabIndex = 16;
            btnSmazat.Text = "C";
            btnSmazat.UseVisualStyleBackColor = true;
            btnSmazat.Click += btnSmazat_Click;
            // 
            // btnZnamenko
            // 
            btnZnamenko.Dock = DockStyle.Fill;
            btnZnamenko.Font = new Font("Segoe UI", 14F);
            btnZnamenko.Location = new Point(78, 223);
            btnZnamenko.Name = "btnZnamenko";
            btnZnamenko.Size = new Size(69, 49);
            btnZnamenko.TabIndex = 17;
            btnZnamenko.Text = "±";
            btnZnamenko.UseVisualStyleBackColor = true;
            btnZnamenko.Click += btnZnamenko_Click;
            // 
            // btnZpet
            // 
            btnZpet.Dock = DockStyle.Fill;
            btnZpet.Font = new Font("Segoe UI", 14F);
            btnZpet.Location = new Point(153, 223);
            btnZpet.Name = "btnZpet";
            btnZpet.Size = new Size(69, 49);
            btnZpet.TabIndex = 18;
            btnZpet.Text = "⌫";
            btnZpet.UseVisualStyleBackColor = true;
            btnZpet.Click += btnZpet_Click;
            // 
            // btnProcenta
            // 
            btnProcenta.Dock = DockStyle.Fill;
            btnProcenta.Font = new Font("Segoe UI", 14F);
            btnProcenta.Location = new Point(228, 223);
            btnProcenta.Name = "btnProcenta";
            btnProcenta.Size = new Size(69, 49);
            btnProcenta.TabIndex = 19;
            btnProcenta.Text = "%";
            btnProcenta.UseVisualStyleBackColor = true;
            btnProcenta.Click += btnProcenta_Click;
            // 
            // G02_KalkulackaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 361);
            Controls.Add(tlpTlacitka);
            Controls.Add(txtDisplej);
            Controls.Add(lblHistorie);
            KeyPreview = true;
            MinimumSize = new Size(300, 360);
            Name = "G02_KalkulackaForm";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Projekt 2 – Kalkulačka";
            KeyPress += G02_KalkulackaForm_KeyPress;
            tlpTlacitka.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDisplej;
        private Label lblHistorie;
        private TableLayoutPanel tlpTlacitka;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnDeleno;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnKrat;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnMinus;
        private Button btn0;
        private Button btnCarka;
        private Button btnRovnaSe;
        private Button btnPlus;
        private Button btnSmazat;
        private Button btnZnamenko;
        private Button btnZpet;
        private Button btnProcenta;
    }
}
