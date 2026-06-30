using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SatışUygulaması.DB;

namespace SatışUygulaması
{
    public partial class FormStokTakibi : Form
    {
        List<UrunDb> urunList = new List<UrunDb>();
        DBUrunislemler dbUrunIslem;
        DbUrunGrup dbUrunGrup;
        public FormStokTakibi()
        {
            InitializeComponent();
            dbUrunIslem = new DBUrunislemler();
            dbUrunGrup = new DbUrunGrup();
        }

        private void FormStokTakibi_Load(object sender, EventArgs e)
        {
            urunList = dbUrunIslem.StokUrunler();
            radioButtonStokTakipTumu.Checked = true;
            comboBoxFormStokTakipUrunGrubuSec.DataSource = dbUrunGrup.UrunGrupListele();
            dataGridView1.DataSource= urunList;
            comboBoxFormStokTakipUrunGrubuSec.Text = "";
           

        }
        public void stoksorgula()
        {
          
        }

        private void textBoxFormStokTakibiUrunAdıAra_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = urunList.Where(i => i.Urun_ad.ToLower().Trim().StartsWith(textBoxFormStokTakibiUrunAdıAra.Text.ToLower().Trim())).ToList();
        }

        private void comboBoxFormStokTakipUrunGrubuSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = urunList.Where(i => i.Urun_grup.Trim() == comboBoxFormStokTakipUrunGrubuSec.SelectedItem.ToString().Trim()).ToList();
        }
        private void radioButton_checked(object sender, EventArgs e) 
        { 
            RadioButton radio = (RadioButton)sender;
            switch (radio.Name) 
            {
                case "radioButtonStokTakipTumu":
                    if (radio.Checked)
                    {
                        dataGridView1.DataSource = urunList;
                        textBoxFormStokTakibiUrunAdıAra.Enabled = false;
                        comboBoxFormStokTakipUrunGrubuSec.Enabled = false;
                    }
                    break;
                case "radioButtonStokTakibiGrup":
                    if (radio.Checked)
                    {
                     
                        textBoxFormStokTakibiUrunAdıAra.Enabled = false;
                        comboBoxFormStokTakipUrunGrubuSec.Enabled = true;
                    }
                    break ;
                case "radioButton1":
                    if (radio.Checked)
                    {

                        textBoxFormStokTakibiUrunAdıAra.Enabled = true;
                        comboBoxFormStokTakipUrunGrubuSec.Enabled = false;
                    }
                    break;
  
            }
        }

    }
}

