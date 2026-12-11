using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SynsPunktApS_Final.BLL;
using SynsPunktApS_Final.Modeller;
using SynsPunktApS_Final.UI;

namespace SynsPunktApS_Final.UI
{
    public partial class Salgsoversigt : Form
    {
        private readonly KundeBLL _kundeBLL = new KundeBLL();
        private readonly VareBLL _vareBLL = new VareBLL();
        private readonly OrdreBLL _ordreBLL = new OrdreBLL();

        private List<Kunde> _kunder = new List<Kunde>();
        private List<Vare> _varer = new List<Vare>();
        private List<Ordrelinje> _kurvLinjer = new List<Ordrelinje>();
        private List<Ordre> _ordrer = new List<Ordre>();
        private List<int> _afsluttedeOrdreIDer = new List<int>();
        public Salgsoversigt()
        {
            InitializeComponent();
            IndlaesData();
            OpdaterKurvVisning();
        }

        private void IndlaesData()
        {
            //Hent kunder til Combobox
            _kunder = _kundeBLL.HentAlleKunder();
            cmbKunder.Items.Clear();
            foreach (Kunde kunde in _kunder)
            {
                string navn = (kunde.Fornavn ?? "") + " " + (kunde.Efternavn ?? "");
                cmbKunder.Items.Add(kunde.KundeID + " - " + navn.Trim());
            }
            if (cmbKunder.Items.Count > 0)
            {
                cmbKunder.SelectedIndex = 0;
            }

            //Hent Varer til Combobox
            _varer = _vareBLL.HentAlleVarer();
            cmbVarer.Items.Clear();
            foreach (Vare vare in _varer)
            {
                string vareTekst = vare.VareID + " - " + (vare.Navn ?? "") + " (" + vare.Pris.ToString("0.00") + " kr.)";
                cmbVarer.Items.Add(vareTekst);
            }
            if (cmbVarer.Items.Count > 0)
            {
                cmbVarer.SelectedIndex = 0;
            }
            //Hent eksisterende ordrer til salgsoversigten.
            OpdaterOrdreOversigt();
        }

        private void btnTilfoejVare_Click(object sender, EventArgs e)
        {
            if (cmbVarer.SelectedIndex < 0 || cmbVarer.SelectedIndex >= _varer.Count)
            {
                txtStatus.Text = "Vælg en vare først.";
                return;
            }
            Vare valgtVare = _varer[cmbVarer.SelectedIndex];
            int antal = (int)nudAntal.Value;

            if (antal <= 0)
            {
                txtStatus.Text = "Antal skal være mindst 1.";
                return;
            }

            //Tjek om varen allerede ligger i kurven.
            Ordrelinje eksisterendeLinje = null;
            foreach (Ordrelinje linje in _kurvLinjer)
            {
                if (linje.VareID == valgtVare.VareID)
                {
                    eksisterendeLinje = linje;
                    break;
                }
            }

            if (eksisterendeLinje != null)
            {
                eksisterendeLinje.ValgtVare = valgtVare;
                eksisterendeLinje.Antal += antal;
                eksisterendeLinje.Linjepris = eksisterendeLinje.Antal * valgtVare.Pris;
            }
            else
            {
                Ordrelinje nyLinje = new Ordrelinje();
                nyLinje.ValgtVare = valgtVare;
                nyLinje.VareID = valgtVare.VareID;
                nyLinje.Antal = antal;
                nyLinje.Linjepris = nyLinje.Antal * valgtVare.Pris;
                _kurvLinjer.Add(nyLinje);
            }
            nudAntal.Value = 1;
            txtStatus.Text = "Tilføjede " + antal + "stk. af " + (valgtVare.Navn ?? "vare") + ".";
            OpdaterKurvVisning();
        }

        private void btnFjernLinje_Click(object sender, EventArgs e)
        {
            int valgtIndex = lstOrdrelinjer.SelectedIndex;
            if (valgtIndex < 0 || valgtIndex >= _kurvLinjer.Count)
            {
                txtStatus.Text = "Vælg en ordrer fra listen for at fjerne den.";
                return;
            }
            _kurvLinjer.RemoveAt(valgtIndex);
            txtStatus.Text = "Ordren er fjernet fra listen.";
            OpdaterKurvVisning();
        }

