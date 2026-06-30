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
using SatışUygulaması.Entity;

namespace SatışUygulaması
{
    public partial class UrunGrubuEkle : Form
    {
        DbUrunGrup DbUrunGrup;
        public UrunGrubuEkle()
        {
            InitializeComponent();
            DbUrunGrup = new DbUrunGrup();
        }
        private void buttonUrunGrubuEkleUrunEkle_Click(object sender, EventArgs e)
        {
            UrunGrupDb urunGrupDb = new UrunGrupDb();
            urunGrupDb.UrunGrupAd = textBoxUrunGrupEkle.Text;
            DbUrunGrup.UrunGrupEkle(urunGrupDb);
            MessageBox.Show("Ürün Grubu Eklenmiştir");
        }

        private void UrunGrubuEkle_Load(object sender, EventArgs e)
        {
            ListeleUrunGruplar();

        }
        private void ListeleUrunGruplar()
        {
            List<string> urunGrupListesi = new List<string>();
            DbUrunGrup.UrunGrupListele();

            foreach (var urunGrupAd in urunGrupListesi)
            {
                listBoxUrunGrubuEkle.Items.Add(urunGrupAd);
            }
        }
    }
}
