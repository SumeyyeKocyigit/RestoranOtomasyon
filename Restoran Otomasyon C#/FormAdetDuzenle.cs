using System;
using System.Drawing;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class FormAdetDuzenle : Form
    {
        private readonly NumericUpDown numAdet = new NumericUpDown();
        private readonly TemaButon btnKaydet = new TemaButon();
        private readonly TemaButon btnVazgec = new TemaButon();
        private readonly int ilkAdet;

        public int YeniAdet { get; private set; }

        public FormAdetDuzenle(string urunAdi, int mevcutAdet) : this(urunAdi, mevcutAdet, false)
        {
        }

        public FormAdetDuzenle(string urunAdi, int mevcutAdet, bool ekleme)
        {
            ilkAdet = Math.Max(1, mevcutAdet);
            YeniAdet = ilkAdet;

            Text = ekleme ? "Ürün Ekle" : "Adet Güncelle";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(388, 246);
            BackColor = Tema.GirisArka;
            Font = Tema.FontNormal;
            Tema.IkonUygula(this);

            Controls.Add(Tema.Etiket(ekleme ? "Siparişe Ürün Ekle" : "Adet Güncelle", Tema.Yazi(14F, FontStyle.Bold), Tema.Metin, 24, 18));
            Controls.Add(Tema.Etiket(ekleme ? "Eklenecek ürün ve adet bilgisini girin." : "Yeni adet bilgisini girin. Stok farkı otomatik güncellenir.", Tema.FontKucuk, Tema.MetinIkincil, 26, 48));

            Panel pnlUrun = new Panel();
            pnlUrun.Location = new Point(24, 82);
            pnlUrun.Size = new Size(340, 40);
            pnlUrun.BackColor = Color.FromArgb(238, 242, 247);
            Label lblUrun = new Label();
            lblUrun.Text = string.IsNullOrEmpty(urunAdi) ? "-" : urunAdi;
            lblUrun.Font = Tema.FontKalin;
            lblUrun.ForeColor = Tema.Metin;
            lblUrun.BackColor = Color.Transparent;
            lblUrun.AutoSize = false;
            lblUrun.AutoEllipsis = true;
            lblUrun.Dock = DockStyle.Fill;
            lblUrun.TextAlign = ContentAlignment.MiddleLeft;
            lblUrun.Padding = new Padding(12, 0, 8, 0);
            pnlUrun.Controls.Add(lblUrun);
            Controls.Add(pnlUrun);

            Controls.Add(Tema.Etiket("Adet", Tema.FontKucukKalin, Tema.Metin, 26, 136));
            numAdet.Name = "numAdet";
            numAdet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numAdet.Minimum = 1;
            numAdet.Maximum = 999;
            numAdet.Value = Math.Min(999, ilkAdet);
            numAdet.Location = new Point(26, 158);
            numAdet.Size = new Size(120, 30);
            numAdet.TextAlign = HorizontalAlignment.Center;
            numAdet.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(numAdet);

            btnVazgec.Text = "Vazgeç";
            btnVazgec.Tur = ButonTuru.Ikincil;
            btnVazgec.Location = new Point(150, 190);
            btnVazgec.Size = new Size(100, 38);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.DialogResult = DialogResult.Cancel;

            btnKaydet.Text = ekleme ? "Ekle" : "Kaydet";
            btnKaydet.Tur = ButonTuru.Birincil;
            btnKaydet.Ikon = IkonTipi.Onay;
            btnKaydet.Location = new Point(258, 190);
            btnKaydet.Size = new Size(106, 38);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Click += BtnKaydet_Click;
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);

            AcceptButton = btnKaydet;
            CancelButton = btnVazgec;
            Shown += delegate
            {
                numAdet.Focus();
                numAdet.Select(0, numAdet.Text.Length);
            };
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            YeniAdet = (int)numAdet.Value;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
