namespace SatışUygulaması
{
    partial class FormStokTakibi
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
            this.splitContainerStokTakip = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBoxFormStokTakibiUrunAdıAra = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxFormStokTakipUrunGrubuSec = new System.Windows.Forms.ComboBox();
            this.labelFormStokTakibiListelemeTürü = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.radioButtonStokTakipTumu = new System.Windows.Forms.RadioButton();
            this.radioButtonStokTakibiGrup = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerStokTakip)).BeginInit();
            this.splitContainerStokTakip.Panel1.SuspendLayout();
            this.splitContainerStokTakip.Panel2.SuspendLayout();
            this.splitContainerStokTakip.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerStokTakip
            // 
            this.splitContainerStokTakip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerStokTakip.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainerStokTakip.Location = new System.Drawing.Point(0, 0);
            this.splitContainerStokTakip.Margin = new System.Windows.Forms.Padding(0);
            this.splitContainerStokTakip.Name = "splitContainerStokTakip";
            // 
            // splitContainerStokTakip.Panel1
            // 
            this.splitContainerStokTakip.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainerStokTakip.Panel2
            // 
            this.splitContainerStokTakip.Panel2.Controls.Add(this.dataGridView1);
            this.splitContainerStokTakip.Size = new System.Drawing.Size(1144, 432);
            this.splitContainerStokTakip.SplitterDistance = 233;
            this.splitContainerStokTakip.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.radioButton1);
            this.panel1.Controls.Add(this.radioButtonStokTakibiGrup);
            this.panel1.Controls.Add(this.radioButtonStokTakipTumu);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dateTimePicker2);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.textBoxFormStokTakibiUrunAdıAra);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.comboBoxFormStokTakipUrunGrubuSec);
            this.panel1.Controls.Add(this.labelFormStokTakibiListelemeTürü);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(233, 432);
            this.panel1.TabIndex = 0;
            // 
            // textBoxFormStokTakibiUrunAdıAra
            // 
            this.textBoxFormStokTakibiUrunAdıAra.Location = new System.Drawing.Point(24, 181);
            this.textBoxFormStokTakibiUrunAdıAra.Multiline = true;
            this.textBoxFormStokTakibiUrunAdıAra.Name = "textBoxFormStokTakibiUrunAdıAra";
            this.textBoxFormStokTakibiUrunAdıAra.Size = new System.Drawing.Size(171, 21);
            this.textBoxFormStokTakibiUrunAdıAra.TabIndex = 7;
            this.textBoxFormStokTakibiUrunAdıAra.TextChanged += new System.EventHandler(this.textBoxFormStokTakibiUrunAdıAra_TextChanged);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(21, 158);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 6;
            this.label3.Text = "Ürün Adı Ara";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(21, 112);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 5;
            this.label2.Text = "Ürün Grubu Seç";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // comboBoxFormStokTakipUrunGrubuSec
            // 
            this.comboBoxFormStokTakipUrunGrubuSec.FormattingEnabled = true;
            this.comboBoxFormStokTakipUrunGrubuSec.Location = new System.Drawing.Point(24, 135);
            this.comboBoxFormStokTakipUrunGrubuSec.Margin = new System.Windows.Forms.Padding(0);
            this.comboBoxFormStokTakipUrunGrubuSec.Name = "comboBoxFormStokTakipUrunGrubuSec";
            this.comboBoxFormStokTakipUrunGrubuSec.Size = new System.Drawing.Size(171, 21);
            this.comboBoxFormStokTakipUrunGrubuSec.TabIndex = 4;
            this.comboBoxFormStokTakipUrunGrubuSec.SelectedIndexChanged += new System.EventHandler(this.comboBoxFormStokTakipUrunGrubuSec_SelectedIndexChanged);
            // 
            // labelFormStokTakibiListelemeTürü
            // 
            this.labelFormStokTakibiListelemeTürü.BackColor = System.Drawing.Color.Transparent;
            this.labelFormStokTakibiListelemeTürü.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.labelFormStokTakibiListelemeTürü.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelFormStokTakibiListelemeTürü.Location = new System.Drawing.Point(24, 10);
            this.labelFormStokTakibiListelemeTürü.Margin = new System.Windows.Forms.Padding(0);
            this.labelFormStokTakibiListelemeTürü.Name = "labelFormStokTakibiListelemeTürü";
            this.labelFormStokTakibiListelemeTürü.Size = new System.Drawing.Size(171, 28);
            this.labelFormStokTakibiListelemeTürü.TabIndex = 0;
            this.labelFormStokTakibiListelemeTürü.Text = "Listeleme Türünü Seçiniz";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(208)))), ((int)(((byte)(55)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(9, 347);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 66);
            this.button1.TabIndex = 8;
            this.button1.Text = "button1";
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(208)))), ((int)(((byte)(55)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.Location = new System.Drawing.Point(124, 347);
            this.button2.Margin = new System.Windows.Forms.Padding(0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(97, 66);
            this.button2.TabIndex = 9;
            this.button2.Text = "button2";
            this.button2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(24, 237);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(171, 20);
            this.dateTimePicker1.TabIndex = 10;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(24, 286);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(171, 20);
            this.dateTimePicker2.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(21, 211);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 23);
            this.label1.TabIndex = 12;
            this.label1.Text = "Başlangıç Tarihi";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(24, 260);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(171, 23);
            this.label4.TabIndex = 13;
            this.label4.Text = "Bitiş Tarihi";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // radioButtonStokTakipTumu
            // 
            this.radioButtonStokTakipTumu.AutoSize = true;
            this.radioButtonStokTakipTumu.Location = new System.Drawing.Point(24, 41);
            this.radioButtonStokTakipTumu.Name = "radioButtonStokTakipTumu";
            this.radioButtonStokTakipTumu.Size = new System.Drawing.Size(97, 17);
            this.radioButtonStokTakipTumu.TabIndex = 14;
            this.radioButtonStokTakipTumu.TabStop = true;
            this.radioButtonStokTakipTumu.Text = "Tümünü Listele";
            this.radioButtonStokTakipTumu.UseVisualStyleBackColor = true;
            this.radioButtonStokTakipTumu.CheckedChanged += new System.EventHandler(this.radioButton_checked);
            // 
            // radioButtonStokTakibiGrup
            // 
            this.radioButtonStokTakibiGrup.AutoSize = true;
            this.radioButtonStokTakibiGrup.Location = new System.Drawing.Point(24, 64);
            this.radioButtonStokTakibiGrup.Name = "radioButtonStokTakibiGrup";
            this.radioButtonStokTakibiGrup.Size = new System.Drawing.Size(151, 17);
            this.radioButtonStokTakibiGrup.TabIndex = 15;
            this.radioButtonStokTakibiGrup.TabStop = true;
            this.radioButtonStokTakibiGrup.Text = "Ürün Grubuna Göre Listele";
            this.radioButtonStokTakibiGrup.UseVisualStyleBackColor = true;
            this.radioButtonStokTakibiGrup.CheckedChanged += new System.EventHandler(this.radioButton_checked);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(24, 87);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(138, 17);
            this.radioButton1.TabIndex = 16;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Ürün Adına Göre Lİstele";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton_checked);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Lavender;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.GridColor = System.Drawing.Color.Lavender;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(907, 432);
            this.dataGridView1.TabIndex = 0;
            // 
            // FormStokTakibi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1144, 432);
            this.Controls.Add(this.splitContainerStokTakip);
            this.Name = "FormStokTakibi";
            this.Text = "FormStokTakibi";
            this.Load += new System.EventHandler(this.FormStokTakibi_Load);
            this.splitContainerStokTakip.Panel1.ResumeLayout(false);
            this.splitContainerStokTakip.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerStokTakip)).EndInit();
            this.splitContainerStokTakip.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainerStokTakip;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBoxFormStokTakipUrunGrubuSec;
        private System.Windows.Forms.Label labelFormStokTakibiListelemeTürü;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxFormStokTakibiUrunAdıAra;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButtonStokTakibiGrup;
        private System.Windows.Forms.RadioButton radioButtonStokTakipTumu;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}