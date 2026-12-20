namespace Restoran_Otomasyonu
{
    partial class Form4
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
            this.label1 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.txtCalisanID = new System.Windows.Forms.TextBox();
            this.txtad = new System.Windows.Forms.TextBox();
            this.txtsoyad = new System.Windows.Forms.TextBox();
            this.txtgorev = new System.Windows.Forms.TextBox();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btnguncelle = new System.Windows.Forms.Button();
            this.btntemizle = new System.Windows.Forms.Button();
            this.dgvcalisanlar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcalisanlar)).BeginInit();
            this.SuspendLayout();
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(39, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "ÇALIŞANLAR";
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl1.Location = new System.Drawing.Point(27, 88);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(86, 20);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "Çalışan ID:";
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl2.Location = new System.Drawing.Point(27, 134);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(34, 20);
            this.lbl2.TabIndex = 2;
            this.lbl2.Text = "Ad:";
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl3.Location = new System.Drawing.Point(27, 193);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(60, 20);
            this.lbl3.TabIndex = 3;
            this.lbl3.Text = "Soyad:";
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl4.Location = new System.Drawing.Point(27, 252);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(59, 20);
            this.lbl4.TabIndex = 4;
            this.lbl4.Text = "Görev:";
            this.txtCalisanID.BackColor = System.Drawing.SystemColors.Control;
            this.txtCalisanID.Location = new System.Drawing.Point(145, 86);
            this.txtCalisanID.Name = "txtCalisanID";
            this.txtCalisanID.ReadOnly = true;
            this.txtCalisanID.Size = new System.Drawing.Size(100, 22);
            this.txtCalisanID.TabIndex = 5;
            this.txtCalisanID.TabStop = false;
            this.txtad.Location = new System.Drawing.Point(145, 134);
            this.txtad.MaxLength = 50;
            this.txtad.Name = "txtad";
            this.txtad.Size = new System.Drawing.Size(100, 22);
            this.txtad.TabIndex = 6;
            this.txtsoyad.Location = new System.Drawing.Point(145, 190);
            this.txtsoyad.MaxLength = 50;
            this.txtsoyad.Name = "txtsoyad";
            this.txtsoyad.Size = new System.Drawing.Size(100, 22);
            this.txtsoyad.TabIndex = 7;
            this.txtgorev.Location = new System.Drawing.Point(145, 250);
            this.txtgorev.MaxLength = 20;
            this.txtgorev.Name = "txtgorev";
            this.txtgorev.Size = new System.Drawing.Size(100, 22);
            this.txtgorev.TabIndex = 8;
            this.btn1.BackColor = System.Drawing.Color.LightPink;
            this.btn1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn1.FlatAppearance.BorderSize = 2;
            this.btn1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Location = new System.Drawing.Point(31, 350);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(75, 38);
            this.btn1.TabIndex = 9;
            this.btn1.Text = "EKLE";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            this.btn2.BackColor = System.Drawing.SystemColors.Info;
            this.btn2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn2.FlatAppearance.BorderSize = 2;
            this.btn2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(238)))), ((int)(((byte)(160)))));
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Location = new System.Drawing.Point(145, 350);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(75, 39);
            this.btn2.TabIndex = 10;
            this.btn2.Text = "SİL";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            this.btnguncelle.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnguncelle.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnguncelle.FlatAppearance.BorderSize = 2;
            this.btnguncelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(240)))));
            this.btnguncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnguncelle.Location = new System.Drawing.Point(31, 414);
            this.btnguncelle.Name = "btnguncelle";
            this.btnguncelle.Size = new System.Drawing.Size(115, 36);
            this.btnguncelle.TabIndex = 11;
            this.btnguncelle.Text = "GÜNCELLE";
            this.btnguncelle.UseVisualStyleBackColor = false;
            this.btnguncelle.Click += new System.EventHandler(this.btnguncelle_Click);
            this.btntemizle.BackColor = System.Drawing.Color.MediumAquamarine;
            this.btntemizle.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btntemizle.FlatAppearance.BorderSize = 2;
            this.btntemizle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(180)))), ((int)(((byte)(145)))));
            this.btntemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btntemizle.Location = new System.Drawing.Point(155, 414);
            this.btntemizle.Name = "btntemizle";
            this.btntemizle.Size = new System.Drawing.Size(100, 36);
            this.btntemizle.TabIndex = 12;
            this.btntemizle.Text = "TEMİZLE";
            this.btntemizle.UseVisualStyleBackColor = false;
            this.btntemizle.Click += new System.EventHandler(this.btntemizle_Click);
            this.dgvcalisanlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvcalisanlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvcalisanlar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvcalisanlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvcalisanlar.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvcalisanlar.Location = new System.Drawing.Point(370, 20);
            this.dgvcalisanlar.Name = "dgvcalisanlar";
            this.dgvcalisanlar.RowHeadersVisible = false;
            this.dgvcalisanlar.RowHeadersWidth = 51;
            this.dgvcalisanlar.RowTemplate.Height = 24;
            this.dgvcalisanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvcalisanlar.Size = new System.Drawing.Size(925, 560);
            this.dgvcalisanlar.TabIndex = 13;
            this.dgvcalisanlar.SelectionChanged += new System.EventHandler(this.dgvcalisanlar_SelectionChanged);
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1313, 600);
            this.Controls.Add(this.dgvcalisanlar);
            this.Controls.Add(this.btntemizle);
            this.Controls.Add(this.btnguncelle);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.txtgorev);
            this.Controls.Add(this.txtsoyad);
            this.Controls.Add(this.txtad);
            this.Controls.Add(this.txtCalisanID);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.label1);
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Çalışanlar";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcalisanlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.TextBox txtCalisanID;
        private System.Windows.Forms.TextBox txtad;
        private System.Windows.Forms.TextBox txtsoyad;
        private System.Windows.Forms.TextBox txtgorev;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btnguncelle;
        private System.Windows.Forms.Button btntemizle;
        private System.Windows.Forms.DataGridView dgvcalisanlar;
    }
}
