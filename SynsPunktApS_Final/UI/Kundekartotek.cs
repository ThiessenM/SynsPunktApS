using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SynsPunktApS_Final.UI;
using SynsPunktApS_Final.Modeller;
using SynsPunktApS_Final.BLL;

namespace SynsPunktApS_Final.UI
{
    public partial class Kundekartotek : Form
    {
        private KundeBLL _kundeBLL = new KundeBLL(); //Oprettes så alle metoder på formen bruger samme kundeliste.
        private int _valgtKundeID = 0;
        private OrdreBLL _ordreBLL = new OrdreBLL();
        public Kundekartotek()
        {
            InitializeComponent();
            lstOrdrehistorik.Items.Clear();
            lstOrdrehistorik.Visible = false;
            //VisKunderIListe(_kundeBLL.HentAlleKunder()); //startkunderne vises med det samme
        }
        private void VisKunderIListe(List<Kunde> kunder) //En hjælpemetode der rydder lstkunder og sætter alle kunderne ind med en foreach-løkke
        {
            lstKunder.Items.Clear();

            foreach (Kunde kunde in kunder)
            {
                string linje = kunde.KundeID + " - " + (kunde.Fornavn ?? "") + " " + (kunde.Efternavn ?? "")
                    + " | Tlf:" + (kunde.Telefon ?? "")
                    + " | Email:" + (kunde.Email ?? "")
                    + " | Kommentar:" + (kunde.Synsproeve ?? "");

                lstKunder.Items.Add(linje);
            }
        }
        private void btnOpretKunde_Click(object sender, EventArgs e)
        {
            string resultat = _kundeBLL.OpretKunde(
                txtFornavn.Text,
                txtEfternavn.Text,
                txtTelefon.Text,
                txtEmail.Text,
                txtSynsproeve.Text
                );

            if (resultat == "OK")
            {
                txtStatus.Text = "Kunden er oprettet.";

                txtFornavn.Clear();
                txtEfternavn.Clear();
                txtTelefon.Clear();
                txtEmail.Clear();
                txtSynsproeve.Clear();

                //VisKunderIListe(_kundeBLL.HentAlleKunder());
            }
            else
            {
                txtStatus.Text = resultat;
            }
        }

        private void btnSoeg_Click(object sender, EventArgs e)
        {
            string soegeKriterie = txtSoeg.Text.Trim();
            List<Kunde> fundneKunder = _kundeBLL.SoegKunder(soegeKriterie);
            VisKunderIListe(fundneKunder);

            if (fundneKunder.Count == 0)
            {
                txtStatus.Text = "Kunde ikke fundet.";
                MessageBox.Show("Kunde ikke fundet!");
            }
            else
            {
                txtStatus.Text = "Viser " + fundneKunder.Count + " kunde(r).";

                if (fundneKunder.Count == 1)
                {
                    lstKunder.SelectedIndex = 0;
                }
            }
        }
        private void btnHentAlleKunder_Click(object sender, EventArgs e)
        {
            VisKunderIListe(_kundeBLL.HentAlleKunder());
        }

        private void btnSletKunde_Click(object sender, EventArgs e)
        {
            if (lstKunder.SelectedItem == null)
            {
                txtStatus.Text = "Vælg en kunde på listen først.";
                return;
            }

            DialogResult svar = MessageBox.Show(
                "Er du sikker på, at du ønsker at slette den valgte kunde?",
                "Bekræft sletning",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

            if (svar != DialogResult.Yes)
            {
                txtStatus.Text = "Sletning annulleret.";
            }

            string valgtTekst = lstKunder.SelectedItem.ToString() ?? "";
            string[] dele = valgtTekst.Split('-');
            int kundeID = Convert.ToInt32(dele[0].Trim());

            _kundeBLL.SletKunde(kundeID);
            lstKunder.Items.Remove(lstKunder.SelectedItem);
            txtStatus.Text = "Kunden er slettet.";
        }

        private void lstKunder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstKunder.SelectedItem == null)
            {
                _valgtKundeID = 0;
                lstOrdrehistorik.Items.Clear();
                lstOrdrehistorik.Visible = false;
                return;
            }

            string valgtTekst = lstKunder.SelectedItem.ToString() ?? "";
            string[] dele = valgtTekst.Split('-');
            _valgtKundeID = Convert.ToInt32(dele[0].Trim());

            txtStatus.Text = "Valgt kundeID: " + _valgtKundeID;
            OpdaterOrdreHistorik(-_valgtKundeID);
        }

        private void btnTilbage_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpdaterOrdreHistorik(int kundeID)
        {
            lstOrdrehistorik.Items.Clear();
            lstOrdrehistorik.Visible = true;

            List<Ordre> kundeOrdrer = _ordreBLL.HentOrdrerForKunde(kundeID);
            if (kundeOrdrer.Count == 0)
            {
                lstOrdrehistorik.Items.Add("Ingen tidligere ordrer for valgte kunde.");
                return;
            }
            foreach (Ordre ordre in kundeOrdrer)
            {
                string linje = "Ordre #" + ordre.OrdreID
                    + " | Dato: " + ordre.OrdreDato.ToShortDateString()
                    + " | Samlet Pris: " + ordre.SamletPris.ToString("0.00") + " kr.";

                lstOrdrehistorik.Items.Add(linje);
            }
        }
        private void RydAlleFelter()
        {
            txtSoeg.Clear();
            lstKunder.Items.Clear();
            _valgtKundeID = 0;

            lstOrdrehistorik.Items.Clear();
            lstOrdrehistorik.Visible = false;

            txtStatus.Text = "Alle felter er ryddet.";
        }

        private void btnRydKunder_Click(object sender, EventArgs e)
        {
            RydAlleFelter();
        }
    }
}
