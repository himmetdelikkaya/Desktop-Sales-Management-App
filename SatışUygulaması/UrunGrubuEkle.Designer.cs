namespace SatışUygulaması
{
    partial class UrunGrubuEkle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UrunGrubuEkle));
            this.listBoxUrunGrubuEkle = new System.Windows.Forms.ListBox();
            this.textBoxUrunGrupEkle = new System.Windows.Forms.TextBox();
            this.buttonUrunGrubuEkleUrunEkle = new System.Windows.Forms.Button();
            this.labelUrunGrubuEkle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxUrunGrubuEkle
            // 
            this.listBoxUrunGrubuEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listBoxUrunGrubuEkle.FormattingEnabled = true;
            this.listBoxUrunGrubuEkle.ItemHeight = 18;
            this.listBoxUrunGrubuEkle.Location = new System.Drawing.Point(12, 67);
            this.listBoxUrunGrubuEkle.Margin = new System.Windows.Forms.Padding(0);
            this.listBoxUrunGrubuEkle.Name = "listBoxUrunGrubuEkle";
            this.listBoxUrunGrubuEkle.Size = new System.Drawing.Size(301, 256);
            this.listBoxUrunGrubuEkle.TabIndex = 0;
            // 
            // textBoxUrunGrupEkle
            // 
            this.textBoxUrunGrupEkle.Location = new System.Drawing.Point(12, 35);
            this.textBoxUrunGrupEkle.Margin = new System.Windows.Forms.Padding(0);
            this.textBoxUrunGrupEkle.Multiline = true;
            this.textBoxUrunGrupEkle.Name = "textBoxUrunGrupEkle";
            this.textBoxUrunGrupEkle.Size = new System.Drawing.Size(301, 26);
            this.textBoxUrunGrupEkle.TabIndex = 1;
            // 
            // buttonUrunGrubuEkleUrunEkle
            // 
            this.buttonUrunGrubuEkleUrunEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(173)))), ((int)(((byte)(193)))));
            this.buttonUrunGrubuEkleUrunEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonUrunGrubuEkleUrunEkle.ForeColor = System.Drawing.Color.Black;
            this.buttonUrunGrubuEkleUrunEkle.Image = ((System.Drawing.Image)(resources.GetObject("buttonUrunGrubuEkleUrunEkle.Image")));
            this.buttonUrunGrubuEkleUrunEkle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.buttonUrunGrubuEkleUrunEkle.Location = new System.Drawing.Point(12, 335);
            this.buttonUrunGrubuEkleUrunEkle.Margin = new System.Windows.Forms.Padding(0);
            this.buttonUrunGrubuEkleUrunEkle.Name = "buttonUrunGrubuEkleUrunEkle";
            this.buttonUrunGrubuEkleUrunEkle.Size = new System.Drawing.Size(301, 68);
            this.buttonUrunGrubuEkleUrunEkle.TabIndex = 2;
            this.buttonUrunGrubuEkleUrunEkle.Text = "Ürün Grubu Ekle";
            this.buttonUrunGrubuEkleUrunEkle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.buttonUrunGrubuEkleUrunEkle.UseVisualStyleBackColor = false;
            this.buttonUrunGrubuEkleUrunEkle.Click += new System.EventHandler(this.buttonUrunGrubuEkleUrunEkle_Click);
            // 
            // labelUrunGrubuEkle
            // 
            this.labelUrunGrubuEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelUrunGrubuEkle.Location = new System.Drawing.Point(12, 9);
            this.labelUrunGrubuEkle.Margin = new System.Windows.Forms.Padding(0);
            this.labelUrunGrubuEkle.Name = "labelUrunGrubuEkle";
            this.labelUrunGrubuEkle.Size = new System.Drawing.Size(280, 26);
            this.labelUrunGrubuEkle.TabIndex = 3;
            this.labelUrunGrubuEkle.Text = "Ürün Grubu Adı";
            // 
            // UrunGrubuEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(326, 423);
            this.Controls.Add(this.labelUrunGrubuEkle);
            this.Controls.Add(this.buttonUrunGrubuEkleUrunEkle);
            this.Controls.Add(this.textBoxUrunGrupEkle);
            this.Controls.Add(this.listBoxUrunGrubuEkle);
            this.Name = "UrunGrubuEkle";
            this.Text = "UrunGrubuEkle";
            this.Load += new System.EventHandler(this.UrunGrubuEkle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxUrunGrubuEkle;
        private System.Windows.Forms.TextBox textBoxUrunGrupEkle;
        private System.Windows.Forms.Button buttonUrunGrubuEkleUrunEkle;
        private System.Windows.Forms.Label labelUrunGrubuEkle;
    }
}