using System;
using System.Collections.Generic;
using System.Text;
using SynsPunktApS_Final.Modeller;
using SynsPunktApS_Final.DAL;

//Validerer kundeoplysninger (fx navn, tlfnumre, email og synsprøvekommentar), 
//sikre mod dubletter før en ny kunde oprettes og koordinerer hentning
//og opdatering af stamdata mellem UI og KundeDAL. 

namespace SynsPunktApS_Final.BLL
{
    public class KundeBLL
    {
        private KundeDAL _kundeDAL = new KundeDAL();

        public List<Kunde> HentAlleKunder()
        {
            return _kundeDAL.HentAlleKunder();
        }

        public List<Kunde> SoegKunder(string soegetekst)
        {
            return _kundeDAL.SoegKunder(soegetekst);     
        }

        public string OpretKunde(string fornavn, string efternavn, string telefon, string email, string synsproeve)
        {
            if (string.IsNullOrWhiteSpace(fornavn) || string.IsNullOrWhiteSpace(efternavn))
            {
                return "Fornavn og Efternavn skal udfyldes.";
            }

            Kunde nyKunde = new Kunde
            {
                Fornavn = fornavn.Trim(),
                Efternavn = efternavn.Trim(),
                Telefon = telefon.Trim(),
                Email = email.Trim(),
                Synsproeve = synsproeve.Trim()
            };

            _kundeDAL.OpretKunde(nyKunde);
            return "OK";
        }
        public void SletKunde(int kundeID)
        {
            _kundeDAL.SletKunde(kundeID);
        }
    }
}


