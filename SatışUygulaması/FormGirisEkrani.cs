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
    public partial class FormGirisEkrani : Form
    {
        DbKullanici dbKullanici;
        public FormGirisEkrani()
        {
            InitializeComponent();
            dbKullanici = new DbKullanici();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool sonuc=false;
            if (!string.IsNullOrEmpty(textBox1.Text)) 
            {
                sonuc = dbKullanici.GirisYap(textBox1.Text,textBox2.Text);
                if (sonuc )
                {
                  
                    FormLogin form = new FormLogin();
                    form.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Kullanıcı Adı Veya Şifre");
                }
            }
        }
    }
}
