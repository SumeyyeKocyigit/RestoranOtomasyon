using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class FormOdemeAl : Form
    {
        private readonly int? onSiparisID;
        private readonly ComboBox cboSiparis = new ComboBox();
        private readonly TemaButon btnNakit = new TemaButon();
        private readonly TemaButon btnKart = new TemaButon();
        private readonly TemaButon btnTamam = new TemaButon();
        private readonly TemaButon btnVazgec = new TemaButon();
        private readonly TemaButon btnFis = new TemaButon();
        private readonly Label lblBilgi1 = new Label();
        private readonly Label lblBilgi2 = new Label();
        private readonly Label lblTutarEtiket = new Label();
        private readonly Label lblTutar = new Label();
        private string odemeTuru = "Nakit";
        private DataTable acikSiparisler;

        public int OdenenSiparisID { get; private set; }
        public string BasariMesaji { get; private set; }

        public FormOdemeAl(int? siparisID)
        {
            onSiparisID = siparisID;
            Text = "Ödeme Al";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(524, 454);
            BackColor = Tema.GirisArka;
            Font = Tema.FontNormal;
            Tema.IkonUygula(this);

            Controls.Add(Tema.Etiket("Ödeme Al", Tema.Yazi(14F, FontStyle.Bold), Tema.Metin, 24, 18));
            Controls.Add(Tema.Etiket("Açık siparişi seçin, ödeme türünü belirleyin ve tahsilatı tamamlayın.", Tema.FontKucuk, Tema.MetinIkincil, 26, 48));

            Controls.Add(Tema.Etiket("Açık Sipariş", Tema.FontKucukKalin, Tema.Metin, 26, 86));
            cboSiparis.Name = "cboSiparis";
            cboSiparis.Font = Tema.FontGiris;
            cboSiparis.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSiparis.Location = new Point(26, 108);
            cboSiparis.Size = new Size(472, 28);
            cboSiparis.DropDownWidth = 500;
            cboSiparis.SelectedIndexChanged += CboSiparis_SelectedIndexChanged;
            Controls.Add(cboSiparis);

            TemaKart ozet = new TemaKart();
            ozet.Name = "pnlOzet";
            ozet.Location = new Point(26, 152);
            ozet.Size = new Size(472, 112);

            lblBilgi1.AutoSize = false;
            lblBilgi1.AutoEllipsis = true;
            lblBilgi1.Font = Tema.FontNormal;
            lblBilgi1.ForeColor = Tema.Metin;
            lblBilgi1.BackColor = Color.White;
            lblBilgi1.Location = new Point(18, 20);
            lblBilgi1.Size = new Size(250, 22);
            lblBilgi1.Text = "-";

            lblBilgi2.AutoSize = false;
            lblBilgi2.AutoEllipsis = true;
            lblBilgi2.Font = Tema.FontNormal;
            lblBilgi2.ForeColor = Tema.Metin;
            lblBilgi2.BackColor = Color.White;
            lblBilgi2.Location = new Point(18, 48);
            lblBilgi2.Size = new Size(250, 22);
            lblBilgi2.Text = "-";

            Label lblTarih = new Label();
            lblTarih.Name = "lblSiparisTarihi";
            lblTarih.AutoSize = false;
            lblTarih.Font = Tema.FontKucuk;
            lblTarih.ForeColor = Tema.MetinIkincil;
            lblTarih.BackColor = Color.White;
            lblTarih.Location = new Point(18, 78);
            lblTarih.Size = new Size(250, 18);
            lblTarih.Text = string.Empty;

            lblTutarEtiket.AutoSize = false;
            lblTutarEtiket.Font = Tema.FontKucukKalin;
            lblTutarEtiket.ForeColor = Tema.MetinIkincil;
            lblTutarEtiket.BackColor = Color.White;
            lblTutarEtiket.TextAlign = ContentAlignment.MiddleRight;
            lblTutarEtiket.Text = "SİPARİŞ TUTARI";
            lblTutarEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTutarEtiket.Location = new Point(280, 22);
            lblTutarEtiket.Size = new Size(172, 18);

            lblTutar.AutoSize = false;
            lblTutar.Font = Tema.Yazi(20F, FontStyle.Bold);
            lblTutar.ForeColor = Tema.AmberKoyu;
            lblTutar.BackColor = Color.White;
            lblTutar.TextAlign = ContentAlignment.MiddleRight;
            lblTutar.Text = "0,00 ₺";
            lblTutar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTutar.Location = new Point(280, 42);
            lblTutar.Size = new Size(172, 38);

            ozet.Resize += delegate
            {
                lblTutarEtiket.Left = ozet.Width - lblTutarEtiket.Width - 18;
                lblTutar.Left = lblTutarEtiket.Left;
                lblBilgi1.Width = Math.Max(80, lblTutarEtiket.Left - 30);
                lblBilgi2.Width = Math.Max(80, lblTutarEtiket.Left - 30);
            };

            ozet.Controls.Add(lblTarih);
            ozet.Controls.Add(lblBilgi2);
            ozet.Controls.Add(lblBilgi1);
            ozet.Controls.Add(lblTutar);
            ozet.Controls.Add(lblTutarEtiket);
            Controls.Add(ozet);

            Controls.Add(Tema.Etiket("Ödeme Türü", Tema.FontKucukKalin, Tema.Metin, 26, 278));

            btnNakit.Name = "btnNakit";
            btnNakit.Text = "Nakit";
            btnNakit.Ikon = IkonTipi.Para;
            btnNakit.Location = new Point(26, 300);
            btnNakit.Size = new Size(228, 44);
            btnNakit.Click += delegate { OdemeTuruSec("Nakit"); };
            Controls.Add(btnNakit);

            btnKart.Name = "btnKart";
            btnKart.Text = "Kart";
            btnKart.Ikon = IkonTipi.Odeme;
            btnKart.Location = new Point(270, 300);
            btnKart.Size = new Size(228, 44);
            btnKart.Click += delegate { OdemeTuruSec("Kart"); };
            Controls.Add(btnKart);

            btnFis.Name = "btnFis";
            btnFis.Text = "Fiş Önizle";
            btnFis.Tur = ButonTuru.Ikincil;
            btnFis.Ikon = IkonTipi.Fis;
            btnFis.Location = new Point(26, 392);
            btnFis.Size = new Size(128, 40);
            btnFis.Click += BtnFis_Click;
            Controls.Add(btnFis);

            btnVazgec.Name = "btnVazgec";
            btnVazgec.Text = "Vazgeç";
            btnVazgec.Tur = ButonTuru.Ikincil;
            btnVazgec.Location = new Point(196, 392);
            btnVazgec.Size = new Size(98, 40);
            btnVazgec.DialogResult = DialogResult.Cancel;
            Controls.Add(btnVazgec);

            btnTamam.Name = "btnTamam";
            btnTamam.Text = "Ödemeyi Tamamla";
            btnTamam.Tur = ButonTuru.Basari;
            btnTamam.Ikon = IkonTipi.Onay;
            btnTamam.Location = new Point(302, 392);
            btnTamam.Size = new Size(196, 40);
            btnTamam.Click += BtnTamam_Click;
            Controls.Add(btnTamam);

            CancelButton = btnVazgec;
            OdemeTuruSec("Nakit");

            Load += delegate { SiparisleriYukle(); };
        }

        private void SiparisleriYukle()
        {
            try
            {
                DataTable siparisler = Veri.Tablo("sp_SiparisRead");
                acikSiparisler = new DataTable("AcikSiparisler");
                acikSiparisler.Columns.Add("SiparisID", typeof(int));
                acikSiparisler.Columns.Add("MasaNo", typeof(int));
                acikSiparisler.Columns.Add("Musteri", typeof(string));
                acikSiparisler.Columns.Add("Garson", typeof(string));
                acikSiparisler.Columns.Add("Tarih", typeof(DateTime));
                acikSiparisler.Columns.Add("ToplamTutar", typeof(decimal));
                acikSiparisler.Columns.Add("Gosterim", typeof(string));

                int secilecek = -1;
                foreach (DataRow satir in siparisler.Rows)
                {
                    if (Tema.MetinAl(satir["Durum"]) != "Açık") continue;
                    int id = Convert.ToInt32(satir["SiparisID"]);
                    int masaNo = Convert.ToInt32(satir["MasaNo"]);
                    decimal tutar = Tema.Ondalik(satir["ToplamTutar"]);
                    string musteri = satir["MusteriID"] == DBNull.Value || satir["MusteriID"] == null ? "Misafir" : Tema.MetinAl(satir["MusteriAdSoyad"]);
                    string garson = Tema.MetinAl(satir["CalisanAdSoyad"]);
                    DateTime tarih = Convert.ToDateTime(satir["Tarih"]);
                    string gosterim = "#" + id + "  ·  Masa " + masaNo + "  ·  " + Tema.Para(tutar) + (tutar <= 0m ? "  (ürün eklenmemiş)" : string.Empty);
                    acikSiparisler.Rows.Add(id, masaNo, musteri, garson, tarih, tutar, gosterim);
                    if (onSiparisID.HasValue && onSiparisID.Value == id) secilecek = id;
                }

                cboSiparis.DisplayMember = "Gosterim";
                cboSiparis.ValueMember = "SiparisID";
                cboSiparis.DataSource = acikSiparisler;

                if (acikSiparisler.Rows.Count == 0)
                {
                    btnTamam.Enabled = false;
                    btnFis.Enabled = false;
                    cboSiparis.Enabled = false;
                    OzetTemizle();
                    Shown += delegate
                    {
                        Mesajlar.Uyari(this, "Ödeme alınabilecek açık sipariş bulunmuyor.\n\nÖnce Siparişler ekranından bir sipariş açıp ürün eklemelisiniz.", "Açık Sipariş Yok");
                        DialogResult = DialogResult.Cancel;
                        Close();
                    };
                    return;
                }

                if (secilecek > 0)
                {
                    cboSiparis.SelectedValue = secilecek;
                }
                else
                {
                    cboSiparis.SelectedIndex = 0;
                }
                OzetGuncelle();
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(this, "Açık siparişler yüklenemedi.", ex);
            }
        }

        private DataRowView SeciliSatir()
        {
            return cboSiparis.SelectedItem as DataRowView;
        }

        private void CboSiparis_SelectedIndexChanged(object sender, EventArgs e)
        {
            OzetGuncelle();
        }

        private void OzetTemizle()
        {
            lblBilgi1.Text = "Açık sipariş bulunmuyor.";
            lblBilgi2.Text = string.Empty;
            Label tarih = lblTutarEtiket.Parent != null ? lblTutarEtiket.Parent.Controls["lblSiparisTarihi"] as Label : null;
            if (tarih != null) tarih.Text = string.Empty;
            lblTutar.Text = "0,00 ₺";
            btnTamam.Enabled = false;
            btnFis.Enabled = false;
        }

        private void OzetGuncelle()
        {
            DataRowView satir = SeciliSatir();
            if (satir == null)
            {
                OzetTemizle();
                return;
            }
            int masaNo = Convert.ToInt32(satir["MasaNo"]);
            decimal tutar = Tema.Ondalik(satir["ToplamTutar"]);
            lblBilgi1.Text = "Masa " + masaNo + " · Garson: " + Tema.MetinAl(satir["Garson"]);
            lblBilgi2.Text = "Müşteri: " + Tema.MetinAl(satir["Musteri"]);
            Label tarih = lblTutarEtiket.Parent != null ? lblTutarEtiket.Parent.Controls["lblSiparisTarihi"] as Label : null;
            if (tarih != null) tarih.Text = "Sipariş tarihi: " + Tema.Tarih(Convert.ToDateTime(satir["Tarih"]));
            lblTutar.Text = Tema.Para(tutar);
            bool uygun = tutar > 0m;
            btnTamam.Enabled = uygun;
            btnFis.Enabled = true;
        }

        private void OdemeTuruSec(string tur)
        {
            odemeTuru = tur;
            btnNakit.Tur = tur == "Nakit" ? ButonTuru.Basari : ButonTuru.Ikincil;
            btnKart.Tur = tur == "Kart" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnNakit.Invalidate();
            btnKart.Invalidate();
        }

        private void BtnFis_Click(object sender, EventArgs e)
        {
            DataRowView satir = SeciliSatir();
            if (satir == null) return;
            int siparisID = Convert.ToInt32(satir["SiparisID"]);
            using (FormFis fis = new FormFis(siparisID))
            {
                fis.ShowDialog(this);
            }
        }

        private void BtnTamam_Click(object sender, EventArgs e)
        {
            DataRowView satir = SeciliSatir();
            if (satir == null)
            {
                Mesajlar.Uyari(this, "Lütfen ödeme alınacak siparişi seçiniz.", "Eksik Bilgi");
                return;
            }
            int siparisID = Convert.ToInt32(satir["SiparisID"]);
            int masaNo = Convert.ToInt32(satir["MasaNo"]);
            decimal tutar = Tema.Ondalik(satir["ToplamTutar"]);
            if (tutar <= 0m)
            {
                Mesajlar.Uyari(this, "Bu siparişte ürün bulunmuyor. Ödeme almadan önce siparişe ürün ekleyiniz.", "Ürün Yok");
                return;
            }

            string onay = "Sipariş #" + siparisID + " (Masa " + masaNo + ") için\n\n" +
                          "Ödeme türü : " + odemeTuru + "\n" +
                          "Tutar         : " + Tema.Para(tutar) + "\n\n" +
                          "Ödeme alınsın mı?";
            if (!Mesajlar.Onay(this, onay, "Ödeme Onayı")) return;

            try
            {
                btnTamam.Enabled = false;
                Islemler.OdemeAl(siparisID, odemeTuru);
                OdenenSiparisID = siparisID;
                BasariMesaji = "Sipariş #" + siparisID + " için " + Tema.Para(tutar) + " " + odemeTuru + " ödeme alındı.\nSipariş 'Ödendi' durumuna geçti; fişi Ödemeler ekranından yazdırabilirsiniz.";
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                btnTamam.Enabled = true;
                Mesajlar.Hata(this, "Ödeme alınamadı.", ex);
            }
        }
    }
}
