namespace Restoran_Otomasyonu
{
    partial class Form2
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
            this.txtKategoriID = new System.Windows.Forms.TextBox();
            this.txtkategoriadi = new System.Windows.Forms.TextBox();
            this.txtaciklama = new System.Windows.Forms.TextBox();
            this.chcaktif = new System.Windows.Forms.CheckBox();
            this.btnekle = new System.Windows.Forms.Button();
            this.btnguncelle = new System.Windows.Forms.Button();
            this.btnsil = new System.Windows.Forms.Button();
            this.btntemizle = new System.Windows.Forms.Button();
            this.dgvkategoriler = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvkategoriler)).BeginInit();
            this.SuspendLayout();
            this.txtKategoriID.Location = new System.Drawing.Point(186, 62);
            this.txtKategoriID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtKategoriID.Multiline = true;
            this.txtKategoriID.Name = "txtKategoriID";
            this.txtKategoriID.ReadOnly = true;
            this.txtKategoriID.Size = new System.Drawing.Size(160, 22);
            this.txtKategoriID.TabIndex = 0;
            this.txtkategoriadi.Location = new System.Drawing.Point(186, 111);
            this.txtkategoriadi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtkategoriadi.MaxLength = 50;
            this.txtkategoriadi.Name = "txtkategoriadi";
            this.txtkategoriadi.Size = new System.Drawing.Size(112, 30);
            this.txtkategoriadi.TabIndex = 1;
            this.txtaciklama.Location = new System.Drawing.Point(186, 162);
            this.txtaciklama.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtaciklama.MaxLength = 200;
            this.txtaciklama.Name = "txtaciklama";
            this.txtaciklama.Size = new System.Drawing.Size(112, 30);
            this.txtaciklama.TabIndex = 2;
            this.chcaktif.AutoSize = true;
            this.chcaktif.Checked = true;
            this.chcaktif.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chcaktif.Location = new System.Drawing.Point(186, 217);
            this.chcaktif.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chcaktif.Name = "chcaktif";
            this.chcaktif.Size = new System.Drawing.Size(66, 27);
            this.chcaktif.TabIndex = 3;
            this.chcaktif.Text = "Aktif";
            this.chcaktif.UseVisualStyleBackColor = true;
            this.btnekle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnekle.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnekle.FlatAppearance.BorderSize = 2;
            this.btnekle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(222)))), ((int)(((byte)(234)))));
            this.btnekle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnekle.Location = new System.Drawing.Point(29, 342);
            this.btnekle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnekle.Name = "btnekle";
            this.btnekle.Size = new System.Drawing.Size(84, 33);
            this.btnekle.TabIndex = 4;
            this.btnekle.Text = "EKLE";
            this.btnekle.UseVisualStyleBackColor = false;
            this.btnekle.Click += new System.EventHandler(this.btnekle_Click);
            this.btnguncelle.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnguncelle.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnguncelle.FlatAppearance.BorderSize = 2;
            this.btnguncelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(150)))), ((int)(((byte)(180)))));
            this.btnguncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnguncelle.Location = new System.Drawing.Point(147, 342);
            this.btnguncelle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnguncelle.Name = "btnguncelle";
            this.btnguncelle.Size = new System.Drawing.Size(105, 33);
            this.btnguncelle.TabIndex = 5;
            this.btnguncelle.Text = "GÜNCELLE";
            this.btnguncelle.UseVisualStyleBackColor = false;
            this.btnguncelle.Click += new System.EventHandler(this.btnguncelle_Click);
            this.btnsil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnsil.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnsil.FlatAppearance.BorderSize = 2;
            this.btnsil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(240)))));
            this.btnsil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsil.Location = new System.Drawing.Point(29, 408);
            this.btnsil.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnsil.Name = "btnsil";
            this.btnsil.Size = new System.Drawing.Size(84, 33);
            this.btnsil.TabIndex = 6;
            this.btnsil.Text = "SİL";
            this.btnsil.UseVisualStyleBackColor = false;
            this.btnsil.Click += new System.EventHandler(this.btnsil_Click);
            this.btntemizle.BackColor = System.Drawing.Color.Violet;
            this.btntemizle.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btntemizle.FlatAppearance.BorderSize = 2;
            this.btntemizle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(180)))), ((int)(((byte)(240)))));
            this.btntemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btntemizle.Location = new System.Drawing.Point(147, 408);
            this.btntemizle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btntemizle.Name = "btntemizle";
            this.btntemizle.Size = new System.Drawing.Size(105, 33);
            this.btntemizle.TabIndex = 7;
            this.btntemizle.Text = "TEMİZLE";
            this.btntemizle.UseVisualStyleBackColor = false;
            this.btntemizle.Click += new System.EventHandler(this.btntemizle_Click);
            this.dgvkategoriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvkategoriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvkategoriler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvkategoriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvkategoriler.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvkategoriler.Location = new System.Drawing.Point(370, 20);
            this.dgvkategoriler.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvkategoriler.Name = "dgvkategoriler";
            this.dgvkategoriler.RowHeadersVisible = false;
            this.dgvkategoriler.RowHeadersWidth = 51;
            this.dgvkategoriler.RowTemplate.Height = 24;
            this.dgvkategoriler.Size = new System.Drawing.Size(925, 560);
            this.dgvkategoriler.TabIndex = 8;
            this.dgvkategoriler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvkategoriler_CellContentClick);
            this.dgvkategoriler.SelectionChanged += new System.EventHandler(this.dgvkategoriler_SelectionChanged);
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(70, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 31);
            this.label1.TabIndex = 9;
            this.label1.Text = "KATEGORİLER";
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(31, 65);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(96, 23);
            this.lbl1.TabIndex = 10;
            this.lbl1.Text = "Kategori ID";
            this.lbl2.AutoSize = true;
            this.lbl2.Location = new System.Drawing.Point(31, 118);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(108, 23);
            this.lbl2.TabIndex = 11;
            this.lbl2.Text = "Kategori Adı:";
            this.lbl3.AutoSize = true;
            this.lbl3.Location = new System.Drawing.Point(31, 169);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(82, 23);
            this.lbl3.TabIndex = 12;
            this.lbl3.Text = "Açıklama:";
            this.lbl4.AutoSize = true;
            this.lbl4.Location = new System.Drawing.Point(31, 221);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(44, 23);
            this.lbl4.TabIndex = 13;
            this.lbl4.Text = "Aktif";
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1313, 600);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvkategoriler);
            this.Controls.Add(this.btntemizle);
            this.Controls.Add(this.btnsil);
            this.Controls.Add(this.btnguncelle);
            this.Controls.Add(this.btnekle);
            this.Controls.Add(this.chcaktif);
            this.Controls.Add(this.txtaciklama);
            this.Controls.Add(this.txtkategoriadi);
            this.Controls.Add(this.txtKategoriID);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kategoriler";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvkategoriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKategoriID;
        private System.Windows.Forms.TextBox txtkategoriadi;
        private System.Windows.Forms.TextBox txtaciklama;
        private System.Windows.Forms.CheckBox chcaktif;
        private System.Windows.Forms.Button btnekle;
        private System.Windows.Forms.Button btnguncelle;
        private System.Windows.Forms.Button btnsil;
        private System.Windows.Forms.Button btntemizle;
        private System.Windows.Forms.DataGridView dgvkategoriler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
    }
}