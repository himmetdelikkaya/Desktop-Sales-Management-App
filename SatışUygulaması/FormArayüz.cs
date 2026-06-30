using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SatışUygulaması.DB;

namespace SatışUygulaması
{
    public partial class FormArayüz : Form
    {
        DbHızlıUrun_islem dbHızlıUrun_İslem;


        public FormArayüz()
        {
            InitializeComponent(); 
            dbHızlıUrun_İslem=new DbHızlıUrun_islem();
        }

        private void FormArayüz_Load(object sender, EventArgs e)
        {
            HızlıButonDoldur();
        }
        private void HızlıButonDoldur()
        {
            var hızlıurun = dbHızlıUrun_İslem.HizliUrunListele();
            foreach(var item in hızlıurun)
            {
                Button bh = this.Controls.Find("Bh" + item.id, true).FirstOrDefault() as Button;
                if (bh!= null)
                {
                    bh.Text = item.UrunAd + "\n" + item.Fiyat;


                }


            }


        }
    }
}
