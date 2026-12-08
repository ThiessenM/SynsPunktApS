using System;
using System.Collections.Generic;
using System.Text;

namespace SynsPunktApS_Final.Modeller
{
    public class Ordre
    {
        public int OrdreID { get; set; }
        public int KundeID { get; set; }
        public DateTime OrdreDato { get; set; }
        public decimal SamletPris { get; set; }
        public DateTime Forventetlevering { get; set; }
        public List<Ordrelinje> Linjer {  get; set; }

        public Ordre()
        {
            OrdreDato = DateTime.Now;
            Forventetlevering = DateTime.Now;
            Linjer = new List<Ordrelinje> ();
        }

        public Ordre(int kundeID)
        {
            KundeID = kundeID;
            OrdreDato = DateTime.Now;
            Forventetlevering = DateTime.Now;
            Linjer = new List<Ordrelinje>();
        }

        public decimal BeregnSamletPris()
        {
            decimal total = 0m;

            foreach (Ordrelinje linje in Linjer)
            {
                total += linje.BeregnLinjePris();
            }

            SamletPris=total;
            return SamletPris;
        }
    }
}
