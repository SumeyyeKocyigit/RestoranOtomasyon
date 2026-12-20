using System;
using System.Drawing;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class FormMasaDuzenle : Form
    {
        private readonly int masaID;
        private readonly string mevcutDurum;
        private readonly TextBox txtMasaNo = new TextBox();
        private readonly TextBox txtKapasite = new TextBox();
        private readonly TemaButon btnKaydet = new TemaButon();
        private readonly TemaButon btnVazgec = new TemaButon();

        public int MasaNo { get; private set; }
        public int Kapasite { get; private set; }

        public FormMasaDuzenle() : this(0, 0, 4, "Boş")
        {
        }

        public FormMasaDuzenle(int masaID, int masaNo, int kapasite, string durum)
        {
            this.masaID = masaID;
            mevcutDurum = durum ?? "Boş";
            bool duzenleme = masaID > 0;

            Text = duzenleme ? "Masa Düzenle" : "Yeni Masa";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(424, 314);
            BackColor = Tema.GirisArka;
            Tema.IkonUygula(this);
            Font = Tema.FontNormal;

            Label lblBaslik = Tema.Etiket(duzenleme ? "Masa Bilgilerini Düzenle" : "Yeni Masa Ekle", Tema.Yazi(14F, FontStyle.Bold), Tema.Metin, 24, 20);
            Label lblAlt = Tema.Etiket(duzenleme ? "Masa numarası ve kapasite bilgilerini güncelleyin." : "Salona yeni bir masa ekleyin.", Tema.FontKucuk, Tema.MetinIkincil, 26, 52);

            Label lblMasaNo = Tema.Etiket("Masa No", Tema.FontKucukKalin, Tema.Metin, 26, 92);
            txtMasaNo.Name = "txtMasaNo";
            txtMasaNo.Font = Tema.FontGiris;
            txtMasaNo.BorderStyle = BorderStyle.FixedSingle;
            txtMasaNo.AutoSize = false;
            txtMasaNo.Location = new Point(26, 114);
            txtMasaNo.Size = new Size(170, 32);
            txtMasaNo.MaxLength = 4;
            txtMasaNo.KeyPress += SadeceRakam_KeyPress;

            Label lblKapasite = Tema.Etiket("Kapasite (kişi)", Tema.FontKucukKalin, Tema.Metin, 214, 92);
            txtKapasite.Name = "txtKapasite";
            txtKapasite.Font = Tema.FontGiris;
            txtKapasite.BorderStyle = BorderStyle.FixedSingle;
            txtKapasite.AutoSize = false;
            txtKapasite.Location = new Point(214, 114);
            txtKapasite.Size = new Size(170, 32);
            txtKapasite.MaxLength = 3;
            txtKapasite.KeyPress += SadeceRakam_KeyPress;

            Label bilgi = new Label();
            bilgi.Text = "Masa durumu (Boş / Dolu) sipariş ve ödeme işlemlerine göre otomatik olarak güncellenir.";
            bilgi.Font = Tema.FontKucuk;
            bilgi.ForeColor = Tema.MetinIkincil;
            bilgi.BackColor = Color.FromArgb(238, 242, 247);
            bilgi.AutoSize = false;
            bilgi.Location = new Point(26, 164);
            bilgi.Size = new Size(372, 52);
            bilgi.Padding = new Padding(10, 0, 10, 0);
            bilgi.TextAlign = ContentAlignment.MiddleLeft;

            btnVazgec.Text = "Vazgeç";
            btnVazgec.Tur = ButonTuru.Ikincil;
            btnVazgec.Location = new Point(178, 250);
            btnVazgec.Size = new Size(100, 38);
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Name = "btnVazgec";

            btnKaydet.Text = duzenleme ? "Kaydet" : "Masayı Ekle";
            btnKaydet.Tur = ButonTuru.Birincil;
            btnKaydet.Ikon = IkonTipi.Onay;
            btnKaydet.Location = new Point(286, 250);
            btnKaydet.Size = new Size(122, 38);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Click += BtnKaydet_Click;

            Controls.Add(lblBaslik);
            Controls.Add(lblAlt);
            Controls.Add(lblMasaNo);
            Controls.Add(txtMasaNo);
            Controls.Add(lblKapasite);
            Controls.Add(txtKapasite);
            Controls.Add(bilgi);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);

            if (duzenleme)
            {
                txtMasaNo.Text = masaNo.ToString();
                txtKapasite.Text = kapasite.ToString();
            }
            else
            {
                txtKapasite.Text = "4";
            }

            AcceptButton = btnKaydet;
            CancelButton = btnVazgec;
            Shown += delegate
            {
                txtMasaNo.Focus();
                txtMasaNo.SelectAll();
            };
        }

        private void SadeceRakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            int masaNo;
            if (!int.TryParse(txtMasaNo.Text.Trim(), out masaNo) || masaNo < 1 || masaNo > 9999)
            {
                Mesajlar.Uyari(this, "Geçerli bir masa numarası giriniz. Örnek: 9", "Hatalı Bilgi");
                txtMasaNo.Focus();
                txtMasaNo.SelectAll();
                return;
            }
            int kapasite;
            if (!int.TryParse(txtKapasite.Text.Trim(), out kapasite) || kapasite < 1 || kapasite > 100)
            {
                Mesajlar.Uyari(this, "Kapasite 1 ile 100 arasında bir sayı olmalıdır.", "Hatalı Bilgi");
                txtKapasite.Focus();
                txtKapasite.SelectAll();
                return;
            }
            MasaNo = masaNo;
            Kapasite = kapasite;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
