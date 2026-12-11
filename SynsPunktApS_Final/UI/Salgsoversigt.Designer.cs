namespace SynsPunktApS_Final.UI
{
    partial class Salgsoversigt
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbKunder = new ComboBox();
            label1 = new Label();
            cmbVarer = new ComboBox();
            label2 = new Label();
            nudAntal = new NumericUpDown();
            btnTilfoejVare = new Button();
            label3 = new Label();
            lstOrdrelinjer = new ListBox();
            label4 = new Label();
            txtTotalPris = new TextBox();
            label5 = new Label();
            btnFjernLinje = new Button();
            btnGennemfoerSalg = new Button();
            lstOrdrer = new ListBox();
            label6 = new Label();
            btnTilbage = new Button();
            label7 = new Label();
            txtStatus = new TextBox();
            btnAfslutBestilling = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAntal).BeginInit();
            SuspendLayout();
            // 
            // cmbKunder
            // 
            cmbKunder.FormattingEnabled = true;
            cmbKunder.Location = new Point(43, 53);
            cmbKunder.Name = "cmbKunder";
            cmbKunder.Size = new Size(236, 28);
            cmbKunder.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 30);
            label1.Name = "label1";
            label1.Size = new Size(91, 20);
            label1.TabIndex = 1;
            label1.Text = "Vælg Kunde:";
            // 
            // cmbVarer
            // 
            cmbVarer.FormattingEnabled = true;
            cmbVarer.Location = new Point(310, 53);
            cmbVarer.Name = "cmbVarer";
            cmbVarer.Size = new Size(236, 28);
            cmbVarer.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(379, 30);
            label2.Name = "label2";
            label2.Size = new Size(164, 20);
            label2.TabIndex = 3;
            label2.Text = "Tilføj Vare Til Bestilling:";
            // 
            // nudAntal
            // 
            nudAntal.Location = new Point(311, 107);
            nudAntal.Name = "nudAntal";
            nudAntal.Size = new Size(150, 27);
            nudAntal.TabIndex = 4;
            // 
            // btnTilfoejVare
            // 
            btnTilfoejVare.Location = new Point(467, 87);
            btnTilfoejVare.Name = "btnTilfoejVare";
            btnTilfoejVare.Size = new Size(79, 47);
            btnTilfoejVare.TabIndex = 5;
            btnTilfoejVare.Text = "Tilføj";
            btnTilfoejVare.UseVisualStyleBackColor = true;
            btnTilfoejVare.Click += btnTilfoejVare_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(310, 84);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 6;
            label3.Text = "Antal:";
            // 
            // lstOrdrelinjer
            // 
            lstOrdrelinjer.FormattingEnabled = true;
            lstOrdrelinjer.Location = new Point(43, 174);
            lstOrdrelinjer.Name = "lstOrdrelinjer";
            lstOrdrelinjer.Size = new Size(461, 324);
            lstOrdrelinjer.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 151);
            label4.Name = "label4";
            label4.Size = new Size(172, 20);
            label4.TabIndex = 8;
            label4.Text = "Igangværende Bestilling:";
            // 
            // txtTotalPris
            // 
            txtTotalPris.Location = new Point(43, 521);
            txtTotalPris.Name = "txtTotalPris";
            txtTotalPris.ReadOnly = true;
            txtTotalPris.Size = new Size(232, 27);
            txtTotalPris.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(43, 498);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 10;
            label5.Text = "Pris (I alt):";
            // 
            // btnFjernLinje
            // 
            btnFjernLinje.Location = new Point(310, 504);
            btnFjernLinje.Name = "btnFjernLinje";
            btnFjernLinje.Size = new Size(94, 44);
            btnFjernLinje.TabIndex = 11;
            btnFjernLinje.Text = "Fjern Vare";
            btnFjernLinje.UseVisualStyleBackColor = true;
            btnFjernLinje.Click += btnFjernLinje_Click;
            // 
            // btnGennemfoerSalg
            // 
            btnGennemfoerSalg.Location = new Point(410, 504);
            btnGennemfoerSalg.Name = "btnGennemfoerSalg";
            btnGennemfoerSalg.Size = new Size(94, 44);
            btnGennemfoerSalg.TabIndex = 12;
            btnGennemfoerSalg.Text = "Gennemfør";
            btnGennemfoerSalg.UseVisualStyleBackColor = true;
            btnGennemfoerSalg.Click += btnGennemfoerSalg_Click;
            // 
            // lstOrdrer
            // 
            lstOrdrer.FormattingEnabled = true;
            lstOrdrer.Location = new Point(564, 174);
            lstOrdrer.Name = "lstOrdrer";
            lstOrdrer.Size = new Size(452, 324);
            lstOrdrer.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(564, 151);
            label6.Name = "label6";
            label6.Size = new Size(144, 20);
            label6.TabIndex = 14;
            label6.Text = "Aktuelle bestillinger:";
            // 
            // btnTilbage
            // 
            btnTilbage.Location = new Point(852, 21);
            btnTilbage.Name = "btnTilbage";
            btnTilbage.Size = new Size(164, 29);
            btnTilbage.TabIndex = 15;
            btnTilbage.Text = "Tilbage Til Forsiden";
            btnTilbage.UseVisualStyleBackColor = true;
            btnTilbage.Click += btnTilbage_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(564, 504);
            label7.Name = "label7";
            label7.Size = new Size(52, 20);
            label7.TabIndex = 16;
            label7.Text = "Status:";
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(622, 504);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(212, 27);
            txtStatus.TabIndex = 17;
            // 
            // btnAfslutBestilling
            // 
            btnAfslutBestilling.Location = new Point(840, 503);
            btnAfslutBestilling.Name = "btnAfslutBestilling";
            btnAfslutBestilling.Size = new Size(176, 29);
            btnAfslutBestilling.TabIndex = 18;
            btnAfslutBestilling.Text = "Afslut Bestilling";
            btnAfslutBestilling.UseVisualStyleBackColor = true;
            btnAfslutBestilling.Click += btnAfslutBestilling_Click;
            // 
            // Salgsoversigt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1112, 615);
            Controls.Add(btnAfslutBestilling);
            Controls.Add(txtStatus);
            Controls.Add(label7);
            Controls.Add(btnTilbage);
            Controls.Add(label6);
            Controls.Add(lstOrdrer);
            Controls.Add(btnGennemfoerSalg);
            Controls.Add(btnFjernLinje);
            Controls.Add(label5);
            Controls.Add(txtTotalPris);
            Controls.Add(label4);
            Controls.Add(lstOrdrelinjer);
            Controls.Add(label3);
            Controls.Add(btnTilfoejVare);
            Controls.Add(nudAntal);
            Controls.Add(label2);
            Controls.Add(cmbVarer);
            Controls.Add(label1);
            Controls.Add(cmbKunder);
            Name = "Salgsoversigt";
            Text = "Salgsoversigt";
            ((System.ComponentModel.ISupportInitialize)nudAntal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbKunder;
        private Label label1;
        private ComboBox cmbVarer;
        private Label label2;
        private NumericUpDown nudAntal;
        private Button btnTilfoejVare;
        private Label label3;
        private ListBox lstOrdrelinjer;
        private Label label4;
        private TextBox txtTotalPris;
        private Label label5;
        private Button btnFjernLinje;
        private Button btnGennemfoerSalg;
        private ListBox lstOrdrer;
        private Label label6;
        private Button btnTilbage;
        private Label label7;
        private TextBox txtStatus;
        private Button btnAfslutBestilling;
    }
}