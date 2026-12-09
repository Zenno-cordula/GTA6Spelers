namespace GTA6Spelers
{
    partial class Form1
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
            lblSpelers = new Label();
            lstSpelers = new ListBox();
            lblSpelerDetails = new Label();
            lblMissies = new Label();
            lstMissies = new ListBox();
            lblMissieDetails = new Label();
            lblBeste = new Label();
            btnBesteSpeler = new Button();
            lblBesteSpeler = new Label();
            SuspendLayout();
            // 
            // lblSpelers
            // 
            lblSpelers.AutoSize = true;
            lblSpelers.Location = new Point(31, 27);
            lblSpelers.Name = "lblSpelers";
            lblSpelers.Size = new Size(60, 20);
            lblSpelers.TabIndex = 0;
            lblSpelers.Text = "Spelers:";
            // 
            // lstSpelers
            // 
            lstSpelers.FormattingEnabled = true;
            lstSpelers.Location = new Point(34, 53);
            lstSpelers.Margin = new Padding(3, 4, 3, 4);
            lstSpelers.Name = "lstSpelers";
            lstSpelers.Size = new Size(205, 244);
            lstSpelers.TabIndex = 1;
            lstSpelers.SelectedIndexChanged += lstSpelers_SelectedIndexChanged;
            // 
            // lblSpelerDetails
            // 
            lblSpelerDetails.Location = new Point(31, 320);
            lblSpelerDetails.Name = "lblSpelerDetails";
            lblSpelerDetails.Size = new Size(229, 173);
            lblSpelerDetails.TabIndex = 2;
            // 
            // lblMissies
            // 
            lblMissies.AutoSize = true;
            lblMissies.Location = new Point(271, 27);
            lblMissies.Name = "lblMissies";
            lblMissies.Size = new Size(134, 20);
            lblMissies.TabIndex = 3;
            lblMissies.Text = "Volbrachte missies:";
            // 
            // lstMissies
            // 
            lstMissies.FormattingEnabled = true;
            lstMissies.Location = new Point(274, 53);
            lstMissies.Margin = new Padding(3, 4, 3, 4);
            lstMissies.Name = "lstMissies";
            lstMissies.Size = new Size(262, 244);
            lstMissies.TabIndex = 4;
            // 
            // lblMissieDetails
            // 
            lblMissieDetails.Location = new Point(271, 320);
            lblMissieDetails.Name = "lblMissieDetails";
            lblMissieDetails.Size = new Size(263, 100);
            lblMissieDetails.TabIndex = 5;
            // 
            // lblBeste
            // 
            lblBeste.AutoSize = true;
            lblBeste.Location = new Point(568, 27);
            lblBeste.Name = "lblBeste";
            lblBeste.Size = new Size(92, 20);
            lblBeste.TabIndex = 6;
            lblBeste.Text = "Beste speler:";
            // 
            // btnBesteSpeler
            // 
            btnBesteSpeler.Location = new Point(571, 53);
            btnBesteSpeler.Margin = new Padding(3, 4, 3, 4);
            btnBesteSpeler.Name = "btnBesteSpeler";
            btnBesteSpeler.Size = new Size(263, 40);
            btnBesteSpeler.TabIndex = 7;
            btnBesteSpeler.Text = "Toon de beste speler";
            btnBesteSpeler.UseVisualStyleBackColor = true;
            // 
            // lblBesteSpeler
            // 
            lblBesteSpeler.Location = new Point(568, 113);
            lblBesteSpeler.Name = "lblBesteSpeler";
            lblBesteSpeler.Size = new Size(320, 53);
            lblBesteSpeler.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(903, 513);
            Controls.Add(lblBesteSpeler);
            Controls.Add(btnBesteSpeler);
            Controls.Add(lblBeste);
            Controls.Add(lblMissieDetails);
            Controls.Add(lstMissies);
            Controls.Add(lblMissies);
            Controls.Add(lblSpelerDetails);
            Controls.Add(lstSpelers);
            Controls.Add(lblSpelers);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "GTA VI - Spelersoverzicht";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSpelers;
        private System.Windows.Forms.ListBox lstSpelers;
        private System.Windows.Forms.Label lblSpelerDetails;
        private System.Windows.Forms.Label lblMissies;
        private System.Windows.Forms.ListBox lstMissies;
        private System.Windows.Forms.Label lblMissieDetails;
        private System.Windows.Forms.Label lblBeste;
        private System.Windows.Forms.Button btnBesteSpeler;
        private System.Windows.Forms.Label lblBesteSpeler;
    }
}
