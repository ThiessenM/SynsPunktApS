using System;
using System.Collections.Generic;
using SynsPunktApS_Final.DAL;
using SynsPunktApS_Final.Modeller;

//Tjekker at en vare findes og at der er nok på lager, før vi trækker amtal fra.

namespace SynsPunktApS_Final.BLL
{
    public class VareBLL
    {
        private VareDAL vareDAL = new VareDAL();

        public List<Vare> HentAlleVarer()
        {
            return vareDAL.HentAlleVarer();
        }

        public Vare? HentVareEfterID(int vareID)
        {
            if (vareID <= 0)
            {
                throw new ArgumentException("VareID skal være større end 0.");
            }
            return vareDAL.HentVareEfterID(vareID);
        }

        public void TraekFraLager(int vareID, int antalDerSaelges)
        {
            if (antalDerSaelges <= 0)
            {
                throw new ArgumentException("Antal skal være større end 0.");
            }

            Vare? vare = vareDAL.HentVareEfterID(vareID);

            if (vare == null)
            {
                throw new Exception("Varen blev ikke fundet i databasen!");
            }

            if (vare.Lagerantal < antalDerSaelges)
            {
                throw new Exception("Der er ikke nok varer på lager:" + vare.Navn + ".");
            }

            int nytLagerantal = vare.Lagerantal - antalDerSaelges;
            vareDAL.OpdaterLagerantal(vareID, nytLagerantal);
        }
    }
}
