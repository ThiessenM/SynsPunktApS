namespace SynsPunktApS_Final.UI
{
    partial class Kundekartotek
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
            txtFornavn = new TextBox();
            txtEfternavn = new TextBox();
            txtTelefon = new TextBox();
            txtEmail = new TextBox();
            txtSynsproeve = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnOpretKunde = new Button();
            lstKunder = new ListBox();
            label6 = new Label();
            txtSoeg = new TextBox();
            btnSoeg = new Button();
            label7 = new Label();
            txtStatus = new TextBox();
            btnHentAlleKunder = new Button();
            btnSletKunde = new Button();
            btnTilbage = new Button();
            lstOrdrehistorik = new ListBox();
            label8 = new Label();
            label9 = new Label();
            btnRydKunder = new Button();
            SuspendLayout();
            // 
            // txtFornavn
            // 
            txtFornavn.Location = new Point(12, 75);
            txtFornavn.Name = "txtFornavn";
            txtFornavn.Size = new Size(245, 27);
            txtFornavn.TabIndex = 0;
            // 
            // txtEfternavn
            // 
            txtEfternavn.Location = new Point(12, 128);
            txtEfternavn.Name = "txtEfternavn";
            txtEfternavn.Size = new Size(245, 27);
            txtEfternavn.TabIndex = 1;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(12, 181);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(245, 27);
            txtTelefon.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 234);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(245, 27);
            txtEmail.TabIndex = 3;
            // 
            // txtSynsproeve
            // 
            txtSynsproeve.Location = new Point(12, 287);
            txtSynsproeve.Name = "txtSynsproeve";
            txtSynsproeve.Size = new Size(245, 27);
            txtSynsproeve.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(118, 20);
            label1.TabIndex = 5;
            label1.Text = "Opret Ny Kunde:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 52);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 6;
            label2.Text = "Fornavn";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 105);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 7;
            label3.Text = "Efternavn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 158);
            label4.Name = "label4";
            label4.Size = new Size(113, 20);
            label4.TabIndex = 8;
            label4.Text = "Telefonnummer";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 211);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 9;
            label5.Text = "Email";
            // 
            // btnOpretKunde
            // 
            btnOpretKunde.Location = new Point(154, 320);
            btnOpretKunde.Name = "btnOpretKunde";
            btnOpretKunde.Size = new Size(103, 29);
            btnOpretKunde.TabIndex = 10;
            btnOpretKunde.Text = "Opret Kunde";
            btnOpretKunde.UseVisualStyleBackColor = true;
            btnOpretKunde.Click += btnOpretKunde_Click;
            // 
            // lstKunder
            // 
            lstKunder.FormattingEnabled = true;
            lstKunder.Location = new Point(263, 52);
            lstKunder.Name = "lstKunder";
            lstKunder.Size = new Size(831, 264);
            lstKunder.TabIndex = 11;
            lstKunder.SelectedIndexChanged += lstKunder_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 264);
            label6.Name = "label6";
            label6.Size = new Size(175, 20);
            label6.TabIndex = 12;
            label6.Text = "Kommentar til Synsprøve";
            // 
            // txtSoeg
            // 
            txtSoeg.Location = new Point(819, 343);
            txtSoeg.Name = "txtSoeg";
            txtSoeg.Size = new Size(273, 27);
            txtSoeg.TabIndex = 13;
            // 
            // btnSoeg
            // 
            btnSoeg.Location = new Point(998, 376);
            btnSoeg.Name = "btnSoeg";
            btnSoeg.Size = new Size(94, 29);
            btnSoeg.TabIndex = 14;
            btnSoeg.Text = "Søg";
            btnSoeg.UseVisualStyleBackColor = true;
            btnSoeg.Click += btnSoeg_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(819, 319);
            label7.Name = "label7";
            label7.Size = new Size(146, 20);
            label7.TabIndex = 15;
            label7.Text = "Søg i Kundekartotek:";
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(12, 411);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(245, 27);
            txtStatus.TabIndex = 16;
            // 
            // btnHentAlleKunder
            // 
            btnHentAlleKunder.Location = new Point(263, 20);
            btnHentAlleKunder.Name = "btnHentAlleKunder";
            btnHentAlleKunder.Size = new Size(132, 29);
            btnHentAlleKunder.TabIndex = 17;
            btnHentAlleKunder.Text = "Vis Alle Kunder";
            btnHentAlleKunder.UseVisualStyleBackColor = true;
            btnHentAlleKunder.Click += btnHentAlleKunder_Click;
            // 
            // btnSletKunde
            // 
            btnSletKunde.Location = new Point(998, 411);
            btnSletKunde.Name = "btnSletKunde";
            btnSletKunde.Size = new Size(94, 29);
            btnSletKunde.TabIndex = 18;
            btnSletKunde.Text = "Slet Kunde";
            btnSletKunde.UseVisualStyleBackColor = true;
            btnSletKunde.Click += btnSletKunde_Click;
            // 
            // btnTilbage
            // 
            btnTilbage.Location = new Point(946, 20);
            btnTilbage.Name = "btnTilbage";
            btnTilbage.Size = new Size(146, 29);
            btnTilbage.TabIndex = 19;
            btnTilbage.Text = "Tilbage til Forsiden";
            btnTilbage.UseVisualStyleBackColor = true;
            btnTilbage.Click += btnTilbage_Click;
            // 
            // lstOrdrehistorik
            // 
            lstOrdrehistorik.FormattingEnabled = true;
            lstOrdrehistorik.Location = new Point(263, 338);
            lstOrdrehistorik.Name = "lstOrdrehistorik";
            lstOrdrehistorik.Size = new Size(550, 184);
            lstOrdrehistorik.TabIndex = 20;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(262, 318);
            label8.Name = "label8";
            label8.Size = new Size(105, 20);
            label8.TabIndex = 21;
            label8.Text = "Ordre Historik:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 388);
            label9.Name = "label9";
            label9.Size = new Size(52, 20);
            label9.TabIndex = 22;
            label9.Text = "Status:";
            // 
            // btnRydKunder
            // 
            btnRydKunder.Location = new Point(401, 20);
            btnRydKunder.Name = "btnRydKunder";
            btnRydKunder.Size = new Size(94, 29);
            btnRydKunder.TabIndex = 23;
            btnRydKunder.Text = "Ryd Kunder";
            btnRydKunder.UseVisualStyleBackColor = true;
            btnRydKunder.Click += btnRydKunder_Click;
            // 
            // Kundekartotek
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1106, 555);
            Controls.Add(btnRydKunder);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(lstOrdrehistorik);
            Controls.Add(btnTilbage);
            Controls.Add(btnSletKunde);
            Controls.Add(btnHentAlleKunder);
            Controls.Add(txtStatus);
            Controls.Add(label7);
            Controls.Add(btnSoeg);
            Controls.Add(txtSoeg);
            Controls.Add(label6);
            Controls.Add(lstKunder);
            Controls.Add(btnOpretKunde);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSynsproeve);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefon);
            Controls.Add(txtEfternavn);
            Controls.Add(txtFornavn);
            Name = "Kundekartotek";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFornavn;
        private TextBox txtEfternavn;
        private TextBox txtTelefon;
        private TextBox txtEmail;
        private TextBox txtSynsproeve;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnOpretKunde;
        private ListBox lstKunder;
        private Label label6;
        private TextBox txtSoeg;
        private Button btnSoeg;
        private Label label7;
        private TextBox txtStatus;
        private Button btnHentAlleKunder;
        private Button btnSletKunde;
        private Button btnTilbage;
        private ListBox lstOrdrehistorik;
        private Label label8;
        private Label label9;
        private Button btnRydKunder;
    }
}
