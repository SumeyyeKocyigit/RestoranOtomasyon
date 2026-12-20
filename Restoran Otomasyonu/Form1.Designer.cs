namespace Restoran_Otomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txturunadi = new System.Windows.Forms.TextBox();
            this.txtfiyat = new System.Windows.Forms.TextBox();
            this.txtstok = new System.Windows.Forms.TextBox();
            this.cmbkategori = new System.Windows.Forms.ComboBox();
            this.btnekle = new System.Windows.Forms.Button();
            this.btnsil = new System.Windows.Forms.Button();
            this.btnguncelle = new System.Windows.Forms.Button();
            this.btntemizle = new System.Windows.Forms.Button();
            this.dgvurunler = new System.Windows.Forms.DataGridView();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.txtUrunID = new System.Windows.Forms.TextBox();
            this.lbl5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnKategoriler = new System.Windows.Forms.Button();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnCalisanlar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvurunler)).BeginInit();
            this.SuspendLayout();
            this.txturunadi.Location = new System.Drawing.Point(186, 120);
            this.txturunadi.MaxLength = 100;
            this.txturunadi.Name = "txturunadi";
            this.txturunadi.Size = new System.Drawing.Size(160, 30);
            this.txturunadi.TabIndex = 0;
            this.txtfiyat.Location = new System.Drawing.Point(186, 177);
            this.txtfiyat.Name = "txtfiyat";
            this.txtfiyat.Size = new System.Drawing.Size(160, 30);
            this.txtfiyat.TabIndex = 1;
            this.txtstok.Location = new System.Drawing.Point(186, 233);
            this.txtstok.Name = "txtstok";
            this.txtstok.Size = new System.Drawing.Size(160, 30);
            this.txtstok.TabIndex = 2;
            this.cmbkategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbkategori.FormattingEnabled = true;
            this.cmbkategori.Location = new System.Drawing.Point(186, 278);
            this.cmbkategori.Name = "cmbkategori";
            this.cmbkategori.Size = new System.Drawing.Size(160, 31);
            this.cmbkategori.TabIndex = 3;
            this.btnekle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnekle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnekle.Location = new System.Drawing.Point(12, 355);
            this.btnekle.Name = "btnekle";
            this.btnekle.Size = new System.Drawing.Size(97, 44);
            this.btnekle.TabIndex = 4;
            this.btnekle.Text = "EKLE";
            this.btnekle.UseVisualStyleBackColor = false;
            this.btnekle.Click += new System.EventHandler(this.btnekle_Click);
            this.btnsil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsil.Location = new System.Drawing.Point(12, 420);
            this.btnsil.Name = "btnsil";
            this.btnsil.Size = new System.Drawing.Size(97, 45);
            this.btnsil.TabIndex = 5;
            this.btnsil.Text = "SİL";
            this.btnsil.UseVisualStyleBackColor = false;
            this.btnsil.Click += new System.EventHandler(this.btnsil_Click);
            this.btnguncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnguncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnguncelle.Location = new System.Drawing.Point(135, 420);
            this.btnguncelle.Name = "btnguncelle";
            this.btnguncelle.Size = new System.Drawing.Size(114, 45);
            this.btnguncelle.TabIndex = 6;
            this.btnguncelle.Text = "GÜNCELLE";
            this.btnguncelle.UseVisualStyleBackColor = false;
            this.btnguncelle.Click += new System.EventHandler(this.btnguncelle_Click);
            this.btntemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btntemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btntemizle.Location = new System.Drawing.Point(135, 355);
            this.btntemizle.Name = "btntemizle";
            this.btntemizle.Size = new System.Drawing.Size(114, 44);
            this.btntemizle.TabIndex = 7;
            this.btntemizle.Text = "TEMİZLE";
            this.btntemizle.UseVisualStyleBackColor = false;
            this.btntemizle.Click += new System.EventHandler(this.btntemizle_Click);
            this.dgvurunler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvurunler.BackgroundColor = System.Drawing.Color.White;
            this.dgvurunler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvurunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvurunler.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvurunler.Location = new System.Drawing.Point(376, 28);
            this.dgvurunler.Name = "dgvurunler";
            this.dgvurunler.RowHeadersWidth = 51;
            this.dgvurunler.RowTemplate.Height = 24;
            this.dgvurunler.Size = new System.Drawing.Size(925, 560);
            this.dgvurunler.TabIndex = 8;
            this.dgvurunler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvurunler_CellContentClick);
            this.dgvurunler.SelectionChanged += new System.EventHandler(this.dgvurunler_SelectionChanged);
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(31, 120);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(82, 23);
            this.lbl1.TabIndex = 9;
            this.lbl1.Text = "Ürün Adı:";
            this.lbl2.AutoSize = true;
            this.lbl2.Location = new System.Drawing.Point(31, 177);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(81, 23);
            this.lbl2.TabIndex = 10;
            this.lbl2.Text = "Fiyat (TL):";
            this.lbl3.AutoSize = true;
            this.lbl3.Location = new System.Drawing.Point(31, 240);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(46, 23);
            this.lbl3.TabIndex = 11;
            this.lbl3.Text = "Stok:";
            this.lbl4.AutoSize = true;
            this.lbl4.Location = new System.Drawing.Point(31, 286);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(78, 23);
            this.lbl4.TabIndex = 12;
            this.lbl4.Text = "Kategori:";
            this.txtUrunID.Location = new System.Drawing.Point(186, 62);
            this.txtUrunID.Name = "txtUrunID";
            this.txtUrunID.ReadOnly = true;
            this.txtUrunID.Size = new System.Drawing.Size(160, 30);
            this.txtUrunID.TabIndex = 13;
            this.lbl5.AutoSize = true;
            this.lbl5.Location = new System.Drawing.Point(35, 62);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(70, 23);
            this.lbl5.TabIndex = 14;
            this.lbl5.Text = "Ürün ID";
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(70, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 32);
            this.label1.TabIndex = 15;
            this.label1.Text = "ÜRÜN YÖNETİMİ";
            this.btnKategoriler.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnKategoriler.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnKategoriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKategoriler.Location = new System.Drawing.Point(12, 496);
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.Size = new System.Drawing.Size(133, 32);
            this.btnKategoriler.TabIndex = 16;
            this.btnKategoriler.Text = "Kategoriler";
            this.btnKategoriler.UseVisualStyleBackColor = false;
            this.btnKategoriler.Click += new System.EventHandler(this.btnKategoriler_Click);
            this.btnMusteriler.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnMusteriler.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnMusteriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriler.Location = new System.Drawing.Point(160, 496);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(133, 32);
            this.btnMusteriler.TabIndex = 17;
            this.btnMusteriler.Text = "Müşteriler";
            this.btnMusteriler.UseVisualStyleBackColor = false;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            this.btnCalisanlar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnCalisanlar.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnCalisanlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalisanlar.Location = new System.Drawing.Point(308, 496);
            this.btnCalisanlar.Name = "btnCalisanlar";
            this.btnCalisanlar.Size = new System.Drawing.Size(133, 32);
            this.btnCalisanlar.TabIndex = 18;
            this.btnCalisanlar.Text = "Çalışanlar";
            this.btnCalisanlar.UseVisualStyleBackColor = false;
            this.btnCalisanlar.Click += new System.EventHandler(this.btnCalisanlar_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1313, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCalisanlar);
            this.Controls.Add(this.btnMusteriler);
            this.Controls.Add(this.btnKategoriler);
            this.Controls.Add(this.lbl5);
            this.Controls.Add(this.txtUrunID);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.dgvurunler);
            this.Controls.Add(this.btntemizle);
            this.Controls.Add(this.btnguncelle);
            this.Controls.Add(this.btnsil);
            this.Controls.Add(this.btnekle);
            this.Controls.Add(this.cmbkategori);
            this.Controls.Add(this.txtstok);
            this.Controls.Add(this.txtfiyat);
            this.Controls.Add(this.txturunadi);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Restoran Otomasyonu - Ürün Yönetimi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvurunler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txturunadi;
        private System.Windows.Forms.TextBox txtfiyat;
        private System.Windows.Forms.TextBox txtstok;
        private System.Windows.Forms.ComboBox cmbkategori;
        private System.Windows.Forms.Button btnekle;
        private System.Windows.Forms.Button btnsil;
        private System.Windows.Forms.Button btnguncelle;
        private System.Windows.Forms.Button btntemizle;
        private System.Windows.Forms.DataGridView dgvurunler;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.TextBox txtUrunID;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnKategoriler;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnCalisanlar;
    }
}
