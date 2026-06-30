using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SatışUygulaması
{
    public class SatisDb
    {
        public int Satisid { get; set; }
        public int islemNo { get; set; }
        public string UrunAd {  get; set; }
        public string Barkod { set; get; }
        public string UrunGrup { set; get; }
        public string Birim { set; get; }
        public float AlisFiyati { set; get; }
        public float SatisFiyati { set; get; }
        public float Miktar {  set; get; }
        public float Toplam { set; get; }
        public float KdvTutari { set; get; }
        public string OdemeSekli { set; get; }
        public byte iade {  set; get; }
        public DateTime Tarih { set; get; } = DateTime.Now;
        public string Kullanici { set; get; }
    }
}