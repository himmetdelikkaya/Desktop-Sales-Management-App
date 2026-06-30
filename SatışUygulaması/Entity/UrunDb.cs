using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SatışUygulaması
{
    public class UrunDb
    {
        public int Urun_id { get; set; }
        public string Barkod { get; set; }
        public string Urun_ad { get; set; }
        public string Aciklama { get; set; }
        public string Urun_grup { get; set; }
        public float Alış_fiyati { get; set; }
        public float Satis_fiyati { get; set; }
        public float Kdv_orani { get; set; }
        public float Kdv_tutari { get; set; }
        public string Birim { get; set; }
        public float Miktar { get; set; }
        public DateTime Tarih { get; set; }
        public string Kullanici { get; set; }
    }
}       
