using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SynsPunktApS_Final.UI;

namespace SynsPunktApS_Final.UI
{
    public partial class ForsideForm : Form
    {
        public ForsideForm()
        {
            InitializeComponent();
        }

        private void lblOverskrift_Click(object sender, EventArgs e)
        {
            lblOverskrift.Left = (this.ClientSize.Width - lblOverskrift.Width) / 2;
        }
        //Centrere overskrifterne så det står pænt. 
        private void lblOver_Overskrift_Click(object sender, EventArgs e)
        {
            lblOver_Overskrift.Left = (this.ClientSize.Width - lblOver_Overskrift.Width) / 2;
        }

        private void btbKunder_Click(object sender, EventArgs e) //Knappen bliver koblet til vores Kundekartotek-Form.
        {
            Kundekartotek kundeForm = new Kundekartotek();
            kundeForm.ShowDialog();
        }

        private void btnSalgsoversigt_Click(object sender, EventArgs e)
        {
            //SalgsoversigtForm salgsForm = new Salgsoversigt();
            //salgsForm.ShowDialog();
            MessageBox.Show("Salgsoversigt er under opbygning.");
        }

        private void btnVarelager_Click(object sender, EventArgs e)
        {
            //VarelagerForm vareForm = new Varelager();
            //vareForm.ShowDialog();
            MessageBox.Show("Varelager er under opbygning.");
        }

        private void btnAfslut_Click(object sender, EventArgs e) //Muliggør at vi kan lukke ned for applikationen herfra
        {
            Application.Exit();
        }
    }
}
