using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SatışUygulaması.DB;

namespace SatışUygulaması
{
    public partial class FormSatis : Form
    {
        DBUrunislemler dbUrun;
        DbTerazi_islem dbTerazi;
        DbHızlıUrun_islem dbHızlıUrun;
        DbSatis dbSatis;
        DbislemOzeti_islem dbislemOzeti;
        Dbislem_islem dbislem;
        FormUrunGiris formUrunGiris;

        public FormSatis()
        {
            InitializeComponent();
            dbUrun = new DBUrunislemler();
            dbTerazi = new DbTerazi_islem();
            dbHızlıUrun = new DbHızlıUrun_islem();
            dbSatis = new DbSatis();
            dbislemOzeti = new DbislemOzeti_islem();
            dbislem =new Dbislem_islem();
            FormUrunGiris UrunGiris = new FormUrunGiris(); 
        }
        private void ButonArkaplani(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            switch (button.Name)
            {
                case "ButtonAnaMenü1_1":
                    FormArayüzMethod(new Form1());
                    /////////////////////////////////////

                    break;
                case "button3_2":
                    FormArayüzMethod(new FormArayüz());
                    break;
            }
        }

        private void FormArayüzMethod(Form form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.BackColor = Color.Black;
            form.Opacity = 0.99d;
            form.ShowDialog();
        }

        private void textBoxBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string barkod = textBoxBarkod.Text.Trim();

