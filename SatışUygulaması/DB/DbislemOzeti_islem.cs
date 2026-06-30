using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SatışUygulaması.DB
{
    public class DbislemOzeti_islem:DataBase
    {
        public void KayitEkle(islemOzetiDb islemOzeti)
        {
            string sorgu = "INSERT INTO islemOzetiTable (islemNo,iade,OdemeSekli,Nakit,Kart,Gelir,Gider,AlisFiyatToplam,Aciklama,Tarih,Kullanici) VALUES " +
                           "(@islemNo,@iade,@OdemeSekli,@Nakit,@Kart,@Gelir,@Gider,@AlisFiyatToplam,@Aciklama,@Tarih,@Kullanici)";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                cmd.Parameters.AddWithValue("@islemNo", islemOzeti.islemNo);
                cmd.Parameters.AddWithValue("@iade", islemOzeti.iade);
                cmd.Parameters.AddWithValue("@OdemeSekli", islemOzeti.odemeSekli);
                cmd.Parameters.AddWithValue("@Nakit", islemOzeti.nakit);
                cmd.Parameters.AddWithValue("@Kart", islemOzeti.kart);
                cmd.Parameters.AddWithValue("@Gelir", islemOzeti.gelir);
                cmd.Parameters.AddWithValue("@Gider", islemOzeti.gider);
                cmd.Parameters.AddWithValue("@AlisFiyatToplam", islemOzeti.alisFiyatToplam);
                cmd.Parameters.AddWithValue("@Aciklama", islemOzeti.aciklama);
                cmd.Parameters.AddWithValue("@Tarih", islemOzeti.tarih);
                cmd.Parameters.AddWithValue("@Kullanici", islemOzeti.kullanici);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        public List<islemOzetiDb> RaporSorgula()
        {
            List<islemOzetiDb> Rapor = new List<islemOzetiDb>();
            string sorgu = "SELECT * FROM islemOzetiTable";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        islemOzetiDb rapor = new islemOzetiDb()
                        {
                            islemNo = Convert.ToInt32(reader["islemNo"].ToString()),
                            iade = bool.Parse(reader["iade"].ToString()),
                            odemeSekli = reader["odemeSekli"].ToString(),
                            nakit= float.Parse(reader["Nakit"].ToString()),
                            kart = float.Parse(reader["Kart"].ToString()),
                            gelir = bool.Parse(reader["Gelir"].ToString()),
                            gider = bool.Parse(reader["Gider"].ToString()),
                            alisFiyatToplam = float.Parse(reader["Nakit"].ToString()),
                            aciklama = reader["Aciklama"].ToString(),
                            tarih = Convert.ToDateTime(reader["Tarih"].ToString()),
                            kullanici = reader["Kullanici"].ToString(),
                        };
                      //  double fiyat = Convert.ToDouble(reader["ToplamFiyat"].ToString());
                      Rapor.Add(rapor);
                    }
                }
                conn.Close();
            }
            return Rapor;
        }
    }
}