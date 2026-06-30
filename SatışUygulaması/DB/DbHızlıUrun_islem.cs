using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SatışUygulaması.DB
{
    public class DbHızlıUrun_islem : DataBase
    {
        public HızlıUrunDb HızlıUrunGetir(string Barkod)
        {
            HızlıUrunDb HızlıUrun = null;
            string sorgu = "SELECT * FROM HızlıUrunTable WHERE Barkod = @Barkod";
            cmd = new SqlCommand(sorgu, conn);
            cmd.Parameters.AddWithValue("@Barkod", Barkod);
            conn.Open();
            var okuyucu = cmd.ExecuteReader();
            while (okuyucu.Read())
            {
                HızlıUrun = new HızlıUrunDb()
                {
                    id = int.Parse(okuyucu["id"].ToString()),
                    UrunAd = okuyucu["UrunAd"].ToString(),
                    Fiyat = int.Parse(okuyucu["Fiyat"].ToString()),
                    Barkod = okuyucu["Barkod"].ToString(),
                };
            }
            conn.Close();
            return HızlıUrun;
        }
        public List<HızlıUrunDb> HizliUrunListele()
         {
            List<HızlıUrunDb> liste = new List<HızlıUrunDb>();
            string sorgu = "SELECT * FROM HızlıUrunTable Where UrunAd is not null ";
            cmd = new SqlCommand(sorgu, conn);
            conn.Open();
            var okuyucu = cmd.ExecuteReader();
            while (okuyucu.Read())
            {
              HızlıUrunDb  hızlıUrun = new HızlıUrunDb()
                {
                    id = int.Parse(okuyucu["id"].ToString()),
                    UrunAd = okuyucu["UrunAd"].ToString(),
                    Fiyat = int.Parse(okuyucu["Fiyat"].ToString()),
                    Barkod = okuyucu["Barkod"].ToString(),
                };
                liste.Add(hızlıUrun);
            }
            conn.Close();
            return liste;
        }
    }
}
