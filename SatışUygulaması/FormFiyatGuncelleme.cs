using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SatışUygulaması.DB;

namespace SatışUygulaması
{
    public partial class FormFiyatGuncelleme : Form
    {
        DBUrunislemler DBUrunislemler;
        public FormFiyatGuncelleme()
        {
            InitializeComponent();
            DBUrunislemler = new DBUrunislemler();
        }

        private void buttonAra_Click(object sender, EventArgs e)
        {
            UrunDb urunDb = DBUrunislemler.BarkodVarMi(textBoxFiyatGüncellemeBarkodGiris.Text);
            if (urunDb != null)
            {
                textBoxBarkod.Text = textBoxFiyatGüncellemeBarkodGiris.Text;
                textBoxUrunAdi.Text = urunDb.Urun_ad;
                textBoxMevcutFiyat.Text = urunDb.Satis_fiyati.ToString();
            }
            else
            {
                MessageBox.Show("Aradığınız Barkod Bulunamadı");
            }
        }

        private void buttonGüncelleme_Click(object sender, EventArgs e)
        {
            DBUrunislemler.FiyatGuncelle(textBoxFiyatGüncellemeBarkodGiris.Text, float.Parse(textBoxYeniFiyat.Text));
        }
    }
}
