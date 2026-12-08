using System;
using System.Collections.Generic;
using System.Text;

namespace SynsPunktApS_Final.Modeller
{
    public class Vare
    {
        public int VareID { get; set; }
        public string Navn { get; set; }
        public decimal Pris {  get; set; }
        public string Varetype { get; set; }
        public int Lagerantal { get; set; }

        public Vare()
        {
            Navn = "";
            Varetype = "";
        }

        public Vare(int vareID, string navn, decimal pris, string varetype, int lagerantal)
        {
            VareID = vareID;
            Navn = navn;
            Pris = pris;
            Varetype = varetype;
            Lagerantal = lagerantal;
        }
    }
}