        private void btnGennemfoerSalg_Click(object sender, EventArgs e)
        {
            if (cmbKunder.SelectedIndex < 0 || cmbKunder.SelectedIndex >= _kunder.Count)
            {
                txtStatus.Text = "Vælg en kunde før salget kan gennemføres.";
                return;
            }

            if (_kurvLinjer.Count == 0)
            {
                txtStatus.Text = "Der er ikke tilføjet varer til bestillingen.";
                return;
            }
            Kunde valgtKunde = _kunder[cmbKunder.SelectedIndex];
            decimal total = BeregnTotal();

            Ordre nyOrdre = new Ordre();
            nyOrdre.KundeID = valgtKunde.KundeID;
            nyOrdre.OrdreDato = DateTime.Now;
            nyOrdre.SamletPris = total;
            nyOrdre.Linjer = _kurvLinjer;


            try
            {
                _ordreBLL.OpretOrdre(nyOrdre);

                _kurvLinjer = new List<Ordrelinje>();
                OpdaterKurvVisning();
                IndlaesData();
                txtStatus.Text = "Salg gennemført og bestilling oprettet (" + total.ToString("0.00") + " kr.).";
            }
            catch (Exception ex)
            {
                txtStatus.Text = "Fejl ved salg" + ex.Message;
            }
        }

        private void btnTilbage_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private decimal BeregnTotal()
        {
            decimal sum = 0m;
            foreach (Ordrelinje linje in _kurvLinjer)
            {
                sum += linje.Antal * linje.Linjepris;
            }
            return sum;
        }

        private string FindVareNavn(int vareID)
        {
            foreach (Vare vare in _varer)
            {
                if (vare.VareID == vareID)
                {
                    return vare.Navn ?? ("Vare #" + vareID);
                }
            }
            return "Vare #" + vareID;
        }

        private void OpdaterKurvVisning()
        {
            lstOrdrelinjer.Items.Clear();
            decimal total = 0m;

            foreach (Ordrelinje linje in _kurvLinjer)
            {
                string vareNavn = FindVareNavn(linje.VareID);
                decimal linjeSum = linje.Antal * linje.Linjepris;
                total += linjeSum;

                string tekst = vareNavn + " | Antal: " + linje.Antal
                    + " | á " + linje.Linjepris.ToString("0.00") + " kr."
                    + " | Linje: " + linjeSum.ToString("0.00") + " kr.";
                lstOrdrelinjer.Items.Add(tekst);
            }
            txtTotalPris.Text = "Total: " + total.ToString("0.00") + " kr.";
        }
        private bool ErOrdreAfsluttet(int ordreID)
        {
            foreach (int id in _afsluttedeOrdreIDer)
            {
                if (id == ordreID)
                {
                    return true;
                }
            }
            return false;
        }
        private int? HentValgtOrdreIDFraListe()
        {
            int vistIndex = 0;
            foreach (Ordre ordre in _ordrer)
            {
                if (!ErOrdreAfsluttet(ordre.OrdreID))
                {
                    if (vistIndex == lstOrdrer.SelectedIndex)
                    {
                        return ordre.OrdreID;
                    }
                    vistIndex++;
                }
            }
            return null;
        }

        private void OpdaterOrdreOversigt()
        {
            _ordrer = _ordreBLL.HentAlleOrdrer();
            lstOrdrer.Items.Clear();

            foreach (Ordre ordre in _ordrer)
            {
                if (ErOrdreAfsluttet(ordre.OrdreID))
                {
                    continue;
                }
                string linje = "Ordre #" + ordre.OrdreID
                    + " | KundeID: " + ordre.KundeID
                    + " | " + ordre.OrdreDato.ToShortDateString()
                    + " | Total: " + ordre.SamletPris.ToString("0.00") + " kr.";
                lstOrdrer.Items.Add(linje);
            }
        }

        private void btnAfslutBestilling_Click(object sender, EventArgs e)
        {
            if (lstOrdrer.SelectedIndex < 0)
            {
                txtStatus.Text = "Vælg en bestilling i listen først.";
                return;
            }

            int? valgtOrdreID = HentValgtOrdreIDFraListe();
            if (valgtOrdreID == null)
            {
                txtStatus.Text = "Kunne ikke finde den valgte bestilling.";
                return;
            }

            DialogResult svar = MessageBox.Show(
                "Er du sikker på, at du ønsker at afslutte bestilling #" + valgtOrdreID.Value + "?",
                "Bekræft afslutning",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );

            _afsluttedeOrdreIDer.Add(valgtOrdreID.Value);
            OpdaterOrdreOversigt();
            txtStatus.Text = "Bestilling #" + valgtOrdreID.Value + " er fjernet fra igangværende bestillinger.";
        }
    }
}
