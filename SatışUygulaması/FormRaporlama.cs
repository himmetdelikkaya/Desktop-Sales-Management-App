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
    public partial class FormRaporlama : Form
    {
        DbislemOzeti_islem dbislem;
        List<islemOzetiDb> data = new List<islemOzetiDb>();
        public FormRaporlama()
        {
            InitializeComponent();
            dbislem = new DbislemOzeti_islem();


        }

        private void buttonRaporSorgulama_Click(object sender, EventArgs e)
        {
            data = dbislem.RaporSorgula();
            if (data.Count > 0 && listBoxRaporlama.Text == "Tümü")
            {
                float satisNakitToplam = data.Where((x) => x.odemeSekli =="NAKİT" || x.odemeSekli=="Satış Dışı Gelir" && x.gelir==true).Select(i => i.nakit).Sum();
                float satisKartToplam = data.Where((x) => x.odemeSekli =="KART" || x.odemeSekli == "Satış Dışı Gelir" && x.gelir==true).Select(i => i.kart).Sum();
                float iadeNakitToplam = data.Where((x) => x.odemeSekli =="NAKİT" || x.odemeSekli == "İade Dışı Gider" && x.gider==true).Select(i => i.nakit).Sum();
                float iadeKartToplam = data.Where((x) => x.odemeSekli =="KART" || x.odemeSekli == "İade Dışı Gider" && x.gider == true).Select(i => i.kart).Sum();
                textBoxRaporlamaSatisNakit.Text = satisNakitToplam.ToString();
                textBoxRaporlamaSatisKart.Text= satisKartToplam.ToString();
                textBoxRaporlamaiadeNakit.Text = iadeNakitToplam.ToString();
                textBoxRaporlamaiadeKart.Text = iadeKartToplam.ToString();
                dataGridViewRaporlama.DataSource = data;
            }
            if (data.Count > 0 && listBoxRaporlama.Text == "Satışlar")
            {
                float satisNakitToplam = data.Where((x) => x.odemeSekli == "NAKİT" && x.gelir == true).Select(i => i.nakit).Sum();
                float satisKartToplam = data.Where((x) => x.odemeSekli == "KART" && x.gelir == true).Select(i => i.kart).Sum();
                textBoxRaporlamaSatisNakit.Text = satisNakitToplam.ToString();
                textBoxRaporlamaSatisKart.Text = satisKartToplam.ToString();
                textBoxRaporlamaiadeNakit.Text = "0";
                textBoxRaporlamaiadeKart.Text="0";
                dataGridViewRaporlama.DataSource = data.Where((x) => x.gelir==true && x.odemeSekli!="Satış Dışı Gelir").ToList();
            }
            if (data.Count > 0 && listBoxRaporlama.Text=="İade")
            {
                float iadeNakitToplam = data.Where((x) => x.odemeSekli == "NAKİT" && x.gider == true).Select(i => i.nakit).Sum();
                float iadeKartToplam = data.Where((x) => x.odemeSekli == "KART" && x.gider == true).Select(i => i.kart).Sum();
                textBoxRaporlamaiadeNakit.Text = iadeNakitToplam.ToString();
                textBoxRaporlamaiadeKart.Text = iadeKartToplam.ToString();
                textBoxRaporlamaSatisNakit.Text = "0";
                textBoxRaporlamaSatisKart.Text = "0";
                dataGridViewRaporlama.DataSource = data.Where((x)=>x.gider==true && x.odemeSekli != "İade Dışı Gider").ToList();
            }
            if (data.Count > 0 && listBoxRaporlama.Text == "Satış Dışı Gelir")
            {
                float satisNakitToplam = data.Where((x) => x.odemeSekli == "Satış Dışı Gelir" && x.gelir == true).Select(i => i.nakit).Sum();
                float satisKartToplam = data.Where((x) => x.odemeSekli == "Satış Dışı Gelir" && x.gelir == true).Select(i => i.kart).Sum();
                textBoxRaporlamaSatisNakit.Text = satisNakitToplam.ToString();
                textBoxRaporlamaSatisKart.Text = satisKartToplam.ToString();
                textBoxRaporlamaiadeNakit.Text = "0";
                textBoxRaporlamaiadeKart.Text = "0";
                dataGridViewRaporlama.DataSource = data.Where((x)=> x.gelir==true && x.odemeSekli=="Satış Dışı Gelir").ToList();
            }
            if (data.Count > 0 && listBoxRaporlama.Text == "İade Dışı Gider")
            {
                float satisNakitToplam = data.Where((x) => x.odemeSekli == "İade Dışı Gider" && x.gider == true).Select(i => i.nakit).Sum();
                float satisKartToplam = data.Where((x) => x.odemeSekli == "İade Dışı Gider" && x.gider == true).Select(i => i.kart).Sum();
                textBoxRaporlamaiadeNakit.Text = satisNakitToplam.ToString();
                textBoxRaporlamaiadeKart.Text = satisKartToplam.ToString();
                textBoxRaporlamaSatisNakit.Text = "0";
                textBoxRaporlamaSatisKart.Text = "0";
                dataGridViewRaporlama.DataSource = data.Where((x)=> x.gider==true&& x.odemeSekli== "İade Dışı Gider").ToList();
            }
        }

        private void buttonRaporlamaGelirEkle_Click(object sender, EventArgs e)
        {
            data = dbislem.RaporSorgula();
            float yerelnakit = 0;
            float yerelkart = 0;
            float.TryParse(textBoxRaporlamaGelirEkleNakit.Text, out yerelnakit);
            float.TryParse(textBoxRaporlamaGelirEkleKart.Text, out yerelkart);
            islemOzetiDb gelirekle = new islemOzetiDb
            {
                islemNo = data.Max(i => i.islemNo) + 1,
                iade = false,
                odemeSekli = "Satış Dışı Gelir",
                nakit = yerelnakit,
                kart = yerelkart,
                gelir = true,
                gider = false,
                alisFiyatToplam = 0,
                aciklama ="Satış Dışı Gelir",
                tarih=DateTime.Now,
                kullanici="Admin",
            }; 
            dbislem.KayitEkle(gelirekle);
        }

        private void buttonRaporlamaGiderEkle_Click(object sender, EventArgs e)
        {
            data = dbislem.RaporSorgula();
            float yerelnakit = 0;
            float yerelkart =0;
            float.TryParse(textBoxRaporlamaGiderEkleNakit.Text, out yerelnakit);
            float.TryParse(textBoxRaporlamaGiderEkleKart.Text, out yerelkart);
            islemOzetiDb gelirekle = new islemOzetiDb
            {
                islemNo = data.Max(i => i.islemNo) + 1,
                iade = true,
                odemeSekli = "İade Dışı Gider",
                nakit=yerelnakit,
                kart = yerelkart,
                gelir = false,
                gider = true,
                alisFiyatToplam = 0,
                aciklama = "İade Dışı Gelir",
                tarih = DateTime.Now,
                kullanici = "Admin",
            };
            dbislem.KayitEkle(gelirekle);
        }
    }
}