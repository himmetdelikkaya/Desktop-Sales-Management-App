using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SatışUygulaması.Entity;

namespace SatışUygulaması.DB
{
    public partial class FormUrunGiris : Form
    {
        DBUrunislemler dBUrun;  
        DbUrunGrup DbUrunGrup;
        DbBarkod DbBarkod;
        public FormUrunGiris()
        {
            InitializeComponent();
            dBUrun = new DBUrunislemler();
            DbUrunGrup = new DbUrunGrup();
            DbBarkod = new DbBarkod();
            
        }

        private void FormUrunGiris_Load(object sender, EventArgs e)
        {
            List<string> urunGrupListesi = new List<string>();
            DbUrunGrup dbUrunGrup = new DbUrunGrup();

            // Ürün gruplarını listele ve listeyi combobox'a ekle
            urunGrupListesi= dbUrunGrup.UrunGrupListele();

            comboBoxUrunGirisUrunGrubu.DataSource = urunGrupListesi;
            comboBoxUrunGirisUrunGrubu.SelectedIndex = -1;
        }

        private void buttonUrunGirisUrunGrupEkle_Click(object sender, EventArgs e)
        {
            UrunGrubuEkle form = new UrunGrubuEkle();
            form.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UrunDb yeniUrun = new UrunDb();
            //yeniUrun.Urun_id = int.Parse("");
            yeniUrun.Barkod = textBoxUrunGirisBarkod.Text;
            textBoxUrunGirisUrunAd.Focus();
            yeniUrun.Urun_ad = textBoxUrunGirisUrunAd.Text;
            yeniUrun.Aciklama = textBoxUrunGirisUrunAciklama.Text;
            yeniUrun.Urun_grup = comboBoxUrunGirisUrunGrubu.Text;
            yeniUrun.Alış_fiyati = float.Parse(textBoxUrunGirisAlisFiyati.Text);
            yeniUrun.Satis_fiyati = float.Parse(textBoxUrunGirisSatisFiyat.Text);
            yeniUrun.Kdv_orani = float.Parse(textBoxUrunGirisKdvOrani.Text);
            yeniUrun.Kdv_tutari = 0;
            yeniUrun.Birim = (comboBoxUrunGirisBirim.Text);
            yeniUrun.Miktar = float.Parse(textBoxUrunGirisMiktar.Text);
            yeniUrun.Tarih = DateTime.Now;
            yeniUrun.Kullanici = ("AAAA");
            dBUrun.YeniUrunOlustur(yeniUrun);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string yeniBarkod = DbBarkod.BarkodOlustur();
            textBoxUrunGirisBarkod.Text = yeniBarkod;
        }
    }
}