using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SatışUygulaması.DB
{
    public class DbSatis : DataBase
    {
        public void SatisEkle(SatisDb Satis)
        {
            string sorgu = "INSERT INTO SatisTable (islemNo, UrunAd, Barkod, UrunGrup, Birim, AlisFiyati, SatisFiyati, Miktar, Toplam, KdvTutari, OdemeSekli, iade, Tarih, Kullanici) " +
                "VALUES (@islemNo, @UrunAd, @Barkod, @UrunGrup, @Birim, @AlisFiyati, @SatisFiyati, @Miktar, @Toplam, @KdvTutari, @OdemeSekli, @iade, @Tarih, @Kullanici)";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                cmd.Parameters.AddWithValue("@islemNo", Satis.islemNo);
                cmd.Parameters.AddWithValue("@UrunAd", Satis.UrunAd);
                cmd.Parameters.AddWithValue("@Barkod", Satis.Barkod);
                cmd.Parameters.AddWithValue("@UrunGrup", Satis.UrunGrup != null ? Satis.UrunGrup : "DBNull.Value");
                cmd.Parameters.AddWithValue("@Birim", Satis.Birim);
                cmd.Parameters.AddWithValue("@AlisFiyati", Satis.AlisFiyati);
                cmd.Parameters.AddWithValue("@SatisFiyati", Satis.SatisFiyati);
                cmd.Parameters.AddWithValue("@Miktar", Satis.Miktar);
                cmd.Parameters.AddWithValue("@Toplam", Satis.Toplam);
                cmd.Parameters.AddWithValue("@KdvTutari", Satis.KdvTutari);
                cmd.Parameters.AddWithValue("@OdemeSekli", Satis.OdemeSekli);
                cmd.Parameters.AddWithValue("@iade", Satis.iade);
                cmd.Parameters.AddWithValue("@Tarih", Satis.Tarih);
                cmd.Parameters.AddWithValue("@Kullanici", Satis.Kullanici != null ? Satis.Kullanici : "DBNull.Value");

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
    }
}
