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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void buttonLoginSatis_Click(object sender, EventArgs e)
        {
            Form form = new FormSatis();
            form.ShowDialog();
        }

        private void buttonLoginUrunGiris_Click(object sender, EventArgs e)
        {
            Form form = new FormUrunGiris();
            form.ShowDialog();
        }

        private void buttonFiyatDegistirme_Click(object sender, EventArgs e)
        {
            Form form = new FormFiyatGuncelleme();
            form.ShowDialog();
        }

        private void buttonLoginRapor_Click(object sender, EventArgs e)
        {
            Form form = new FormRaporlama();
            form.ShowDialog();
        }

        private void buttonLoginStokTakibi_Click(object sender, EventArgs e)
        {
            Form form = new FormStokTakibi();
            form.ShowDialog();  
        }

        private void buttonLoginAyarlar_Click(object sender, EventArgs e)
        {
            Form form = new FormAyarlar();
            form.ShowDialog();
        }

        private void buttonLoginKullanici_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Değiştirilemez");
        }
        private void buttonLoginYedekle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Will Update Soon");
        }
        private void ProgramıSonlandır(object sender, EventArgs e)
        {
          Application.Exit();
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
