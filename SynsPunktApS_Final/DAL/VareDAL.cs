using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using Microsoft.Data.SqlClient;
using SynsPunktApS_Final.Modeller;

//Varelager Database laget.
//Her trækker vi dataen ned fra Varelageret.

namespace SynsPunktApS_Final.DAL
{
    public class VareDAL
    {
        private string ConnectionString = @"Server=.\SQLEXPRESS;Database=SynsPunktApS;Trusted_Connection=True;TrustServerCertificate=True;";
        public List<Vare> HentAlleVarer()
        {
            List<Vare> varer = new List<Vare>();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sql = "SELECT VareID, Navn, Pris, Varetype, Lagerantal FROM Varelager";
                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Vare v = new Vare();
                        v.VareID = Convert.ToInt32(reader["VareID"]);
                        v.Navn = reader["Navn"].ToString() ?? "";
                        v.Pris = Convert.ToDecimal(reader["Pris"]);
                        v.Varetype = reader["Varetype"].ToString() ?? "";
                        v.Lagerantal = Convert.ToInt32(reader["Lagerantal"]);

                        varer.Add(v);
                    }
                }
            }

            return varer;
        }
        public Vare? HentVareEfterID(int vareID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sql = "SELECT VareID, Navn, Pris, Varetype, Lagerantal FROM Varelager WHERE VareID = @VareID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@VareID", vareID);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Vare v = new Vare();
                        v.VareID = Convert.ToInt32(reader["VareID"]);
                        v.Navn = reader["Navn"].ToString() ?? "";
                        v.Pris = Convert.ToDecimal(reader["Pris"]);
                        v.Varetype = reader["Varetype"].ToString() ?? "";
                        v.Lagerantal = Convert.ToInt32(reader["Lagerantal"]);

                        return v;
                    }
                }
            }
            return null;
        }
        public void OpdaterLagerantal(int vareID, int nytLagerantal)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string sql = "UPDATE Varelager SET Lagerantal = @Lagerantal WHERE VareID = @VareID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Lagerantal", nytLagerantal);
                cmd.Parameters.AddWithValue("@VareID", vareID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}


   
  
