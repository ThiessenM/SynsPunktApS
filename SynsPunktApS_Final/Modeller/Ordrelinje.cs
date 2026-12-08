using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SynsPunktApS_Final.Modeller
{
    public class Ordrelinje
    {
        public int OrdrelinjeID {  get; set; }
        public int OrdreID { get; set; }
        public int VareID { get; set; }
        public Vare? ValgtVare { get; set; } //En proberty i ordrelinjen, der holder styr på vare-objektet (fx et bestemt brillestel)
        public int Antal {  get; set; }
        public string Glaskategori { get; set; }
        public decimal Linjepris { get; set; }

        public Ordrelinje()
        {
            Glaskategori = "";
            Antal = 1;
        }

        public Ordrelinje(Vare valgtVare, int antal, string glaskategori = "")
        {
            ValgtVare = valgtVare;
            VareID = valgtVare != null ? valgtVare.VareID : 0; //beskytter mod nedbrud i tilfælde af at valgt vare er nul.
            Antal = antal;
            Glaskategori = glaskategori;
            Linjepris = BeregnLinjePris();
        }

        public decimal BeregnLinjePris()
        {
            if (ValgtVare == null)
            {
                return 0m;
            }
            Linjepris = ValgtVare.Pris * Antal;
            return Linjepris;
        }
    }
}
