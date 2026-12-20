using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class MasaKarti : TemaKart
    {
        private readonly TemaButon btnAna = new TemaButon();
        private readonly TemaButon btnDuzenle = new TemaButon();
        private readonly TemaButon btnSil = new TemaButon();
        private string durum = "Boş";
        private decimal acikTutar;
        private string garsonAdi = string.Empty;

        public int MasaID { get; private set; }
        public int MasaNo { get; private set; }
        public int Kapasite { get; private set; }
        public int AcikSiparisID { get; private set; }
        public string Durum { get { return durum; } }

        public event EventHandler AnaButonTiklandi;
        public event EventHandler DuzenleTiklandi;
        public event EventHandler SilTiklandi;

        public MasaKarti(int masaID, int masaNo, int kapasite, string masaDurum, int acikSiparisID, decimal tutar, string garson)
        {
            MasaID = masaID;
            MasaNo = masaNo;
            Kapasite = kapasite;
            AcikSiparisID = acikSiparisID;
            acikTutar = tutar;
            garsonAdi = garson ?? string.Empty;
            durum = masaDurum;
            Size = new Size(256, 188);
            Margin = new Padding(0, 0, 14, 14);
            Name = "masaKarti_" + masaNo;
            AccessibleName = "Masa " + masaNo + " - " + durum;

            btnAna.Name = "btnMasaAna_" + masaNo;
            btnAna.Location = new Point(16, 136);
            btnAna.Size = new Size(150, 36);
            if (durum == "Dolu")
            {
                btnAna.Text = "Siparişi Gör";
                btnAna.Tur = ButonTuru.Koyu;
                btnAna.Ikon = IkonTipi.SagOk;
            }
            else
            {
                btnAna.Text = "Sipariş Aç";
                btnAna.Tur = ButonTuru.Birincil;
                btnAna.Ikon = IkonTipi.Ekle;
            }
            btnAna.Click += delegate { EventHandler olay = AnaButonTiklandi; if (olay != null) olay(this, EventArgs.Empty); };

            btnDuzenle.Name = "btnMasaDuzenle_" + masaNo;
            btnDuzenle.AccessibleName = "Masayı düzenle";
            btnDuzenle.Tur = ButonTuru.Ikincil;
            btnDuzenle.Ikon = IkonTipi.Duzenle;
            btnDuzenle.IkonSadece = true;
            btnDuzenle.Size = new Size(36, 36);
            btnDuzenle.Location = new Point(172, 136);
            btnDuzenle.Click += delegate { EventHandler olay = DuzenleTiklandi; if (olay != null) olay(this, EventArgs.Empty); };

            btnSil.Name = "btnMasaSil_" + masaNo;
            btnSil.AccessibleName = "Masayı sil";
            btnSil.Tur = ButonTuru.TehlikeYumusak;
            btnSil.Ikon = IkonTipi.Sil;
            btnSil.IkonSadece = true;
            btnSil.Size = new Size(36, 36);
            btnSil.Location = new Point(212, 136);
            btnSil.Click += delegate { EventHandler olay = SilTiklandi; if (olay != null) olay(this, EventArgs.Empty); };

            Controls.Add(btnAna);
            Controls.Add(btnDuzenle);
            Controls.Add(btnSil);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color pilArka, pilYazi;
            Tema.DurumRenkleri(durum, out pilArka, out pilYazi);
            Size pilBoyut = TextRenderer.MeasureText(g, durum, Tema.FontPil, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            int pilGenislik = Math.Max(54, pilBoyut.Width + 22);
            RectangleF pil = new RectangleF(Width - 18 - pilGenislik, 16, pilGenislik, 24);
            Tema.YuvarlakDoldur(g, pil, 12f, pilArka);
            TextRenderer.DrawText(g, durum, Tema.FontPil, Rectangle.Round(pil), pilYazi, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(g, "Masa " + MasaNo, Tema.FontMasaNo, new Rectangle(18, 14, Width - pilGenislik - 50, 28), Tema.Metin, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            Tema.IkonCiz(g, new Rectangle(18, 46, 14, 14), IkonTipi.Kisi, Tema.MetinIkincil);
            TextRenderer.DrawText(g, Kapasite + " kişilik", Tema.FontKucuk, new Rectangle(37, 43, Width - 55, 20), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            using (Pen cizgi = new Pen(Tema.KenarCizgi))
            {
                g.DrawLine(cizgi, 18, 71, Width - 18, 71);
            }

            if (durum == "Dolu")
            {
                string siparisMetni = AcikSiparisID > 0 ? "Açık sipariş #" + AcikSiparisID : "Açık sipariş";
                TextRenderer.DrawText(g, siparisMetni, Tema.FontKucukKalin, new Rectangle(18, 79, Width - 36, 18), Tema.Metin, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, Tema.Para(acikTutar), Tema.FontKartBaslik, new Rectangle(18, 97, Width - 36, 24), Tema.Metin, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, "Garson: " + garsonAdi, Tema.Yazi(8.5F), new Rectangle(18, 118, Width - 36, 16), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
            else
            {
                using (SolidBrush yesil = new SolidBrush(Tema.Yesil))
                {
                    g.FillEllipse(yesil, 19, 101, 8, 8);
                }
                TextRenderer.DrawText(g, "Hizmete hazır", Tema.Yazi(9.5F), new Rectangle(34, 94, Width - 52, 22), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }
    }

    internal class OzetPili : Control
    {
        private readonly Color arka;
        private readonly Color yazi;

        public OzetPili(string metin, Color arkaRenk, Color yaziRenk)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = metin;
            arka = arkaRenk;
            yazi = yaziRenk;
            Font = Tema.FontKucukKalin;
            Size = new Size(TextRenderer.MeasureText(metin, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width + 30, 28);
            Margin = new Padding(0, 6, 8, 6);
            TabStop = false;
            AccessibleName = metin;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Tema.ArkaPlan);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Tema.YuvarlakDoldur(g, new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), 14f, arka);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, yazi, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    internal class SayfaMasalar : SayfaBase
    {
        private readonly FlowLayoutPanel pnlOzet = new FlowLayoutPanel();
        private readonly FlowLayoutPanel pnlMasalar = new FlowLayoutPanel();
        private readonly TemaButon btnYeniMasa = new TemaButon();
        private readonly List<MasaKarti> kartlar = new List<MasaKarti>();

        public SayfaMasalar(IAnaKabuk kabuk) : base(kabuk)
        {
            Kurulum();
        }

        private void Kurulum()
        {
            Panel pnlUst = new Panel();
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 52;
            pnlUst.BackColor = Tema.ArkaPlan;

            Panel pnlYeni = new Panel();
            pnlYeni.Dock = DockStyle.Right;
            pnlYeni.Width = 164;
            pnlYeni.Padding = new Padding(6, 4, 0, 6);
            pnlYeni.BackColor = Tema.ArkaPlan;

            btnYeniMasa.Name = "btnYeniMasa";
            btnYeniMasa.Text = "Yeni Masa";
            btnYeniMasa.Tur = ButonTuru.Birincil;
            btnYeniMasa.Ikon = IkonTipi.Ekle;
            btnYeniMasa.Dock = DockStyle.Fill;
            btnYeniMasa.Click += BtnYeniMasa_Click;
            pnlYeni.Controls.Add(btnYeniMasa);

            pnlOzet.Name = "pnlOzet";
            pnlOzet.Dock = DockStyle.Fill;
            pnlOzet.FlowDirection = FlowDirection.LeftToRight;
            pnlOzet.WrapContents = false;
            pnlOzet.AutoScroll = false;
            pnlOzet.BackColor = Tema.ArkaPlan;
            pnlOzet.Padding = new Padding(0, 0, 0, 0);

            pnlUst.Controls.Add(pnlOzet);
            pnlUst.Controls.Add(pnlYeni);

            pnlMasalar.Name = "pnlMasalar";
            pnlMasalar.Dock = DockStyle.Fill;
            pnlMasalar.FlowDirection = FlowDirection.LeftToRight;
            pnlMasalar.WrapContents = true;
            pnlMasalar.AutoScroll = true;
            pnlMasalar.BackColor = Tema.ArkaPlan;
            pnlMasalar.Padding = new Padding(0, 8, 0, 0);

            Controls.Add(pnlMasalar);
            Controls.Add(pnlUst);
        }

        public override void Yenile()
        {
            try
            {
                DataTable masalar = Veri.Tablo("sp_MasaRead");
                DataTable siparisler = Veri.Tablo("sp_SiparisRead");

                pnlMasalar.SuspendLayout();
                foreach (Control kontrol in pnlMasalar.Controls)
                {
                    kontrol.Dispose();
                }
                pnlMasalar.Controls.Clear();
                kartlar.Clear();

                int bos = 0;
                int dolu = 0;

                foreach (DataRow masa in masalar.Rows)
                {
                    int masaID = Convert.ToInt32(masa["MasaID"]);
                    int masaNo = Convert.ToInt32(masa["MasaNo"]);
                    int kapasite = Convert.ToInt32(masa["Kapasite"]);

                    DataRow acik = null;
                    foreach (DataRow siparis in siparisler.Rows)
                    {
                        if (Convert.ToInt32(siparis["MasaID"]) == masaID && Tema.MetinAl(siparis["Durum"]) == "Açık")
                        {
                            acik = siparis;
                            break;
                        }
                    }

                    int acikID = acik != null ? Convert.ToInt32(acik["SiparisID"]) : 0;
                    decimal tutar = acik != null ? Tema.Ondalik(acik["ToplamTutar"]) : 0m;
                    string garson = acik != null ? Tema.MetinAl(acik["CalisanAdSoyad"]) : string.Empty;
                    string durum = acik != null ? "Dolu" : "Boş";
                    if (durum == "Dolu") dolu++; else bos++;

                    MasaKarti kart = new MasaKarti(masaID, masaNo, kapasite, durum, acikID, tutar, garson);
                    kart.AnaButonTiklandi += Kart_AnaButonTiklandi;
                    kart.DuzenleTiklandi += Kart_DuzenleTiklandi;
                    kart.SilTiklandi += Kart_SilTiklandi;
                    kartlar.Add(kart);
                    pnlMasalar.Controls.Add(kart);
                }

                if (masalar.Rows.Count == 0)
                {
                    Label bosEtiket = new Label();
                    bosEtiket.Text = "Henüz masa tanımlanmamış. Sağ üstteki 'Yeni Masa' düğmesiyle masa ekleyebilirsiniz.";
                    bosEtiket.Font = Tema.FontNormal;
                    bosEtiket.ForeColor = Tema.MetinIkincil;
                    bosEtiket.AutoSize = false;
                    bosEtiket.Size = new Size(620, 60);
                    bosEtiket.TextAlign = ContentAlignment.MiddleLeft;
                    pnlMasalar.Controls.Add(bosEtiket);
                }

                int toplam = masalar.Rows.Count;
                int doluluk = toplam > 0 ? (int)Math.Round(dolu * 100.0 / toplam) : 0;
                OzetleriDoldur(toplam, bos, dolu, doluluk);

                pnlMasalar.ResumeLayout();
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Masalar yüklenemedi.", ex);
            }
        }

        private void OzetleriDoldur(int toplam, int bos, int dolu, int doluluk)
        {
            pnlOzet.SuspendLayout();
            foreach (Control kontrol in pnlOzet.Controls)
            {
                kontrol.Dispose();
            }
            pnlOzet.Controls.Clear();
            pnlOzet.Controls.Add(new OzetPili("Toplam " + toplam + " masa", Color.FromArgb(226, 232, 240), Tema.Metin));
            pnlOzet.Controls.Add(new OzetPili("Boş: " + bos, Tema.YesilAcik, Tema.YesilKoyu));
            pnlOzet.Controls.Add(new OzetPili("Dolu: " + dolu, Tema.TuruncuAcik, Tema.TuruncuKoyu));
            pnlOzet.Controls.Add(new OzetPili("Doluluk: %" + doluluk, Tema.MaviAcik, Tema.MaviKoyu));
            pnlOzet.ResumeLayout();
        }

        private void Kart_AnaButonTiklandi(object sender, EventArgs e)
        {
            MasaKarti kart = sender as MasaKarti;
            if (kart == null) return;
            if (kart.Durum == "Dolu")
            {
                if (kart.AcikSiparisID > 0)
                {
                    Kabuk.SiparisiGoster(kart.AcikSiparisID);
                }
                else
                {
                    Mesajlar.Uyari(FindForm(), "Bu masaya ait açık sipariş bulunamadı. Siparişler ekranından kontrol ediniz.");
                }
            }
            else
            {
                Kabuk.YeniSiparisBaslat(kart.MasaID);
            }
        }

        private void Kart_DuzenleTiklandi(object sender, EventArgs e)
        {
            MasaKarti kart = sender as MasaKarti;
            if (kart == null) return;
            using (FormMasaDuzenle dialog = new FormMasaDuzenle(kart.MasaID, kart.MasaNo, kart.Kapasite, kart.Durum))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    Islemler.MasaGuncelle(kart.MasaID, dialog.MasaNo, dialog.Kapasite, kart.Durum);
                    Mesajlar.Bilgi(FindForm(), "Masa " + dialog.MasaNo + " güncellendi.");
                    Yenile();
                }
                catch (Exception ex)
                {
                    Mesajlar.Hata(FindForm(), "Masa güncellenemedi.", ex);
                }
            }
        }

        private void Kart_SilTiklandi(object sender, EventArgs e)
        {
            MasaKarti kart = sender as MasaKarti;
            if (kart == null) return;
            if (!Mesajlar.Onay(FindForm(), "Masa " + kart.MasaNo + " silinsin mi?\n\nSiparişi bulunan masalar silinemez.", "Masa Silme Onayı")) return;
            try
            {
                Islemler.MasaSil(kart.MasaID);
                Mesajlar.Bilgi(FindForm(), "Masa " + kart.MasaNo + " silindi.");
                Yenile();
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Masa silinemedi.", ex);
            }
        }

        private void BtnYeniMasa_Click(object sender, EventArgs e)
        {
            using (FormMasaDuzenle dialog = new FormMasaDuzenle())
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    Islemler.MasaEkle(dialog.MasaNo, dialog.Kapasite);
                    Mesajlar.Bilgi(FindForm(), "Masa " + dialog.MasaNo + " oluşturuldu.");
                    Yenile();
                }
                catch (Exception ex)
                {
                    Mesajlar.Hata(FindForm(), "Masa eklenemedi.", ex);
                }
            }
        }
    }
}
