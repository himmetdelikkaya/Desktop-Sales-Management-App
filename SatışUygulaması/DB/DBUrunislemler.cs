using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SatışUygulaması.Entity;

namespace SatışUygulaması.DB
{
    public class DBUrunislemler : DataBase
    {
        public UrunDb BarkodVarMi(string barkod)
        {
            UrunDb urun = null;
            string query = "SELECT * FROM UrunTable WHERE Barkod = @Barkod";
            cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Barkod", barkod);
            conn.Open();
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                urun = new UrunDb()
                {
                    Urun_ad = reader["Urun_ad"].ToString(),
                    Satis_fiyati = int.Parse(reader["Satis_fiyati"].ToString()),
                    Urun_id = int.Parse(reader["Urun_id"].ToString()),
                    Birim = reader["Birim"].ToString(),
                    Miktar = int.Parse(reader["Miktar"].ToString()),
                };
            }
            conn.Close();
            return urun;
        }

        public void YeniUrunOlustur(UrunDb yeniUrun) 
        {
            UrunDb urun = BarkodVarMi(yeniUrun.Barkod);
            if (urun == null)
            {
                string sorgu = "INSERT INTO UrunTable (Barkod, Urun_ad, Aciklama, Urun_grup, Alış_fiyati, Satis_fiyati, Kdv_orani, Kdv_tutari, Birim, Miktar, Tarih, Kullanici) " +
                       "VALUES (@Barkod, @Urun_ad, @Aciklama, @Urun_grup, @Alış_fiyati, @Satis_fiyati, @Kdv_orani, @Kdv_tutari, @Birim, @Miktar, @Tarih, @Kullanici)";
                cmd = new SqlCommand(sorgu, conn);
                //cmd.Parameters.AddWithValue("@Urun_id", yeniUrun.Urun_id);
                cmd.Parameters.AddWithValue("@Barkod", yeniUrun.Barkod);
                cmd.Parameters.AddWithValue("@Urun_ad", yeniUrun.Urun_ad);
                cmd.Parameters.AddWithValue("@Aciklama", yeniUrun.Aciklama);
                cmd.Parameters.AddWithValue("@Urun_grup", yeniUrun.Urun_grup);
                cmd.Parameters.AddWithValue("@Alış_fiyati", yeniUrun.Alış_fiyati);
                cmd.Parameters.AddWithValue("@Satis_fiyati", yeniUrun.Satis_fiyati);
                cmd.Parameters.AddWithValue("@Kdv_orani", yeniUrun.Kdv_orani);
                cmd.Parameters.AddWithValue("@Kdv_tutari", yeniUrun.Kdv_tutari);
                cmd.Parameters.AddWithValue("@Birim", yeniUrun.Birim);
                cmd.Parameters.AddWithValue("@Miktar", yeniUrun.Miktar);
                cmd.Parameters.AddWithValue("@Tarih", yeniUrun.Tarih);
                cmd.Parameters.AddWithValue("@Kullanici", yeniUrun.Kullanici);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            else { System.Windows.Forms.MessageBox.Show("Urun Mevcut");}   
        }
        public List<UrunDb> StokUrunler()
        {
            List<UrunDb> list = new List<UrunDb>();
            string query = "SELECT * FROM UrunTable";
            cmd = new SqlCommand(query, conn);
            conn.Open();
            var okuyucu = cmd.ExecuteReader();

            while (okuyucu.Read())
            {
                UrunDb urun = new UrunDb()
                {
                    Urun_id = int.Parse(okuyucu["Urun_id"].ToString()),
                    Barkod = okuyucu["Barkod"].ToString(),
                    Urun_ad = okuyucu["Urun_ad"].ToString(),
                    Aciklama = okuyucu["Aciklama"].ToString(),
                    Urun_grup = okuyucu["Urun_grup"].ToString(),
                    Alış_fiyati = int.Parse(okuyucu["Alış_Fiyati"].ToString()),
                    Satis_fiyati = int.Parse(okuyucu["Satis_fiyati"].ToString()),
                    Kdv_orani = float.Parse(okuyucu["Kdv_orani"].ToString()),
                    Kdv_tutari = float.Parse(okuyucu["Kdv_Tutari"].ToString()),
                    Birim = okuyucu["Birim"].ToString(),
                    Miktar = int.Parse(okuyucu["Miktar"].ToString()),
                    Tarih =DateTime.Parse( okuyucu["Tarih"].ToString()),
                };
                list.Add(urun);
            }
            conn.Close();
            return list;
        }
        public void FiyatGuncelle(string barkod, float fiyat)
        {
            string sorgu = "UPDATE UrunTable SET Satis_fiyati = @fiyat WHERE Barkod=@Barkod";
            cmd = new SqlCommand(sorgu,conn);
            cmd.Parameters.AddWithValue("@Barkod", barkod);
            cmd.Parameters.AddWithValue("@fiyat", fiyat);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}