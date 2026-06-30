using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SatışUygulaması
{
    public class islemOzetiDb
    {
        public int islemid { get; set; }
        public int islemNo { get; set; }
        public bool iade { get; set; }
        public string odemeSekli { get; set; }
        public float nakit { get; set; }
        public float kart { get; set; }
        public bool gelir { get; set; }
        public bool gider { get; set; }
        public float alisFiyatToplam { get; set; }
        public string aciklama { get; set; }
        public DateTime tarih { get; set; }
        public string kullanici { get; set; }

    }
}