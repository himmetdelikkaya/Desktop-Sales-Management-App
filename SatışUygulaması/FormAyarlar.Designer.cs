namespace SatışUygulaması
{
    partial class FormAyarlar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAyarlar));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageAyarlarKullanıcı = new System.Windows.Forms.TabPage();
            this.splitContainerFormAyarlar = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonGuncelle = new System.Windows.Forms.Button();
            this.buttoniptalEt = new System.Windows.Forms.Button();
            this.checkBoxYedekleme = new System.Windows.Forms.CheckBox();
            this.checkBoxFiyatGuncelle = new System.Windows.Forms.CheckBox();
            this.checkBoxAyarlar = new System.Windows.Forms.CheckBox();
            this.checkBoxUrunGiris = new System.Windows.Forms.CheckBox();
            this.checkBoxStok = new System.Windows.Forms.CheckBox();
            this.checkBoxRaporEkrani = new System.Windows.Forms.CheckBox();
            this.checkBoxSatisEkrani = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxSifreTekrar = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxSifre = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxKullaniciAdi = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxEposta = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxAdSoyad = new System.Windows.Forms.TextBox();
            this.maskedTextBoxTelNo = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelAdSoyad = new System.Windows.Forms.Label();
            this.labelKullaniciislemleri = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabPageAyarlarYazici = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonSil = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageAyarlarKullanıcı.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerFormAyarlar)).BeginInit();
            this.splitContainerFormAyarlar.Panel1.SuspendLayout();
            this.splitContainerFormAyarlar.Panel2.SuspendLayout();
            this.splitContainerFormAyarlar.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageAyarlarKullanıcı);
            this.tabControl1.Controls.Add(this.tabPageAyarlarYazici);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1110, 633);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageAyarlarKullanıcı
            // 
            this.tabPageAyarlarKullanıcı.BackColor = System.Drawing.Color.Lavender;
            this.tabPageAyarlarKullanıcı.Controls.Add(this.splitContainerFormAyarlar);
            this.tabPageAyarlarKullanıcı.Location = new System.Drawing.Point(4, 22);
            this.tabPageAyarlarKullanıcı.Name = "tabPageAyarlarKullanıcı";
            this.tabPageAyarlarKullanıcı.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAyarlarKullanıcı.Size = new System.Drawing.Size(1102, 607);
            this.tabPageAyarlarKullanıcı.TabIndex = 0;
            this.tabPageAyarlarKullanıcı.Text = "Kullanıcı";
            // 
            // splitContainerFormAyarlar
            // 
            this.splitContainerFormAyarlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerFormAyarlar.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainerFormAyarlar.Location = new System.Drawing.Point(3, 3);
            this.splitContainerFormAyarlar.Margin = new System.Windows.Forms.Padding(0);
            this.splitContainerFormAyarlar.Name = "splitContainerFormAyarlar";
            // 
            // splitContainerFormAyarlar.Panel1
            // 
            this.splitContainerFormAyarlar.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainerFormAyarlar.Panel2
            // 
            this.splitContainerFormAyarlar.Panel2.Controls.Add(this.dataGridView1);
            this.splitContainerFormAyarlar.Size = new System.Drawing.Size(1096, 601);
            this.splitContainerFormAyarlar.SplitterDistance = 426;
            this.splitContainerFormAyarlar.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.buttonSil);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.buttonGuncelle);
            this.panel1.Controls.Add(this.buttoniptalEt);
            this.panel1.Controls.Add(this.checkBoxYedekleme);
            this.panel1.Controls.Add(this.checkBoxFiyatGuncelle);
            this.panel1.Controls.Add(this.checkBoxAyarlar);
            this.panel1.Controls.Add(this.checkBoxUrunGiris);
            this.panel1.Controls.Add(this.checkBoxStok);
            this.panel1.Controls.Add(this.checkBoxRaporEkrani);
            this.panel1.Controls.Add(this.checkBoxSatisEkrani);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.textBoxSifreTekrar);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.textBoxSifre);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.textBoxKullaniciAdi);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.textBoxEposta);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.textBoxAdSoyad);
            this.panel1.Controls.Add(this.maskedTextBoxTelNo);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.labelAdSoyad);
            this.panel1.Controls.Add(this.labelKullaniciislemleri);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(426, 601);
            this.panel1.TabIndex = 0;
            // 
            // buttonGuncelle
            // 
            this.buttonGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonGuncelle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonGuncelle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonGuncelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonGuncelle.Image = ((System.Drawing.Image)(resources.GetObject("buttonGuncelle.Image")));
            this.buttonGuncelle.Location = new System.Drawing.Point(200, 374);
            this.buttonGuncelle.Margin = new System.Windows.Forms.Padding(0);
            this.buttonGuncelle.Name = "buttonGuncelle";
            this.buttonGuncelle.Size = new System.Drawing.Size(120, 80);
            this.buttonGuncelle.TabIndex = 22;
            this.buttonGuncelle.Text = "Güncelle";
            this.buttonGuncelle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.buttonGuncelle.UseVisualStyleBackColor = false;
            this.buttonGuncelle.Click += new System.EventHandler(this.buttonKaydet_Click);
            // 
            // buttoniptalEt
            // 
            this.buttoniptalEt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttoniptalEt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttoniptalEt.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttoniptalEt.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttoniptalEt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttoniptalEt.Image = ((System.Drawing.Image)(resources.GetObject("buttoniptalEt.Image")));
            this.buttoniptalEt.Location = new System.Drawing.Point(22, 374);
            this.buttoniptalEt.Margin = new System.Windows.Forms.Padding(0);
            this.buttoniptalEt.Name = "buttoniptalEt";
            this.buttoniptalEt.Size = new System.Drawing.Size(120, 80);
            this.buttoniptalEt.TabIndex = 21;
            this.buttoniptalEt.Text = "Temizle";
            this.buttoniptalEt.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.buttoniptalEt.UseVisualStyleBackColor = false;
            this.buttoniptalEt.Click += new System.EventHandler(this.buttoniptalEt_Click);
            // 
            // checkBoxYedekleme
            // 
            this.checkBoxYedekleme.Location = new System.Drawing.Point(200, 338);
            this.checkBoxYedekleme.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxYedekleme.Name = "checkBoxYedekleme";
            this.checkBoxYedekleme.Size = new System.Drawing.Size(120, 23);
            this.checkBoxYedekleme.TabIndex = 20;
            this.checkBoxYedekleme.Text = "Yedekleme";
            this.checkBoxYedekleme.UseVisualStyleBackColor = true;
            // 
            // checkBoxFiyatGuncelle
            // 
            this.checkBoxFiyatGuncelle.Location = new System.Drawing.Point(200, 292);
            this.checkBoxFiyatGuncelle.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxFiyatGuncelle.Name = "checkBoxFiyatGuncelle";
            this.checkBoxFiyatGuncelle.Size = new System.Drawing.Size(120, 23);
            this.checkBoxFiyatGuncelle.TabIndex = 19;
            this.checkBoxFiyatGuncelle.Text = "Fiyat Güncelle";
            this.checkBoxFiyatGuncelle.UseVisualStyleBackColor = true;
            // 
            // checkBoxAyarlar
            // 
            this.checkBoxAyarlar.Location = new System.Drawing.Point(200, 246);
            this.checkBoxAyarlar.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxAyarlar.Name = "checkBoxAyarlar";
            this.checkBoxAyarlar.Size = new System.Drawing.Size(120, 23);
            this.checkBoxAyarlar.TabIndex = 18;
            this.checkBoxAyarlar.Text = "Ayarlar";
            this.checkBoxAyarlar.UseVisualStyleBackColor = true;
            // 
            // checkBoxUrunGiris
            // 
            this.checkBoxUrunGiris.Location = new System.Drawing.Point(200, 200);
            this.checkBoxUrunGiris.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxUrunGiris.Name = "checkBoxUrunGiris";
            this.checkBoxUrunGiris.Size = new System.Drawing.Size(120, 23);
            this.checkBoxUrunGiris.TabIndex = 17;
            this.checkBoxUrunGiris.Text = "Ürün Giriş";
            this.checkBoxUrunGiris.UseVisualStyleBackColor = true;
            // 
            // checkBoxStok
            // 
            this.checkBoxStok.Location = new System.Drawing.Point(200, 154);
            this.checkBoxStok.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxStok.Name = "checkBoxStok";
            this.checkBoxStok.Size = new System.Drawing.Size(120, 23);
            this.checkBoxStok.TabIndex = 16;
            this.checkBoxStok.Text = "Stok";
            this.checkBoxStok.UseVisualStyleBackColor = true;
            // 
            // checkBoxRaporEkrani
            // 
            this.checkBoxRaporEkrani.Location = new System.Drawing.Point(200, 105);
            this.checkBoxRaporEkrani.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxRaporEkrani.Name = "checkBoxRaporEkrani";
            this.checkBoxRaporEkrani.Size = new System.Drawing.Size(120, 23);
            this.checkBoxRaporEkrani.TabIndex = 15;
            this.checkBoxRaporEkrani.Text = "Rapor Ekranı";
            this.checkBoxRaporEkrani.UseVisualStyleBackColor = true;
            // 
            // checkBoxSatisEkrani
            // 
            this.checkBoxSatisEkrani.Location = new System.Drawing.Point(200, 55);
            this.checkBoxSatisEkrani.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxSatisEkrani.Name = "checkBoxSatisEkrani";
            this.checkBoxSatisEkrani.Size = new System.Drawing.Size(120, 23);
            this.checkBoxSatisEkrani.TabIndex = 14;
            this.checkBoxSatisEkrani.Text = "Satış Ekranı";
            this.checkBoxSatisEkrani.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(197, 10);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 23);
            this.label6.TabIndex = 13;
            this.label6.Text = "Yetkiler";
            // 
            // textBoxSifreTekrar
            // 
            this.textBoxSifreTekrar.Location = new System.Drawing.Point(22, 292);
            this.textBoxSifreTekrar.Margin = new System.Windows.Forms.Padding(0);
            this.textBoxSifreTekrar.Multiline = true;
            this.textBoxSifreTekrar.Name = "textBoxSifreTekrar";
            this.textBoxSifreTekrar.Size = new System.Drawing.Size(120, 23);
            this.textBoxSifreTekrar.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(19, 269);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 23);
            this.label5.TabIndex = 11;
            this.label5.Text = "Şifre Tekrar";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxSifre
            // 
            this.textBoxSifre.Location = new System.Drawing.Point(22, 246);
            this.textBoxSifre.Margin = new System.Windows.Forms.Padding(0);
            this.textBoxSifre.Multiline = true;
            this.textBoxSifre.Name = "textBoxSifre";
            this.textBoxSifre.Size = new System.Drawing.Size(120, 23);
            this.textBoxSifre.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(19, 223);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 23);
            this.label4.TabIndex = 9;
            this.label4.Text = "Şifre";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxKullaniciAdi
            // 
            this.textBoxKullaniciAdi.Location = new System.Drawing.Point(22, 200);
            this.textBoxKullaniciAdi.Margin = new System.Windows.Forms.Padding(0);
            this.textBoxKullaniciAdi.Multiline = true;
            this.textBoxKullaniciAdi.Name = "textBoxKullaniciAdi";
            this.textBoxKullaniciAdi.Size = new System.Drawing.Size(120, 23);
            this.textBoxKullaniciAdi.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(19, 177);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 23);
            this.label3.TabIndex = 7;
            this.label3.Text = "Kullanıcı Adı";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxEposta
            // 
            this.textBoxEposta.Location = new System.Drawing.Point(22, 154);
            this.textBoxEposta.Margin = new System.Windows.Forms.Padding(0);
            this.textBoxEposta.Multiline = true;
            this.textBoxEposta.Name = "textBoxEposta";
            this.textBoxEposta.Size = new System.Drawing.Size(120, 23);
            this.textBoxEposta.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(19, 131);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 23);
            this.label2.TabIndex = 5;
            this.label2.Text = "E-Posta";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textBoxAdSoyad
            // 
            this.textBoxAdSoyad.Location = new System.Drawing.Point(22, 56);
            this.textBoxAdSoyad.Margin = new System.Windows.Forms.Padding(0);
            this.textBoxAdSoyad.Multiline = true;
            this.textBoxAdSoyad.Name = "textBoxAdSoyad";
            this.textBoxAdSoyad.Size = new System.Drawing.Size(120, 23);
            this.textBoxAdSoyad.TabIndex = 4;
            // 
            // maskedTextBoxTelNo
            // 
            this.maskedTextBoxTelNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.maskedTextBoxTelNo.Location = new System.Drawing.Point(22, 105);
            this.maskedTextBoxTelNo.Mask = "(999) 000-0000";
            this.maskedTextBoxTelNo.Name = "maskedTextBoxTelNo";
            this.maskedTextBoxTelNo.Size = new System.Drawing.Size(120, 23);
            this.maskedTextBoxTelNo.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(19, 79);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Telefon Numarası";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // labelAdSoyad
            // 
            this.labelAdSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelAdSoyad.Location = new System.Drawing.Point(19, 33);
            this.labelAdSoyad.Margin = new System.Windows.Forms.Padding(0);
            this.labelAdSoyad.Name = "labelAdSoyad";
            this.labelAdSoyad.Size = new System.Drawing.Size(140, 23);
            this.labelAdSoyad.TabIndex = 1;
            this.labelAdSoyad.Text = "Ad Soyad";
            this.labelAdSoyad.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // labelKullaniciislemleri
            // 
            this.labelKullaniciislemleri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelKullaniciislemleri.Location = new System.Drawing.Point(2, 10);
            this.labelKullaniciislemleri.Margin = new System.Windows.Forms.Padding(0);
            this.labelKullaniciislemleri.Name = "labelKullaniciislemleri";
            this.labelKullaniciislemleri.Size = new System.Drawing.Size(140, 23);
            this.labelKullaniciislemleri.TabIndex = 0;
            this.labelKullaniciislemleri.Text = "Kullanıcı İşlemleri";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Lavender;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(666, 601);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CurrentCellChanged += new System.EventHandler(this.dataGridView1_CurrentCellChanged);
            // 
            // tabPageAyarlarYazici
            // 
            this.tabPageAyarlarYazici.BackColor = System.Drawing.Color.Lavender;
            this.tabPageAyarlarYazici.Location = new System.Drawing.Point(4, 22);
            this.tabPageAyarlarYazici.Name = "tabPageAyarlarYazici";
            this.tabPageAyarlarYazici.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAyarlarYazici.Size = new System.Drawing.Size(1102, 607);
            this.tabPageAyarlarYazici.TabIndex = 1;
            this.tabPageAyarlarYazici.Text = "Yazıcı-Terazi-Komisyon";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(200, 503);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 80);
            this.button1.TabIndex = 23;
            this.button1.Text = "Kullanıcı Ekle";
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonSil
            // 
            this.buttonSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonSil.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonSil.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonSil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(147)))), ((int)(((byte)(166)))));
            this.buttonSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonSil.Image = ((System.Drawing.Image)(resources.GetObject("buttonSil.Image")));
            this.buttonSil.Location = new System.Drawing.Point(22, 503);
            this.buttonSil.Margin = new System.Windows.Forms.Padding(0);
            this.buttonSil.Name = "buttonSil";
            this.buttonSil.Size = new System.Drawing.Size(120, 80);
            this.buttonSil.TabIndex = 24;
            this.buttonSil.Text = "Sil";
            this.buttonSil.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.buttonSil.UseVisualStyleBackColor = false;
            this.buttonSil.Click += new System.EventHandler(this.buttonSil_Click);
            // 
            // FormAyarlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1110, 633);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormAyarlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormAyarlar";
            this.Load += new System.EventHandler(this.FormAyarlar_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageAyarlarKullanıcı.ResumeLayout(false);
            this.splitContainerFormAyarlar.Panel1.ResumeLayout(false);
            this.splitContainerFormAyarlar.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerFormAyarlar)).EndInit();
            this.splitContainerFormAyarlar.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageAyarlarKullanıcı;
        private System.Windows.Forms.TabPage tabPageAyarlarYazici;
        private System.Windows.Forms.SplitContainer splitContainerFormAyarlar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelKullaniciislemleri;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelAdSoyad;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxTelNo;
        private System.Windows.Forms.TextBox textBoxEposta;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxAdSoyad;
        private System.Windows.Forms.CheckBox checkBoxYedekleme;
        private System.Windows.Forms.CheckBox checkBoxFiyatGuncelle;
        private System.Windows.Forms.CheckBox checkBoxAyarlar;
        private System.Windows.Forms.CheckBox checkBoxUrunGiris;
        private System.Windows.Forms.CheckBox checkBoxStok;
        private System.Windows.Forms.CheckBox checkBoxRaporEkrani;
        private System.Windows.Forms.CheckBox checkBoxSatisEkrani;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxSifreTekrar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxSifre;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxKullaniciAdi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonGuncelle;
        private System.Windows.Forms.Button buttoniptalEt;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonSil;
    }
}