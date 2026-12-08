using System;
using System.Collections.Generic;
using System.Text;

namespace SynsPunktApS_Final.Modeller
{
    //Her har vi oprettet klassen for "Kunde"
    public class Kunde
    {
        public int KundeID { get; set; }
        public string Fornavn { get; set; }
        public string Efternavn { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Synsproeve { get; set; }
    }
}
