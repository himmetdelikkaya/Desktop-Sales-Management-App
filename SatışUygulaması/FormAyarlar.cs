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
    public partial class FormAyarlar : Form
    {
        List<KullaniciDb> list=new List<KullaniciDb>();
        DbKullanici kullanici;
        KullaniciDb kullaniciDb;
        public FormAyarlar()
        {
            InitializeComponent();
            kullanici = new DbKullanici();

        }

        private void FormAyarlar_Load(object sender, EventArgs e)
        {
            list = kullanici.KullaniciListele();
            dataGridView1.DataSource = list;
        }

        private void buttonKaydet_Click(object sender, EventArgs e)
        {   
            

            kullaniciDb = new KullaniciDb();
            kullaniciDb.AdSoyad = textBoxAdSoyad.Text;
            kullaniciDb.TelNo = maskedTextBoxTelNo.Text;
            kullaniciDb.Eposta = textBoxEposta.Text;
            kullaniciDb.KullaniciAdi=textBoxKullaniciAdi.Text;
            kullaniciDb.Sifre=textBoxSifre.Text;
            kullaniciDb.Satis= checkBoxSatisEkrani.Checked;
            kullaniciDb.Rapor=checkBoxRaporEkrani.Checked;
            kullaniciDb.Stok=checkBoxStok.Checked;
            kullaniciDb.UrunGiris= checkBoxUrunGiris.Checked;
            kullaniciDb.Ayarlar=checkBoxAyarlar.Checked;
            kullaniciDb.FiyatGuncelle=checkBoxFiyatGuncelle.Checked;
            kullaniciDb.Yedekleme=checkBoxYedekleme.Checked;
            
            string adSoyad = dataGridView1.CurrentRow.Cells["AdSoyad"].Value.ToString();
            string sifre = dataGridView1.CurrentRow.Cells["Sifre"].Value.ToString();

            kullanici.KullaniciGuncelle(kullaniciDb,adSoyad,sifre);

            list = kullanici.KullaniciListele();
            dataGridView1.DataSource = list;
            ClearForm();

        }

        private void dataGridView1_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                textBoxAdSoyad.Text = dataGridView1.CurrentRow.Cells["AdSoyad"].Value.ToString();
                maskedTextBoxTelNo.Text= dataGridView1.CurrentRow.Cells["TelNo"].Value.ToString();
                textBoxEposta.Text = dataGridView1.CurrentRow.Cells["Eposta"].Value.ToString();
                textBoxKullaniciAdi.Text = dataGridView1.CurrentRow.Cells["KullaniciAdi"].Value.ToString();
                textBoxSifre.Text = dataGridView1.CurrentRow.Cells["Sifre"].Value.ToString();
                textBoxSifreTekrar.Text = dataGridView1.CurrentRow.Cells["Sifre"].Value.ToString();
                checkBoxSatisEkrani.Checked= bool.Parse(dataGridView1.CurrentRow.Cells["Satis"].Value.ToString());
                checkBoxRaporEkrani.Checked= bool.Parse(dataGridView1.CurrentRow.Cells["Rapor"].Value.ToString());
                checkBoxStok.Checked= bool.Parse(dataGridView1.CurrentRow.Cells["Stok"].Value.ToString());
                checkBoxUrunGiris.Checked= bool.Parse(dataGridView1.CurrentRow.Cells["UrunGiris"].Value.ToString());
                checkBoxAyarlar.Checked = bool.Parse(dataGridView1.CurrentRow.Cells["Ayarlar"].Value.ToString());
                checkBoxFiyatGuncelle.Checked = bool.Parse(dataGridView1.CurrentRow.Cells["FiyatGuncelle"].Value.ToString());
                checkBoxYedekleme.Checked = bool.Parse(dataGridView1.CurrentRow.Cells["Yedekleme"].Value.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            kullaniciDb = new KullaniciDb();
            kullaniciDb.AdSoyad = textBoxAdSoyad.Text;
            kullaniciDb.TelNo = maskedTextBoxTelNo.Text;
            kullaniciDb.Eposta = textBoxEposta.Text;
            kullaniciDb.KullaniciAdi = textBoxKullaniciAdi.Text;
            kullaniciDb.Sifre = textBoxSifre.Text;
            kullaniciDb.Satis = checkBoxSatisEkrani.Checked;
            kullaniciDb.Rapor = checkBoxRaporEkrani.Checked;
            kullaniciDb.Stok = checkBoxStok.Checked;
            kullaniciDb.UrunGiris = checkBoxUrunGiris.Checked;
            kullaniciDb.Ayarlar = checkBoxAyarlar.Checked;
            kullaniciDb.FiyatGuncelle = checkBoxFiyatGuncelle.Checked;
            kullaniciDb.Yedekleme = checkBoxYedekleme.Checked;

            kullanici.KullaniciEkle(kullaniciDb);
            list = kullanici.KullaniciListele();
            dataGridView1.DataSource = list;
            ClearForm();
        }

        private void ClearForm()
        {
            textBoxAdSoyad.Clear();
            maskedTextBoxTelNo.Clear();
            textBoxEposta.Clear();
            textBoxKullaniciAdi.Clear();
            textBoxSifre.Clear();
            textBoxSifreTekrar.Clear();
            checkBoxSatisEkrani.Checked = false;
            checkBoxRaporEkrani.Checked = false;
            checkBoxStok.Checked = false;
            checkBoxUrunGiris.Checked = false;
            checkBoxAyarlar.Checked = false;
            checkBoxFiyatGuncelle.Checked = false;
            checkBoxYedekleme.Checked = false;
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
                kullanici.KullaniciSil(id);
                list = kullanici.KullaniciListele();
                dataGridView1.DataSource = list;
            }
        }

        private void buttoniptalEt_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
