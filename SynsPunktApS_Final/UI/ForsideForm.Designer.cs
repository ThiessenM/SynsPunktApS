namespace SynsPunktApS_Final.UI
{
    partial class ForsideForm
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
            lblOverskrift = new Label();
            lblOver_Overskrift = new Label();
            btbKunder = new Button();
            btnSalgsoversigt = new Button();
            btnVarelager = new Button();
            btnAfslut = new Button();
            lnkManual = new LinkLabel();
            SuspendLayout();
            // 
            // lblOverskrift
            // 
            lblOverskrift.AutoSize = true;
            lblOverskrift.Font = new Font("Stencil", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOverskrift.ForeColor = SystemColors.ControlLightLight;
            lblOverskrift.Location = new Point(304, 109);
            lblOverskrift.Name = "lblOverskrift";
            lblOverskrift.Size = new Size(512, 71);
            lblOverskrift.TabIndex = 0;
            lblOverskrift.Text = "SynsPunkt ApS ";
            lblOverskrift.Click += lblOverskrift_Click;
            // 
            // lblOver_Overskrift
            // 
            lblOver_Overskrift.AutoSize = true;
            lblOver_Overskrift.Font = new Font("Bradley Hand ITC", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOver_Overskrift.ForeColor = Color.White;
            lblOver_Overskrift.Location = new Point(424, 66);
            lblOver_Overskrift.Name = "lblOver_Overskrift";
            lblOver_Overskrift.Size = new Size(229, 43);
            lblOver_Overskrift.TabIndex = 1;
            lblOver_Overskrift.Text = "Velkommen til";
            lblOver_Overskrift.Click += lblOver_Overskrift_Click;
            // 
            // btbKunder
            // 
            btbKunder.BackColor = Color.PaleTurquoise;
            btbKunder.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btbKunder.ForeColor = Color.Gray;
            btbKunder.Location = new Point(453, 210);
            btbKunder.Name = "btbKunder";
            btbKunder.Size = new Size(175, 50);
            btbKunder.TabIndex = 2;
            btbKunder.Text = "Kundekartotek";
            btbKunder.UseVisualStyleBackColor = false;
            btbKunder.Click += btbKunder_Click;
            // 
            // btnSalgsoversigt
            // 
            btnSalgsoversigt.BackColor = Color.PaleTurquoise;
            btnSalgsoversigt.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalgsoversigt.ForeColor = Color.Gray;
            btnSalgsoversigt.Location = new Point(453, 282);
            btnSalgsoversigt.Name = "btnSalgsoversigt";
            btnSalgsoversigt.Size = new Size(175, 50);
            btnSalgsoversigt.TabIndex = 3;
            btnSalgsoversigt.Text = "Salgsoversigt";
            btnSalgsoversigt.UseVisualStyleBackColor = false;
            btnSalgsoversigt.Click += btnSalgsoversigt_Click;
            // 
            // btnVarelager
            // 
            btnVarelager.BackColor = Color.PaleTurquoise;
            btnVarelager.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVarelager.ForeColor = Color.Gray;
            btnVarelager.Location = new Point(453, 352);
            btnVarelager.Name = "btnVarelager";
            btnVarelager.Size = new Size(175, 50);
            btnVarelager.TabIndex = 4;
            btnVarelager.Text = "Varelager";
            btnVarelager.UseVisualStyleBackColor = false;
            btnVarelager.Click += btnVarelager_Click;
            // 
            // btnAfslut
            // 
            btnAfslut.BackColor = Color.DimGray;
            btnAfslut.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAfslut.Location = new Point(453, 422);
            btnAfslut.Name = "btnAfslut";
            btnAfslut.Size = new Size(175, 50);
            btnAfslut.TabIndex = 5;
            btnAfslut.Text = "Afslut";
            btnAfslut.UseVisualStyleBackColor = false;
            btnAfslut.Click += btnAfslut_Click;
            // 
            // lnkManual
            // 
            lnkManual.AutoSize = true;
            lnkManual.Font = new Font("Arial Narrow", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkManual.LinkColor = Color.White;
            lnkManual.Location = new Point(12, 9);
            lnkManual.Name = "lnkManual";
            lnkManual.Size = new Size(102, 22);
            lnkManual.TabIndex = 6;
            lnkManual.TabStop = true;
            lnkManual.Text = "Brugermanual";
            lnkManual.LinkClicked += lnkManual_LinkClicked;
            // 
            // ForsideForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(1099, 563);
            Controls.Add(lnkManual);
            Controls.Add(btnAfslut);
            Controls.Add(btnVarelager);
            Controls.Add(btnSalgsoversigt);
            Controls.Add(btbKunder);
            Controls.Add(lblOver_Overskrift);
            Controls.Add(lblOverskrift);
            Name = "ForsideForm";
            Text = "ForsideForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOverskrift;
        private Label lblOver_Overskrift;
        private Button btbKunder;
        private Button btnSalgsoversigt;
        private Button btnVarelager;
        private Button btnAfslut;
        private LinkLabel lnkManual;
    }
}