namespace UcimeCSharp.Gui
{
    partial class CvicnyForm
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
            lblZadani = new Label();
            SuspendLayout();
            // 
            // lblZadani
            // 
            lblZadani.Font = new Font("Segoe UI", 11F);
            lblZadani.Location = new Point(20, 20);
            lblZadani.Name = "lblZadani";
            lblZadani.Size = new Size(380, 140);
            lblZadani.TabIndex = 0;
            lblZadani.Text = "Tohle je tvůj formulář.\r\n\r\nOtevři CvicnyForm.cs v návrháři (dvojklik v Solution Exploreru) a postav tu kalkulačku BMI podle zadání v komentáři v CvicnyForm.cs (F7).";
            // 
            // CvicnyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 260);
            Controls.Add(lblZadani);
            Name = "CvicnyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Moje cvičení – kalkulačka BMI";
            ResumeLayout(false);
        }

        #endregion

        private Label lblZadani;
    }
}
