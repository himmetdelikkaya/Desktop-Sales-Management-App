using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SatışUygulaması.DB;

namespace SatışUygulaması.Entity
{
    public class UrunGrupDb : DataBase
    {
        public int id { get; set; }
        public string UrunGrupAd {  get; set; }

        public override string ToString()
        {
            return UrunGrupAd;
        }

    }
}
