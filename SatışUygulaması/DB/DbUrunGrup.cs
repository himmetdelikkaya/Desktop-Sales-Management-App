using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using SatışUygulaması.Entity;

namespace SatışUygulaması.DB
{
    public class DbUrunGrup:DataBase
    {
        public void UrunGrupEkle(UrunGrupDb UrunGrup)
        {
            string sorgu ="IF NOT EXISTS (SELECT * FROM UrunGrupTable WHERE UrunGrupAd = @UrunGrupAd) " +
            "BEGIN " +
            "INSERT INTO UrunGrupTable (UrunGrupAd) VALUES (@UrunGrupAd) " +
            "END";
            using (SqlCommand cmd = new SqlCommand(sorgu, conn)) {
                 cmd.Parameters.AddWithValue("@UrunGrupAd",UrunGrup.UrunGrupAd);
                 conn.Open();
                 cmd.ExecuteNonQuery();
                 conn.Close();
            }
        }

        public List<string> UrunGrupListele()
        {
            List<string> urunGrupListesi = new List<string>();
            string sorgu = "SELECT UrunGrupAd FROM UrunGrupTable";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string urunGrupAd = reader["UrunGrupAd"].ToString();
                        urunGrupListesi.Add(urunGrupAd);
                    }
                }
                conn.Close();
            }
            return urunGrupListesi;
        }
    }
}