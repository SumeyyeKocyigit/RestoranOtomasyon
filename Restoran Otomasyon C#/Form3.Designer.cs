namespace Restoran_Otomasyonu
{
    partial class Form3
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
            this.txtad = new System.Windows.Forms.TextBox();
            this.txtMusteriID = new System.Windows.Forms.TextBox();
            this.txttelefon = new System.Windows.Forms.TextBox();
            this.txtsoyad = new System.Windows.Forms.TextBox();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.dgvmusteriler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmusteriler)).BeginInit();
            this.SuspendLayout();
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(73, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "MÜŞTERİLER";
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl1.Location = new System.Drawing.Point(31, 73);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(92, 20);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "Müşteri ID:";
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl2.Location = new System.Drawing.Point(40, 110);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(34, 20);
            this.lbl2.TabIndex = 2;
            this.lbl2.Text = "Ad:";
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl3.Location = new System.Drawing.Point(31, 149);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(60, 20);
            this.lbl3.TabIndex = 3;
            this.lbl3.Text = "Soyad:";
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl4.Location = new System.Drawing.Point(31, 196);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(69, 20);
            this.lbl4.TabIndex = 4;
            this.lbl4.Text = "Telefon:";
            this.txtad.Location = new System.Drawing.Point(160, 108);
            this.txtad.MaxLength = 50;
            this.txtad.Name = "txtad";
            this.txtad.Size = new System.Drawing.Size(100, 22);
            this.txtad.TabIndex = 5;
            this.txtMusteriID.BackColor = System.Drawing.SystemColors.Control;
            this.txtMusteriID.Location = new System.Drawing.Point(160, 71);
            this.txtMusteriID.Name = "txtMusteriID";
            this.txtMusteriID.ReadOnly = true;
            this.txtMusteriID.Size = new System.Drawing.Size(100, 22);
            this.txtMusteriID.TabIndex = 6;
            this.txtMusteriID.TabStop = false;
            this.txttelefon.Location = new System.Drawing.Point(160, 194);
            this.txttelefon.MaxLength = 15;
            this.txttelefon.Name = "txttelefon";
            this.txttelefon.Size = new System.Drawing.Size(100, 22);
            this.txttelefon.TabIndex = 7;
            this.txtsoyad.Location = new System.Drawing.Point(160, 147);
            this.txtsoyad.MaxLength = 50;
            this.txtsoyad.Name = "txtsoyad";
            this.txtsoyad.Size = new System.Drawing.Size(100, 22);
            this.txtsoyad.TabIndex = 8;
            this.btn1.BackColor = System.Drawing.Color.LightGreen;
            this.btn1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn1.FlatAppearance.BorderSize = 2;
            this.btn1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(215)))), ((int)(((byte)(120)))));
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Location = new System.Drawing.Point(4, 375);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(75, 37);
            this.btn1.TabIndex = 9;
            this.btn1.Text = "EKLE";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            this.btn2.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btn2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn2.FlatAppearance.BorderSize = 2;
            this.btn2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(215)))), ((int)(((byte)(215)))));
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Location = new System.Drawing.Point(142, 375);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(75, 37);
            this.btn2.TabIndex = 10;
            this.btn2.Text = "SİL";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            this.btn3.BackColor = System.Drawing.Color.MediumPurple;
            this.btn3.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn3.FlatAppearance.BorderSize = 2;
            this.btn3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(95)))), ((int)(((byte)(200)))));
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Location = new System.Drawing.Point(4, 316);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(119, 39);
            this.btn3.TabIndex = 11;
            this.btn3.Text = "GÜNCELLE";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            this.btn4.BackColor = System.Drawing.Color.HotPink;
            this.btn4.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn4.FlatAppearance.BorderSize = 2;
            this.btn4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(90)))), ((int)(((byte)(165)))));
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Location = new System.Drawing.Point(142, 316);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(95, 39);
            this.btn4.TabIndex = 12;
            this.btn4.Text = "TEMİZLE";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            this.dgvmusteriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvmusteriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvmusteriler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvmusteriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvmusteriler.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvmusteriler.Location = new System.Drawing.Point(370, 20);
            this.dgvmusteriler.Name = "dgvmusteriler";
            this.dgvmusteriler.RowHeadersVisible = false;
            this.dgvmusteriler.RowHeadersWidth = 51;
            this.dgvmusteriler.RowTemplate.Height = 24;
            this.dgvmusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvmusteriler.Size = new System.Drawing.Size(925, 560);
            this.dgvmusteriler.TabIndex = 13;
            this.dgvmusteriler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvmusteriler_CellContentClick);
            this.dgvmusteriler.SelectionChanged += new System.EventHandler(this.dgvmusteriler_SelectionChanged);
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1313, 600);
            this.Controls.Add(this.dgvmusteriler);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.txtsoyad);
            this.Controls.Add(this.txttelefon);
            this.Controls.Add(this.txtMusteriID);
            this.Controls.Add(this.txtad);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.label1);
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Müşteriler";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvmusteriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.TextBox txtad;
        private System.Windows.Forms.TextBox txtMusteriID;
        private System.Windows.Forms.TextBox txttelefon;
        private System.Windows.Forms.TextBox txtsoyad;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.DataGridView dgvmusteriler;
    }
}