                if (barkod.Length <= 2)
                {
                    textBoxMiktar.Text = barkod;
                    textBoxBarkod.Clear();
                    textBoxBarkod.Focus();
                }
                else
                {
                    try
                    {
                        UrunDb urun = dbUrun.BarkodVarMi(barkod);

                        if (urun != null)
                        {
                            double miktar;
                            if (double.TryParse(textBoxMiktar.Text, out miktar))
                            {
                                ListeyeUrunYaz(urun, barkod, miktar);
                            }
                            else
                            {
                                MessageBox.Show("Invalid quantity value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            string ekon = barkod.Substring(0, 2);
                            TeraziDb terazi = dbTerazi.onek(ekon);

                            if (terazi != null)
                            {
                                string teraziurunno = barkod.Substring(2, 5);
                                if (!string.IsNullOrEmpty(teraziurunno))
                                {
                                    string teraziurunno_2 = barkod.Substring(7, 4);
                                    if (!string.IsNullOrEmpty(teraziurunno_2))
                                    {
                                        double teraziMiktar;
                                        if (double.TryParse(barkod.Substring(7, 5), out teraziMiktar))
                                        {
                                            teraziMiktar /= 1000; // Convert to desired unit
                                            urun = dbUrun.BarkodVarMi(ekon);
                                            if (urun != null)
                                            {
                                                textBoxMiktar.Text = teraziMiktar.ToString();
                                                urun.Miktar = (float)teraziMiktar;
                                                urun.Barkod = teraziurunno_2;
                                                ListeyeUrunYaz(urun, barkod, teraziMiktar);
                                            }
                                            else
                                            {
                                                MessageBox.Show("Product not found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Invalid quantity format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        public void HızlıUrunYaz(string barkod, double miktar)
        {
            if (string.IsNullOrEmpty(barkod))
            {
                MessageBox.Show("Barkod değeri geçersiz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (miktar <= 0)
            {
                MessageBox.Show("Miktar değeri geçersiz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                HızlıUrunDb hızlıUrun = dbHızlıUrun.HızlıUrunGetir(barkod);

                if (hızlıUrun != null)
                {
                    UrunDb urun = new UrunDb
                    {
                        Urun_ad = hızlıUrun.UrunAd,
                        Satis_fiyati = hızlıUrun.Fiyat,
                        Barkod = hızlıUrun.Barkod,
                        Miktar = (float)miktar
                    };

                    ListeyeUrunYaz(urun, urun.Barkod, miktar);
                }
                else
                {
                    MessageBox.Show("Ürün bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void ListeyeUrunYaz(UrunDb urun, string barkod, double miktar)
        {
            try
            {
                int satırSayısı = dataGridSatisListesi.Rows.Count;
                double miktarGüncel = Convert.ToDouble(textBoxMiktar.Text);
                bool eklendiMi = false;

                for (int i = 0; i < satırSayısı; i++)
                {
                    DataGridViewRow row = dataGridSatisListesi.Rows[i];
                    string rowBarkod = row.Cells["Barkod"].Value?.ToString();

                    if (rowBarkod == barkod)
                    {
                        double mevcutMiktar = Convert.ToDouble(row.Cells["ColumnMiktar"].Value ?? "0");
                        double fiyat = Convert.ToDouble(row.Cells["ColumnFiyat"].Value ?? "0");

                        row.Cells["ColumnMiktar"].Value = miktarGüncel + mevcutMiktar;
                        row.Cells["ColumnToplam"].Value = Math.Round((miktarGüncel + mevcutMiktar) * fiyat, 2);
                        eklendiMi = true;
                        break; // Exit loop after updating the row
                    }
                }

                if (!eklendiMi)
                {
                    int yeniSatırIndex = dataGridSatisListesi.Rows.Add();
                    DataGridViewRow yeniSatır = dataGridSatisListesi.Rows[yeniSatırIndex];

                    yeniSatır.Cells["Barkod"].Value = barkod;
                    yeniSatır.Cells["ColomnUrun"].Value = urun.Urun_ad;
                    yeniSatır.Cells["ColumnFiyat"].Value = urun.Satis_fiyati;
                    urun.Miktar = float.Parse(textBoxMiktar.Text);
                    yeniSatır.Cells["ColumnMiktar"].Value = urun.Miktar;
                    yeniSatır.Cells["Birim"].Value = urun.Birim;
                    yeniSatır.Cells["ColumnToplam"].Value = urun.Miktar * urun.Satis_fiyati;
                    yeniSatır.Cells["ColumnAlisFiyati"].Value = urun.Alış_fiyati;
                    yeniSatır.Cells["ColumnUrunGrup"].Value = urun.Urun_grup;
                }

                GenelToplam();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void GenelToplam()
        {
            try
            {
                if (dataGridSatisListesi.Rows.Count > 0)
                {
                    double toplam = 0;

                    for (int i = 0; i < dataGridSatisListesi.Rows.Count; i++)
                    {
                        // Retrieve the cell value and handle potential null values
                        object cellValue = dataGridSatisListesi.Rows[i].Cells["ColumnToplam"].Value;
                        if (cellValue != null && double.TryParse(cellValue.ToString(), out double cellValueAsDouble))
                        {
                            toplam += cellValueAsDouble;
                        }
                        else
                        {

                        }
                    }

                    // Display the total in the textBoxGenelToplam
                    textBoxGenelToplam.Text = toplam.ToString("0.00");
                }
                else
                {
                    textBoxGenelToplam.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridSatisListesi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridSatisListesi.Rows.Remove(dataGridSatisListesi.CurrentRow);
            GenelToplam();
            dataGridSatisListesi.ClearSelection();
        }

        private void textBoxMiktar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBoxBarkod.Focus();
            }
        }

        private void FormSatis_Load(object sender, EventArgs e)
        {
            buttonPara1.Text = 5.ToString();
            buttonPara2.Text = 10.ToString();
            buttonPara3.Text = 20.ToString();
            buttonPara4.Text = 50.ToString();
            buttonPara5.Text = 100.ToString();
            buttonPara6.Text = 200.ToString();
        }
        private void hesapmakinesi_click(object sender, EventArgs e)
        {
            Button button = (Button) sender;
            if (button.Text == ",")
            {
                int virgul = TextBoxHesaplama.Text.Count(x => x == ',');
                if (virgul < 1)
                {
                    TextBoxHesaplama.Text += button.Text;
                }
            }
            else if (button.Text == "<")
            {
                if (TextBoxHesaplama.Text.Length > 0)
                {
                    TextBoxHesaplama.Text = TextBoxHesaplama.Text.Substring(0, TextBoxHesaplama.Text.Length - 1);
                }
            }
            else
            {
                TextBoxHesaplama.Text += button.Text;
            }
        }

        private void buttonEkMenu4_1_Click(object sender, EventArgs e)
        {
            if (TextBoxHesaplama.Text !="")
            {
                textBoxMiktar.Text= TextBoxHesaplama.Text;  
                textBoxBarkod.Clear();
                TextBoxHesaplama.Clear();
                textBoxBarkod.Focus();
            }
        }

        private void buttonEkMenu3_1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TextBoxHesaplama.Text) && !string.IsNullOrEmpty(textBoxGenelToplam.Text))
            {
                double boxHesaplama = Convert.ToDouble(TextBoxHesaplama.Text);
                double boxGenel = Convert.ToDouble(textBoxGenelToplam.Text);
                double paraustu = boxHesaplama - boxGenel;
                textBoxOdenenParaAlt.Text = boxHesaplama.ToString("C2");
                textBoxParaUstu.Text= paraustu.ToString("C2");
                TextBoxHesaplama.Clear();
                textBoxBarkod.Focus();

            }
        }

        private void buttonEkMenu2_1_Click(object sender, EventArgs e)
        {
            if (TextBoxHesaplama.Text != "")
            {
                UrunDb urun = dbUrun.BarkodVarMi(TextBoxHesaplama.Text);
                if(urun != null)
                    ListeyeUrunYaz(urun, TextBoxHesaplama.Text, Convert.ToDouble(textBoxMiktar.Text));
                TextBoxHesaplama.Clear();
            }
        }

        private void ButtonParaUstuHesapla_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            double ButtonPara = Convert.ToDouble(button.Text);
            double GenelTutar = Convert.ToDouble(textBoxGenelToplam.Text);
            double sonuc = ButtonPara - GenelTutar;
            if (sonuc >= 0)
            {
                textBoxOdenenParaAlt.Text = ButtonPara.ToString();
                textBoxParaUstu.Text = sonuc.ToString();
            }
            else
            {
                MessageBox.Show("Eksik Para");
            }
        }

        private void buttonEkMenu1_1_Click(object sender, EventArgs e)
        {
            if(TextBoxHesaplama.Text!=null)
            {
                int satirsayisi = dataGridSatisListesi.Rows.Count;
                dataGridSatisListesi.Rows.Add();
                dataGridSatisListesi.Rows[satirsayisi].Cells["Barkod"].Value = "111111111111";
                dataGridSatisListesi.Rows[satirsayisi].Cells["ColomnUrun"].Value = "Barkodsuz Urun";
                dataGridSatisListesi.Rows[satirsayisi].Cells["Birim"].Value = "Barkodsuz Urun";
                dataGridSatisListesi.Rows[satirsayisi].Cells["ColumnMiktar"].Value = 1;
                dataGridSatisListesi.Rows[satirsayisi].Cells["ColumnFiyat"].Value = Convert.ToDouble(TextBoxHesaplama.Text);
                dataGridSatisListesi.Rows[satirsayisi].Cells["ColumnToplam"].Value = Convert.ToDouble(TextBoxHesaplama.Text);
                dataGridSatisListesi.Rows[satirsayisi].Cells["ColumnAlisFiyati"].Value = 1;
                GenelToplam();
            }
        }

        private void buttonEkMenu2_2_Click(object sender, EventArgs e)
        {
            if(checkBoxSatış.Checked) 
            {
                checkBoxSatış.Checked = false;
                checkBoxSatış.Text = "Satış Yapılıyor";
            }
            else
            {
                checkBoxSatış.Checked = true;
                checkBoxSatış.Text = "İade Yapılıyor";
            }
        }

        private void buttonEkMenu4_2_Click(object sender, EventArgs e)
        {
            temizlik();
        }

        private void temizlik()
        {
            textBoxMiktar.Text="1";
            textBoxBarkod.Clear();
            textBoxOdenenParaAlt.Clear();
            textBoxGenelToplam.Clear();
            textBoxParaUstu.Clear();
            dataGridSatisListesi.Rows.Clear();
            checkBoxSatış.Checked = false;
            textBoxMiktar.Focus();
        }

        private int islemNo = 0;

        private void ButtonNakit_Click(object sender, EventArgs e)
        {
            satisYap("NAKİT");
        }

        private void ButtonKrediKartı_Click(object sender, EventArgs e)
        {
            satisYap("KART");
        }

        private void satisYap(string odemeSekli)
        {
            int SatirSayisi = dataGridSatisListesi.Rows.Count;
            if (SatirSayisi > 0)
            {
                SatisDb satis = new SatisDb();
                islemOzetiDb ozet = new islemOzetiDb();
                Button button = new Button();
                satis.islemNo = ++islemNo;

                for (int i = 0; i < SatirSayisi; i++)
                {
                    satis.Barkod = dataGridSatisListesi.Rows[i].Cells["Barkod"].Value.ToString();
                    satis.UrunAd = dataGridSatisListesi.Rows[i].Cells["ColomnUrun"].Value.ToString();
                    satis.Birim = dataGridSatisListesi.Rows[i].Cells["Birim"].Value.ToString();
                    satis.SatisFiyati = float.Parse(dataGridSatisListesi.Rows[i].Cells["ColumnFiyat"].Value.ToString());
                    satis.Miktar = float.Parse(dataGridSatisListesi.Rows[i].Cells["ColumnMiktar"].Value.ToString());
                    satis.Toplam = float.Parse(dataGridSatisListesi.Rows[i].Cells["ColumnToplam"].Value.ToString());
                    satis.UrunGrup = dataGridSatisListesi.Rows[i].Cells["ColumnUrunGrup"].Value?.ToString();
                    satis.AlisFiyati = float.Parse(dataGridSatisListesi.Rows[i].Cells["ColumnAlisFiyati"].Value.ToString());
                    satis.OdemeSekli = odemeSekli;
                    dbSatis.SatisEkle(satis);
                }
                ozet.islemNo = satis.islemNo;
                ozet.iade = checkBoxSatış.Checked;
                ozet.gider = checkBoxSatış.Checked;
                ozet.odemeSekli = button.Name;

                if (odemeSekli == "NAKİT" && checkBoxSatış.Checked == false)
                {
                    ozet.odemeSekli = "NAKİT";
                    ozet.nakit = float.Parse(textBoxGenelToplam.Text);
                    ozet.kart = 0;
                    ozet.gelir = true;
                }
                if (odemeSekli == "KART" && checkBoxSatış.Checked == false)
                {
                    ozet.odemeSekli = "KART";
                    ozet.nakit = 0;
                    ozet.kart = float.Parse(textBoxGenelToplam.Text);
                    ozet.gelir = true;
                }
                if (odemeSekli == "NAKİT" && checkBoxSatış.Checked == true)
                {
                    ozet.odemeSekli = "NAKİT";
                    ozet.nakit = float.Parse(textBoxGenelToplam.Text);
                    ozet.kart = 0;
                    ozet.gider = true;
                }
                if (odemeSekli == "KART" && checkBoxSatış.Checked == true)
                {
                    ozet.odemeSekli = "KART";
                    ozet.kart = float.Parse(textBoxGenelToplam.Text);
                    ozet.nakit = 0;
                    ozet.gider = true;
                }
                ozet.alisFiyatToplam = satis.AlisFiyati;
                ozet.aciklama = odemeSekli;
                ozet.tarih = DateTime.Now;
                ozet.kullanici = "Kullanıcı";

                dbislemOzeti.KayitEkle(ozet);
            }
        }

        private void buttonEkMenu1_2_Click(object sender, EventArgs e)
        {
            FormUrunGiris form = new FormUrunGiris();
            form.ShowDialog();
        }

    }
}