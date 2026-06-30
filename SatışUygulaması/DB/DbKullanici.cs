using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using SatışUygulaması.Entity;

namespace SatışUygulaması.DB
{
    public class DbKullanici : DataBase
    {
        public List<KullaniciDb> KullaniciListele()
        {
            List<KullaniciDb> liste = new List<KullaniciDb>();
            string sorgu = "SELECT * FROM KullaniciTable";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        KullaniciDb kullanici = new KullaniciDb()
                        {
                            id = Convert.ToInt32(reader["id"]),
                            AdSoyad = reader["AdSoyad"].ToString(),
                            TelNo = reader["TelNo"].ToString(),
                            Eposta = reader["Eposta"].ToString(),
                            KullaniciAdi = reader["KullaniciAdi"].ToString(),
                            Sifre = reader["Sifre"].ToString(),
                            Satis = bool.Parse(reader["Satis"].ToString()),
                            Rapor = bool.Parse(reader["Rapor"].ToString()),
                            Stok = bool.Parse(reader["Stok"].ToString()),
                            UrunGiris = bool.Parse(reader["UrunGiris"].ToString()),
                            Ayarlar = bool.Parse(reader["Ayarlar"].ToString()),
                            FiyatGuncelle = bool.Parse(reader["FiyatGuncelle"].ToString()),
                            Yedekleme = bool.Parse(reader["Yedekleme"].ToString()),
                        };
                        liste.Add(kullanici);
                    }
                }
                conn.Close();
            }
            return liste;
        }
        public void KullaniciGuncelle(KullaniciDb k, string AdSoyad, string Sifre)
        {
            string sorgu = "UPDATE KullaniciTable SET AdSoyad =@AdSoyad, TelNo = @TelNo, Eposta=@Eposta, KullaniciAdi=@KullaniciAdi," +
                "Satis=@Satis, Rapor=@Rapor, Stok=@Stok, UrunGiris=@UrunGiris,Ayarlar=@Ayarlar,FiyatGuncelle=@FiyatGuncelle," +
                "Yedekleme=@Yedekleme WHERE AdSoyad=@AdSoyadX AND Sifre=@SifreX";
            cmd = new SqlCommand(sorgu, conn);

            cmd.Parameters.AddWithValue("@AdSoyad", k.AdSoyad);
            cmd.Parameters.AddWithValue("@AdSoyadX", AdSoyad);
            cmd.Parameters.AddWithValue("@Sifre", k.Sifre);
            cmd.Parameters.AddWithValue("@SifreX", Sifre);
            cmd.Parameters.AddWithValue("@TelNo", k.TelNo);
            cmd.Parameters.AddWithValue("@Eposta", k.Eposta);
            cmd.Parameters.AddWithValue("@KullaniciAdi", k.KullaniciAdi);
            cmd.Parameters.AddWithValue("@Satis", k.Satis);
            cmd.Parameters.AddWithValue("@Rapor", k.Rapor);
            cmd.Parameters.AddWithValue("@Stok", k.Stok);
            cmd.Parameters.AddWithValue("@UrunGiris", k.UrunGiris);
            cmd.Parameters.AddWithValue("@Ayarlar", k.Ayarlar);
            cmd.Parameters.AddWithValue("@FiyatGuncelle", k.FiyatGuncelle);
            cmd.Parameters.AddWithValue("@Yedekleme", k.Yedekleme);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public void KullaniciEkle(KullaniciDb k)
        {
            string sorgu = "INSERT INTO KullaniciTable (AdSoyad, Sifre, TelNo, Eposta, KullaniciAdi, Satis, Rapor, Stok, UrunGiris, Ayarlar, FiyatGuncelle, Yedekleme) " +
                           "VALUES (@AdSoyad, @Sifre, @TelNo, @Eposta, @KullaniciAdi, @Satis, @Rapor, @Stok, @UrunGiris, @Ayarlar, @FiyatGuncelle, @Yedekleme)";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                cmd.Parameters.AddWithValue("@AdSoyad", k.AdSoyad);
                cmd.Parameters.AddWithValue("@Sifre", k.Sifre);
                cmd.Parameters.AddWithValue("@TelNo", k.TelNo);
                cmd.Parameters.AddWithValue("@Eposta", k.Eposta);
                cmd.Parameters.AddWithValue("@KullaniciAdi", k.KullaniciAdi);
                cmd.Parameters.AddWithValue("@Satis", k.Satis);
                cmd.Parameters.AddWithValue("@Rapor", k.Rapor);
                cmd.Parameters.AddWithValue("@Stok", k.Stok);
                cmd.Parameters.AddWithValue("@UrunGiris", k.UrunGiris);
                cmd.Parameters.AddWithValue("@Ayarlar", k.Ayarlar);
                cmd.Parameters.AddWithValue("@FiyatGuncelle", k.FiyatGuncelle);
                cmd.Parameters.AddWithValue("@Yedekleme", k.Yedekleme);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        public void KullaniciSil(int id)
        {
            string sorgu = "DELETE FROM KullaniciTable WHERE id = @id";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        public bool GirisYap(string KullaniciAdi, string Sifre)
        {
            string sorgu = "SELECT 1 From KullaniciTable Where KullaniciAdi=@KullaniciAdi AND Sifre= @Sifre";
            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                conn.Open();

                cmd.Parameters.AddWithValue("@KullaniciAdi", KullaniciAdi);
                cmd.Parameters.AddWithValue("@Sifre", Sifre);
                object value = cmd.ExecuteScalar();
                conn.Close();
                if (value != null)
                    return true;

            }
            return false;
        }
    }
}