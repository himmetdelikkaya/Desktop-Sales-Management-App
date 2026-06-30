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
    public partial class Form1 : Form
    {
        DbHızlıUrun_islem dbHızlıUrun_İslem;
        public Form1()
        {
            InitializeComponent();
            dbHızlıUrun_İslem = new DbHızlıUrun_islem();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HızlıButonDoldur();
        }
        private void HızlıButonDoldur()
        {
            var hızlıurun = dbHızlıUrun_İslem.HizliUrunListele();
            foreach (var item in hızlıurun)
            {
                Button btn = new Button();              
                btn.Text = item.UrunAd + "\n" + item.Fiyat;              
                btn.Size = new Size(100, 75);
                // btn.Click += new EventHandler(btn_Click); // butonun eventi
                btn.BackColor = Color.Turquoise; // butonun rengi
                btn.Name = "btnPopup" + item.id;
                flowLayoutPanel1.Controls.Add(btn);
            }
        }
    }
}
