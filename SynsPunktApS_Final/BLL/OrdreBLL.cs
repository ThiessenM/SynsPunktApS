using System;
using System.Collections.Generic;
using SynsPunktApS_Final.DAL;
using SynsPunktApS_Final.Modeller;

//Sikrer at en ordre mindst har én ordrelinje, beregner/opdaterer SamletPris,
//gemmer ordren via OrdreDAL samt nedskriver lagerantallet via. VareDAL.

namespace SynsPunktApS_Final.BLL
{
    public class OrdreBLL
    {
        private OrdreDAL ordreDAL = new OrdreDAL();
        private VareBLL vareBLL = new VareBLL();

        public List<Ordre> HentAlleOrdrer()
        {
            return ordreDAL.HentAlleOrdrer();
        }
        public int OpretOrdre(Ordre ordre)
        {
            if (ordre == null)
            {
                throw new ArgumentNullException(nameof(ordre), "Ordren må ikke være tom!");
            }
            if (ordre.KundeID <= 0)
            {
                throw new ArgumentException("Der skal vælges en gyldig kunde!");
            }
            if (ordre.Linjer == null || ordre.Linjer.Count == 0)
            {
                throw new ArgumentException("En ordre skal indeholde mindst én ordrelinje");
            }
            foreach(Ordrelinje linje in ordre.Linjer)
                {
                if (linje.VareID <= 0)
                {
                    throw new ArgumentException("Alle ordrelinjer skal have en gyldig vare!");
                }
                if (linje.Antal <= 0)
                {
                    throw new ArgumentException("Antal på en ordrelinje skal være større end 0!");
                }
                if (linje.Linjepris < 0m)
                {
                    throw new ArgumentException("Linjepris må ikke være negativ!!");
                }
            }

            ordre.BeregnSamletPris();
            int nytOrdreID = ordreDAL.OpretOrdre(ordre);

            foreach (Ordrelinje linje in ordre.Linjer)
            {
                vareBLL.TraekFraLager(linje.VareID, linje.Antal);
            }
            return nytOrdreID;
        }

        public List<Ordre> HentOrdrerForKunde(int kundeID)
        {
            if (kundeID <= 0)
            {
                return new List<Ordre>();
            }
            return ordreDAL.HentAlleOrdrerForKunde(kundeID);
        }

    }
}
//Vi gør brug af en almindelig foreach-løkke, til at sikre
//at hver linje har et gyldigt antal og linjepris,
//kalder vores ordre, beregnsamletpris,
//gemmer ordren og opdaterer lageret for hver ordrelinje.