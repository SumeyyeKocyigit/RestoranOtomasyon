using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal sealed class OturumBilgi
    {
        public int CalisanID { get; set; }
        public string AdSoyad { get; set; }
        public string Gorev { get; set; }

        public string GorunenAd
        {
            get { return AdSoyad + " (" + Gorev + ")"; }
        }

        public override string ToString()
        {
            return GorunenAd;
        }
    }

    internal sealed class FormGiris : Form
    {
        private readonly Panel pnlKart = new Panel();
        private readonly PictureBox picLogo = new PictureBox();
        private readonly Label lblMarka = new Label();
        private readonly Label lblAlt = new Label();
        private readonly Label lblCalisan = new Label();
        private readonly ComboBox cmbCalisan = new ComboBox();
        private readonly TemaButon btnGiris = new TemaButon();
        private readonly Label lblSaat = new Label();
        private readonly Label lblHata = new Label();
        private readonly Timer saat = new Timer();
        private OturumBilgi oturum;

        public OturumBilgi Oturum { get { return oturum; } }

        public FormGiris()
        {
            Text = "Sevgiden Tatlar · Giriş";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(520, 560);
            BackColor = Color.FromArgb(236, 236, 236);
            Font = Tema.FontNormal;
            DoubleBuffered = true;
            Tema.IkonUygula(this);

            Kurulum();
        }

        private void Kurulum()
        {
            pnlKart.Name = "pnlGirisKart";
            pnlKart.Size = new Size(360, 442);
            pnlKart.BackColor = Color.White;
            pnlKart.Paint += Kart_Paint;

            picLogo.Name = "picGirisLogo";
            picLogo.Size = new Size(92, 92);
            picLogo.Location = new Point(134, 28);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.White;
            Image logo = Tema.Logo();
            if (logo != null) picLogo.Image = logo;

            lblMarka.Name = "lblGirisMarka";
            lblMarka.Text = "Sevgiden Tatlar";
            lblMarka.Font = Tema.Yazi(18F, FontStyle.Bold);
            lblMarka.ForeColor = Tema.Metin;
            lblMarka.BackColor = Color.White;
            lblMarka.AutoSize = false;
            lblMarka.Location = new Point(20, 128);
            lblMarka.Size = new Size(320, 32);
            lblMarka.TextAlign = ContentAlignment.MiddleCenter;

            lblAlt.Name = "lblGirisAlt";
            lblAlt.Text = "Restoran otomasyon sistemi";
            lblAlt.Font = Tema.Yazi(9.5F);
            lblAlt.ForeColor = Tema.MetinIkincil;
            lblAlt.BackColor = Color.White;
            lblAlt.AutoSize = false;
            lblAlt.Location = new Point(20, 160);
            lblAlt.Size = new Size(320, 22);
            lblAlt.TextAlign = ContentAlignment.MiddleCenter;

            lblCalisan.Name = "lblGirisCalisan";
            lblCalisan.Text = "Çalışan seçin";
            lblCalisan.Font = Tema.Yazi(9F);
            lblCalisan.ForeColor = Tema.MetinIkincil;
            lblCalisan.BackColor = Color.White;
            lblCalisan.AutoSize = false;
            lblCalisan.Location = new Point(36, 206);
            lblCalisan.Size = new Size(288, 20);
            lblCalisan.TextAlign = ContentAlignment.MiddleLeft;

            cmbCalisan.Name = "cmbGirisCalisan";
            cmbCalisan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCalisan.Font = Tema.Yazi(10.5F);
            cmbCalisan.Location = new Point(36, 230);
            cmbCalisan.Size = new Size(288, 32);
            cmbCalisan.SelectedIndexChanged += delegate { btnGiris.Enabled = cmbCalisan.SelectedItem is OturumBilgi; };

            btnGiris.Name = "btnGirisYap";
            btnGiris.Text = "Giriş yap";
            btnGiris.Tur = ButonTuru.Ikincil;
            btnGiris.Font = Tema.Yazi(11F, FontStyle.Bold);
            btnGiris.Size = new Size(288, 42);
            btnGiris.Location = new Point(36, 282);
            btnGiris.Enabled = false;
            btnGiris.Click += delegate { GirisYap(); };

            lblHata.Name = "lblGirisHata";
            lblHata.Font = Tema.Yazi(8.4F);
            lblHata.ForeColor = Tema.Kirmizi;
            lblHata.BackColor = Color.White;
            lblHata.AutoSize = false;
            lblHata.Location = new Point(28, 330);
            lblHata.Size = new Size(304, 48);
            lblHata.TextAlign = ContentAlignment.TopCenter;

            lblSaat.Name = "lblGirisSaat";
            lblSaat.Font = Tema.Yazi(8.6F);
            lblSaat.ForeColor = Tema.MetinSoluk;
            lblSaat.BackColor = Color.White;
            lblSaat.AutoSize = false;
            lblSaat.Location = new Point(20, 384);
            lblSaat.Size = new Size(320, 22);
            lblSaat.TextAlign = ContentAlignment.MiddleCenter;

            pnlKart.Controls.Add(picLogo);
            pnlKart.Controls.Add(lblMarka);
            pnlKart.Controls.Add(lblAlt);
            pnlKart.Controls.Add(lblCalisan);
            pnlKart.Controls.Add(cmbCalisan);
            pnlKart.Controls.Add(btnGiris);
            pnlKart.Controls.Add(lblHata);
            pnlKart.Controls.Add(lblSaat);
            Controls.Add(pnlKart);

            AcceptButton = btnGiris;
            Resize += delegate { KartYerlestir(); };
            KartYerlestir();
            SaatGuncelle();

            saat.Interval = 1000;
            saat.Tick += delegate { SaatGuncelle(); };

            Shown += delegate
            {
                saat.Start();
                cmbCalisan.Focus();
                BeginInvoke(new Action(CalisanlariYukle));
            };
        }

        private void KartYerlestir()
        {
            pnlKart.Location = new Point(
                Math.Max(16, (ClientSize.Width - pnlKart.Width) / 2),
                Math.Max(16, (ClientSize.Height - pnlKart.Height) / 2));
        }

        private void Kart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF alan = new RectangleF(0.5f, 0.5f, pnlKart.Width - 1.5f, pnlKart.Height - 1.5f);
            using (GraphicsPath yol = Tema.YuvarlakYol(alan, 10f))
            using (Pen kalem = new Pen(Color.FromArgb(210, 214, 220)))
            {
                g.DrawPath(kalem, yol);
            }
        }

        private void SaatGuncelle()
        {
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm", Tema.Kultur);
        }

        private void CalisanlariYukle()
        {
            cmbCalisan.Items.Clear();
            cmbCalisan.Items.Add("Seçiniz");
            cmbCalisan.SelectedIndex = 0;
            btnGiris.Enabled = false;
            lblHata.Text = string.Empty;

            try
            {
                DataTable tablo = Veri.Tablo("sp_CalisanRead");
                foreach (DataRow satir in tablo.Rows)
                {
                    cmbCalisan.Items.Add(new OturumBilgi
                    {
                        CalisanID = Convert.ToInt32(satir["CalisanID"]),
                        AdSoyad = (Convert.ToString(satir["Ad"]) + " " + Convert.ToString(satir["Soyad"])).Trim(),
                        Gorev = Convert.ToString(satir["Gorev"])
                    });
                }

                if (tablo.Rows.Count == 0)
                {
                    lblHata.Text = "Kayıtlı çalışan bulunamadı. Önce Çalışanlar ekranından personel ekleyin.";
                }
            }
            catch (Exception ex)
            {
                lblHata.Text = "Çalışan listesi yüklenemedi. " + Veri.KullaniciMesaji(ex);
            }
        }

        private void GirisYap()
        {
            OturumBilgi secilen = cmbCalisan.SelectedItem as OturumBilgi;
            if (secilen == null)
            {
                lblHata.Text = "Giriş için listeden bir çalışan seçiniz.";
                return;
            }

            oturum = secilen;
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            saat.Stop();
            saat.Dispose();
            base.OnFormClosed(e);
        }
    }
}
