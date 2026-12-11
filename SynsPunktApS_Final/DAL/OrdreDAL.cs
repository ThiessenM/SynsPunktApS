using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SynsPunktApS_Final.Modeller;

//Ordre + Ordrelinje Database laget.
//Her trækker vi dataen ned fra Databasen.

namespace SynsPunktApS_Final.DAL
{
    public class OrdreDAL
    {
        private string connectionString = @"Server=.\SQLEXPRESS;Database=SynsPunktApS;Trusted_Connection=True;TrustServerCertificate=True;";

        public int OpretOrdre(Ordre ordre)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string sqlOrdre = @"INSERT INTO Ordre (KundeID, OrdreDato, SamletPris, Forventetlevering)
                                        VALUES (@KundeID, @OrdreDato, @SamletPris, @Forventetlevering);
                                        SELECT CAST(SCOPE_IDENTITY() AS int);";

                    SqlCommand cmdOrdre = new SqlCommand(sqlOrdre, conn, transaction);
                    cmdOrdre.Parameters.AddWithValue("KundeID", ordre.KundeID);
                    cmdOrdre.Parameters.AddWithValue("OrdreDato", ordre.OrdreDato);
                    cmdOrdre.Parameters.AddWithValue("SamletPris", ordre.SamletPris);
                    cmdOrdre.Parameters.AddWithValue("Forventetlevering", ordre.Forventetlevering);

                    int nytOrdreID = Convert.ToInt32(cmdOrdre.ExecuteScalar());
                    ordre.OrdreID = nytOrdreID;

                    string sqlLinje = @"INSERT INTO Ordrelinje (OrdreID, VareID, Antal, Glaskategori, Linjepris)
                                        VALUES (@OrdreID, @VareID, @Antal, @Glaskategori, @Linjepris);";

                    foreach (Ordrelinje linje in ordre.Linjer)
                    {
                        SqlCommand cmdLinje = new SqlCommand(sqlLinje, conn, transaction);
                        cmdLinje.Parameters.AddWithValue("@OrdreID", nytOrdreID);
                        cmdLinje.Parameters.AddWithValue("@VareID", linje.VareID);
                        cmdLinje.Parameters.AddWithValue("@Antal", linje.Antal);
                        cmdLinje.Parameters.AddWithValue("@Glaskategori", linje.Glaskategori);
                        cmdLinje.Parameters.AddWithValue("@Linjepris", linje.Linjepris);
                    }

                    transaction.Commit();
                    return nytOrdreID;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<Ordre> HentAlleOrdrer()
        {
            List<Ordre> ordrer = new List<Ordre>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT OrdreID, KundeID, OrdreDato, SamletPris, Forventetlevering FROM Ordre";
                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Ordre o = new Ordre();
                        o.OrdreID = Convert.ToInt32(reader["OrdreID"]);
                        o.KundeID = Convert.ToInt32(reader["KundeID"]);
                        o.OrdreDato = Convert.ToDateTime(reader["OrdreDato"]);
                        o.SamletPris = Convert.ToDecimal(reader["SamletPris"]);
                        o.Forventetlevering = Convert.ToDateTime(reader["Forventetlevering"]);

                        ordrer.Add(o);
                    }
                }
            }
            return ordrer;
        }
        public List<Ordre> HentAlleOrdrerForKunde(int kundeID)
        {
            List<Ordre> ordrer = new List<Ordre>();

            using (SqlConnection conn = new SqlConnection(connectionString))
                {
                string sql = @"SELECT DISTINCT o.OrdreID, o.KundeID, o.OrdreDato, o.SamletPris, o.Forventetlevering 
                               FROM Ordrelinje ol
                               INNER JOIN Ordre o ON ol.OrdreID = o.OrdreID
                               WHERE o.KundeID = @KundeID;";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@KundeID", kundeID);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Ordre o = new Ordre();
                        o.OrdreID = Convert.ToInt32(reader["OrdreID"]);
                        o.KundeID = Convert.ToInt32(reader["KundeID"]);
                        o.OrdreDato = Convert.ToDateTime(reader["OrdreDato"]);
                        o.SamletPris = Convert.ToDecimal(reader["SamletPris"]);
                        o.Forventetlevering = Convert.ToDateTime(reader["Forventetlevering"]);

                        ordrer.Add(o);
                    }
                }

            }
            return ordrer;
        }
    }
}
