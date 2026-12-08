using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SynsPunktApS_Final.Modeller;

namespace SynsPunktApS_Final.DAL
{
    public class KundeDAL
    {
        private string _connectionString = @"Server=localhost\SQLEXPRESS;Database=SynsPunktApS;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<Kunde> HentAlleKunder()
        {
            List<Kunde> kunder = new List<Kunde>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT KundeID, Fornavn, Efternavn, Telefonnummer, Email, Synsproeve FROM Kunde";
                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Kunde kunde = new Kunde
                        {
                            KundeID = Convert.ToInt32(reader["KundeID"]),
                            Fornavn = reader["Fornavn"].ToString(),
                            Efternavn = reader["Efternavn"].ToString(),
                            Telefon = reader["Telefonnummer"].ToString(),
                            Email = reader["Email"].ToString(),
                            Synsproeve = reader["Synsproeve"].ToString()
                        };

                        kunder.Add(kunde);
                    }
                }
            }

            return kunder;
        }

        public void OpretKunde(Kunde nyKunde)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Kunde (Fornavn, Efternavn, Telefonnummer, Email, Synsproeve) 
                                VALUES (@Fornavn, @Efternavn, @Telefonnummer, @Email, @Synsproeve)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Fornavn", nyKunde.Fornavn);
                cmd.Parameters.AddWithValue("@Efternavn", nyKunde.Efternavn);
                cmd.Parameters.AddWithValue("@Telefonnummer", nyKunde.Telefon);
                cmd.Parameters.AddWithValue("@Email", nyKunde.Email);
                cmd.Parameters.AddWithValue("@Synsproeve", nyKunde.Synsproeve);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<Kunde> SoegKunder(string soegetekst)
        {
            List<Kunde> fundneKunder = new List<Kunde>();

            if (string.IsNullOrWhiteSpace(soegetekst))
            {
                return HentAlleKunder();
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"SELECT KundeID, Fornavn, Efternavn, Telefonnummer, Email, Synsproeve FROM Kunde
                                WHERE (Fornavn + ' ' + Efternavn) LIKE @Soeg OR Telefonnummer LIKE @Soeg";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Soeg", "%" + soegetekst.Trim() + "%");

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Kunde kunde = new Kunde
                        {
                            KundeID = Convert.ToInt32(reader["KundeID"]),
                            Fornavn = reader["Fornavn"].ToString(),
                            Efternavn = reader["Efternavn"].ToString(),
                            Telefon = reader["Telefonnummer"].ToString(),
                            Email = reader["Email"].ToString(),
                            Synsproeve = reader["Synsproeve"].ToString()
                        };
                        fundneKunder.Add(kunde);
                    }
                }
            }
            return fundneKunder;
        }
        public void SletKunde(int kundeID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Kunde WHERE KundeID = @KundeID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@KundeID", kundeID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}





