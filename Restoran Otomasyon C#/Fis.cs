using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal sealed class FisKalemi
    {
        public string UrunAdi = string.Empty;
        public int Adet;
        public decimal BirimFiyat;
        public decimal SatirTutar;
    }

    internal sealed class FisBilgi
    {
        public string FisNo = string.Empty;
        public int SiparisID;
        public int MasaNo;
        public string Garson = string.Empty;
        public string Musteri = "Misafir";
        public DateTime SiparisTarihi;
        public DateTime? OdemeTarihi;
        public string Durum = string.Empty;
        public string OdemeTuru = string.Empty;
        public decimal Toplam;
        public readonly List<FisKalemi> Kalemler = new List<FisKalemi>();

        public bool Odendi { get { return Durum == "Ödendi"; } }

        public static FisBilgi Yukle(int siparisID)
        {
            DataTable siparisler = Veri.Tablo("sp_SiparisRead");
            DataRow siparis = null;
            foreach (DataRow satir in siparisler.Rows)
            {
                if (Convert.ToInt32(satir["SiparisID"]) == siparisID)
                {
                    siparis = satir;
                    break;
                }
            }
            if (siparis == null)
            {
                throw new InvalidOperationException("Sipariş bulunamadı. Fiş oluşturulamıyor. (Sipariş #" + siparisID + ")");
            }

            FisBilgi bilgi = new FisBilgi();
            bilgi.SiparisID = siparisID;
            bilgi.FisNo = "ST-" + siparisID.ToString("D6");
            bilgi.MasaNo = Convert.ToInt32(siparis["MasaNo"]);
            bilgi.Garson = Tema.MetinAl(siparis["CalisanAdSoyad"]);
            bilgi.Musteri = siparis["MusteriID"] == DBNull.Value ? "Misafir" : Tema.MetinAl(siparis["MusteriAdSoyad"]);
            bilgi.SiparisTarihi = Convert.ToDateTime(siparis["Tarih"]);
            bilgi.Durum = Tema.MetinAl(siparis["Durum"]);
            bilgi.Toplam = Tema.Ondalik(siparis["ToplamTutar"]);

            DataTable detaylar = Veri.Tablo("sp_SiparisDetayRead", Veri.Int("@SiparisID", siparisID));
            foreach (DataRow satir in detaylar.Rows)
            {
                FisKalemi kalem = new FisKalemi();
                kalem.UrunAdi = Tema.MetinAl(satir["UrunAdi"]);
                kalem.Adet = Convert.ToInt32(satir["Adet"]);
                kalem.BirimFiyat = Tema.Ondalik(satir["BirimFiyat"]);
                kalem.SatirTutar = Tema.Ondalik(satir["SatirTutar"]);
                bilgi.Kalemler.Add(kalem);
            }

            DataTable odemeler = Veri.Tablo("sp_OdemeRead");
            foreach (DataRow satir in odemeler.Rows)
            {
                if (Convert.ToInt32(satir["SiparisID"]) != siparisID) continue;
                bilgi.OdemeTuru = Tema.MetinAl(satir["OdemeTuru"]);
                bilgi.OdemeTarihi = Convert.ToDateTime(satir["OdemeTarihi"]);
                break;
            }
            return bilgi;
        }
    }

    internal enum FisBoyut
    {
        Termal80
    }

    internal enum FisKomutTipi
    {
        Metin,
        Cizgi,
        Kutu
    }

    internal sealed class FisKomutu
    {
        public FisKomutTipi Tip;
        public RectangleF Alan;
        public string Metin = string.Empty;
        public Font Yazi;
        public Color Renk;
        public StringFormat Bicim;
        public float X1, Y1, X2, Y2;
        public float Kalinlik = 0.2f;
        public bool Kesikli;
        public float Yaricap;
        public Color Dolgu;
    }

    internal sealed class FisSayfasi
    {
        public float Genislik;
        public float Yukseklik;
        public bool Termal;
        public readonly List<FisKomutu> Komutlar = new List<FisKomutu>();
    }

    internal static class FisBicim
    {
        public static readonly StringFormat SolOrta = Yap(StringAlignment.Near, StringAlignment.Center);
        public static readonly StringFormat SagOrta = Yap(StringAlignment.Far, StringAlignment.Center);
        public static readonly StringFormat Orta = Yap(StringAlignment.Center, StringAlignment.Center);

        private static StringFormat Yap(StringAlignment yatay, StringAlignment dikey)
        {
            StringFormat bicim = new StringFormat();
            bicim.Alignment = yatay;
            bicim.LineAlignment = dikey;
            bicim.FormatFlags = StringFormatFlags.NoWrap;
            bicim.Trimming = StringTrimming.EllipsisCharacter;
            return bicim;
        }
    }

    internal static class FisFontlar
    {
        public static readonly Font TMarka = new Font("Segoe UI", 18.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TAlt = new Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TEtiket = new Font("Segoe UI", 8.3F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font TDeger = new Font("Segoe UI", 8.3F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TUrun = new Font("Segoe UI", 8.8F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TUrunAlt = new Font("Segoe UI", 7.6F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font TToplamEtiket = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TToplam = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TNot = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font TNotKalin = new Font("Segoe UI", 8.2F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font TKucuk = new Font("Segoe UI", 6.9F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font TBanner = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
    }

    internal static class FisYerlesim
    {
        private static readonly Color Koyu = Color.FromArgb(15, 23, 42);
        private static readonly Color Lacivert = Color.FromArgb(15, 23, 42);
        private static readonly Color Gri = Color.FromArgb(100, 116, 139);
        private static readonly Color Soluk = Color.FromArgb(148, 163, 184);
        private static readonly Color CizgiRenk = Color.FromArgb(226, 232, 240);
        private static readonly Color Amber = Color.FromArgb(245, 158, 11);

        public static List<FisSayfasi> Olustur(FisBilgi bilgi)
        {
            List<FisSayfasi> sayfalar = new List<FisSayfasi>();
            if (bilgi == null) return sayfalar;

            using (Bitmap olcum = new Bitmap(1, 1))
            {
                olcum.SetResolution(600f, 600f);
                using (Graphics g = Graphics.FromImage(olcum))
                {
                    g.PageUnit = GraphicsUnit.Millimeter;
                    Cizim cizim = new Cizim(g, bilgi);
                    return cizim.TermalOlustur();
                }
            }
        }

        public static void Ciz(Graphics g, FisSayfasi sayfa)
        {
            if (sayfa == null) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            foreach (FisKomutu komut in sayfa.Komutlar)
            {
                if (komut.Tip == FisKomutTipi.Metin)
                {
                    using (SolidBrush firca = new SolidBrush(komut.Renk))
                    {
                        g.DrawString(komut.Metin, komut.Yazi, firca, komut.Alan, komut.Bicim);
                    }
                }
                else if (komut.Tip == FisKomutTipi.Cizgi)
                {
                    using (Pen kalem = new Pen(komut.Renk, Math.Max(0.05f, komut.Kalinlik)))
                    {
                        if (komut.Kesikli)
                        {
                            kalem.DashStyle = DashStyle.Custom;
                            kalem.DashPattern = new float[] { 3.4f, 2.8f };
                            kalem.StartCap = LineCap.Round;
                            kalem.EndCap = LineCap.Round;
                        }
                        g.DrawLine(kalem, komut.X1, komut.Y1, komut.X2, komut.Y2);
                    }
                }
                else if (komut.Tip == FisKomutTipi.Kutu && komut.Alan.Width > 0f && komut.Alan.Height > 0f)
                {
                    using (GraphicsPath yol = Tema.YuvarlakYol(komut.Alan, komut.Yaricap))
                    using (SolidBrush firca = new SolidBrush(komut.Dolgu))
                    {
                        g.FillPath(firca, yol);
                    }
                }
            }
        }

        private sealed class Cizim
        {
            private readonly Graphics g;
            private readonly FisBilgi bilgi;

            public Cizim(Graphics grafik, FisBilgi fis)
            {
                g = grafik;
                bilgi = fis;
            }

            private void Yaz(FisSayfasi sayfa, string metin, Font yazi, Color renk, float x, float y, float genislik, float yukseklik, StringFormat bicim)
            {
                FisKomutu komut = new FisKomutu();
                komut.Tip = FisKomutTipi.Metin;
                komut.Alan = new RectangleF(x, y, genislik, yukseklik);
                komut.Metin = metin ?? string.Empty;
                komut.Yazi = yazi;
                komut.Renk = renk;
                komut.Bicim = bicim;
                sayfa.Komutlar.Add(komut);
            }

            private void Cizgi(FisSayfasi sayfa, float x1, float y1, float x2, float y2, Color renk, float kalinlik, bool kesikli)
            {
                FisKomutu komut = new FisKomutu();
                komut.Tip = FisKomutTipi.Cizgi;
                komut.X1 = x1; komut.Y1 = y1; komut.X2 = x2; komut.Y2 = y2;
                komut.Renk = renk; komut.Kalinlik = kalinlik; komut.Kesikli = kesikli;
                sayfa.Komutlar.Add(komut);
            }

            private void Kutu(FisSayfasi sayfa, float x, float y, float genislik, float yukseklik, float yaricap, Color dolgu)
            {
                FisKomutu komut = new FisKomutu();
                komut.Tip = FisKomutTipi.Kutu;
                komut.Alan = new RectangleF(x, y, genislik, yukseklik);
                komut.Yaricap = yaricap;
                komut.Dolgu = dolgu;
                sayfa.Komutlar.Add(komut);
            }

            private FisSayfasi YeniSayfa(float genislik, float yukseklik, bool termal)
            {
                FisSayfasi sayfa = new FisSayfasi();
                sayfa.Genislik = genislik;
                sayfa.Yukseklik = yukseklik;
                sayfa.Termal = termal;
                return sayfa;
            }

            public List<FisSayfasi> TermalOlustur()
            {
                List<FisSayfasi> sayfalar = new List<FisSayfasi>();
                FisSayfasi s = YeniSayfa(80f, 100f, true);
                sayfalar.Add(s);
                const float cx = 6f;
                const float cw = 68f;
                float y = 9.0f;

                Yaz(s, "Sevgiden Tatlar", FisFontlar.TMarka, Koyu, cx, y, cw, 9.4f, FisBicim.Orta);
                y += 9.4f;
                Yaz(s, "RESTORAN", FisFontlar.TAlt, Gri, cx, y, cw, 4.2f, FisBicim.Orta);
                y += 4.6f;
                Cizgi(s, cx + 24f, y + 0.8f, cx + cw - 24f, y + 0.8f, Amber, 0.8f, false);
                y += 3.8f;

                TermalMeta(s, "Fiş No", bilgi.FisNo, ref y);
                TermalMeta(s, "Sipariş", "#" + bilgi.SiparisID, ref y);
                TermalMeta(s, "Tarih", bilgi.SiparisTarihi.ToString("dd.MM.yyyy HH:mm", Tema.Kultur), ref y);
                TermalMeta(s, "Masa", "Masa " + bilgi.MasaNo, ref y);
                TermalMeta(s, "Garson", bilgi.Garson, ref y);
                TermalMeta(s, "Müşteri", bilgi.Musteri, ref y);
                if (bilgi.Odendi)
                {
                    TermalMeta(s, "Ödeme", bilgi.OdemeTuru, ref y);
                    if (bilgi.OdemeTarihi.HasValue)
                    {
                        TermalMeta(s, "Ödeme Tarihi", bilgi.OdemeTarihi.Value.ToString("dd.MM.yyyy HH:mm", Tema.Kultur), ref y);
                    }
                }
                else if (bilgi.Durum == "İptal")
                {
                    TermalMeta(s, "Durum", "İptal Edildi", ref y);
                }
                else
                {
                    TermalMeta(s, "Ödeme", "Alınmadı", ref y);
                }

                y += 1.0f;
                Cizgi(s, cx, y, cx + cw, y, Soluk, 0.25f, true);
                y += 2.8f;

                if (bilgi.Kalemler.Count == 0)
                {
                    Yaz(s, "Siparişte ürün bulunmuyor.", FisFontlar.TNot, Gri, cx, y, cw, 5.0f, FisBicim.Orta);
                    y += 7.4f;
                }
                else
                {
                    foreach (FisKalemi kalem in bilgi.Kalemler)
                    {
                        string tutar = Tema.Para(kalem.SatirTutar);
                        float tutarG = Genislik(tutar, FisFontlar.TDeger) + 1.8f;
                        float satir1 = 5.3f;
                        float adG = cw - tutarG - 1.6f;
                        Yaz(s, kalem.UrunAdi, FisFontlar.TUrun, Koyu, cx, y, adG, satir1, FisBicim.SolOrta);
                        Yaz(s, tutar, FisFontlar.TDeger, Koyu, cx + cw - tutarG, y, tutarG, satir1, FisBicim.SagOrta);
                        y += satir1 - 0.8f;
                        Yaz(s, kalem.Adet + " adet × " + Tema.Para(kalem.BirimFiyat), FisFontlar.TUrunAlt, Gri, cx + 0.8f, y, cw - 0.8f, 4.2f, FisBicim.SolOrta);
                        y += 4.2f + 1.3f;
                    }
                }

                y += 0.4f;
                Cizgi(s, cx, y, cx + cw, y, Koyu, 0.3f, false);
                y += 2.4f;
                float hT = 8.2f;
                Yaz(s, "TOPLAM", FisFontlar.TToplamEtiket, Koyu, cx, y, 24f, hT, FisBicim.SolOrta);
                Yaz(s, Tema.Para(bilgi.Toplam), FisFontlar.TToplam, Lacivert, cx + 24f, y, cw - 24f, hT, FisBicim.SagOrta);
                y += hT + 0.2f;

                if (!bilgi.Odendi)
                {
                    bool iptal = bilgi.Durum == "İptal";
                    Color arka = iptal ? Color.FromArgb(254, 226, 226) : Color.FromArgb(254, 243, 199);
                    Color yazi = iptal ? Color.FromArgb(185, 28, 28) : Color.FromArgb(146, 64, 14);
                    string metin = iptal ? "İPTAL EDİLDİ · Tutar tahsil edilmedi" : "ÖDENMEDİ · Adisyon fişi";
                    y += 1.6f;
                    Kutu(s, cx, y, cw, 8.2f, 2.4f, arka);
                    Yaz(s, metin, FisFontlar.TBanner, yazi, cx, y, cw, 8.2f, FisBicim.Orta);
                    y += 8.2f + 1.4f;
                }

                y += 1.0f;
                Cizgi(s, cx, y, cx + cw, y, Soluk, 0.25f, true);
                y += 2.8f;
                Yaz(s, "Bizi tercih ettiğiniz için", FisFontlar.TNot, Gri, cx, y, cw, 4.4f, FisBicim.Orta);
                y += 4.3f;
                Yaz(s, "teşekkür ederiz. Afiyet olsun!", FisFontlar.TNot, Gri, cx, y, cw, 4.4f, FisBicim.Orta);
                y += 5.0f;
                Yaz(s, "Sevgiden Tatlar", FisFontlar.TNotKalin, Koyu, cx, y, cw, 4.4f, FisBicim.Orta);
                y += 4.5f;
                Yaz(s, "Bilgilendirme amaçlıdır.", FisFontlar.TKucuk, Soluk, cx, y, cw, 3.8f, FisBicim.Orta);
                y += 3.8f;

                s.Yukseklik = (float)Math.Ceiling(y + 8.5f);
                return sayfalar;
            }

            private float Genislik(string metin, Font yazi)
            {
                SizeF olcu = g.MeasureString(metin ?? string.Empty, yazi);
                return olcu.Width;
            }

            private void TermalMeta(FisSayfasi sayfa, string etiket, string deger, ref float y)
            {
                float h = 5.7f;
                Yaz(sayfa, etiket, FisFontlar.TEtiket, Gri, 6f, y, 23f, h, FisBicim.SolOrta);
                Yaz(sayfa, deger ?? string.Empty, FisFontlar.TDeger, Koyu, 6f + 23f, y, 68f - 23f, h, FisBicim.SagOrta);
                y += h;
            }

        }
    }

    internal sealed class FisYazdirici : IDisposable
    {
        public FisBilgi Bilgi { get; private set; }
        public FisBoyut Boyut { get; private set; }
        public List<FisSayfasi> Sayfalar { get; private set; }
        public PrintDocument Belge { get; private set; }
        private int yazdirilanSayfa;

        public FisYazdirici(FisBilgi bilgi, FisBoyut boyut)
        {
            Bilgi = bilgi;
            Boyut = boyut;
            Sayfalar = FisYerlesim.Olustur(bilgi);

            Belge = new PrintDocument();
            Belge.DocumentName = "Sevgiden Tatlar - Fiş " + bilgi.FisNo;
            Belge.PrintController = new StandardPrintController();
            Belge.OriginAtMargins = false;
            Belge.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            float yuk = Sayfalar.Count > 0 ? Sayfalar[0].Yukseklik : 150f;
            int w = (int)Math.Ceiling(80f * 100f / 25.4f);
            int h = (int)Math.Ceiling((yuk + 2f) * 100f / 25.4f);
            Belge.DefaultPageSettings.PaperSize = new PaperSize("Termal 80mm", w, h);
            Belge.DefaultPageSettings.Landscape = false;
            Belge.PrintPage += Belge_PrintPage;
        }

        private void Belge_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            e.Graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
            if (yazdirilanSayfa < Sayfalar.Count)
            {
                FisYerlesim.Ciz(e.Graphics, Sayfalar[yazdirilanSayfa]);
            }
            yazdirilanSayfa++;
            e.HasMorePages = yazdirilanSayfa < Sayfalar.Count;
        }

        public void YazdirmayaBasla()
        {
            yazdirilanSayfa = 0;
        }

        public void Dispose()
        {
            if (Belge != null)
            {
                Belge.Dispose();
                Belge = null;
            }
        }
    }

    internal sealed class BoyutSecenegi : Control
    {
        private static readonly Font BaslikYazi = Tema.Yazi(10.2F, FontStyle.Bold);
        private static readonly Font AltYazi = Tema.Yazi(8.5F);

        private bool ustunde;
        private bool secili;

        public FisBoyut Boyut { get; set; }
        public string Baslik { get; set; }
        public string AltBaslik { get; set; }
        public IkonTipi Ikon { get; set; }
        public Color Vurgu { get; set; }

        public bool Secili
        {
            get { return secili; }
            set
            {
                if (secili == value) return;
                secili = value;
                Invalidate();
            }
        }

        public BoyutSecenegi()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Tema.ArkaPlan;
            Cursor = Cursors.Hand;
            Font = Tema.FontNormal;
            TabStop = true;
            AccessibleRole = AccessibleRole.RadioButton;
            Vurgu = Tema.Amber;
            Size = new Size(264, 76);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            ustunde = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            ustunde = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) Focus();
            base.OnMouseDown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color zemin = Parent != null ? Parent.BackColor : Tema.ArkaPlan;
            g.Clear(zemin);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool aktif = Enabled;
            Color kartArka = !aktif ? Color.FromArgb(248, 250, 252) : (ustunde && !secili ? Color.FromArgb(250, 251, 253) : Color.White);
            Color kenar = !aktif ? Tema.KenarCizgi : (secili ? Tema.Amber : (ustunde ? Color.FromArgb(203, 213, 225) : Color.FromArgb(226, 232, 240)));
            float kalinlik = secili && aktif ? 2f : 1f;

            RectangleF kart = new RectangleF(1.5f, 1.5f, Width - 3.5f, Height - 3.5f);
            Tema.YuvarlakDoldur(g, kart, 10f, kartArka);
            Tema.YuvarlakCiz(g, kart, 10f, kenar, kalinlik);

            if (secili && aktif)
            {
                Tema.YuvarlakDoldur(g, new RectangleF(1.5f, 15f, 4f, Height - 30f), 2f, Tema.Amber);
            }
            if (Focused && ShowFocusCues)
            {
                Tema.YuvarlakCiz(g, new RectangleF(4.5f, 4.5f, Width - 9.5f, Height - 9.5f), 7f, Color.FromArgb(130, 100, 116, 139), 1f);
            }

            Color ikonZemin = !aktif
                ? Color.FromArgb(241, 245, 249)
                : (secili ? Tema.Karistir(Vurgu, Color.White, 20) : Color.FromArgb(241, 245, 249));
            Color ikonRenk = !aktif
                ? Tema.MetinSoluk
                : (secili ? Tema.Karistir(Vurgu, Color.Black, 80) : Tema.MetinIkincil);

            RectangleF ikonKutu = new RectangleF(13f, (Height - 38f) / 2f, 38f, 38f);
            Tema.YuvarlakDoldur(g, ikonKutu, 9f, ikonZemin);
            Tema.IkonCiz(g, new Rectangle((int)Math.Round(ikonKutu.X) + 8, (int)Math.Round(ikonKutu.Y) + 8, 22, 22), Ikon, ikonRenk);

            const int metinX = 62;
            int metinG = Math.Max(20, Width - metinX - 40);
            Color baslikRenk = aktif ? Tema.Metin : Tema.MetinSoluk;
            Color altRenk = aktif ? Tema.MetinIkincil : Tema.MetinSoluk;
            TextRenderer.DrawText(g, Baslik ?? string.Empty, BaslikYazi, new Rectangle(metinX, 12, metinG, 22), baslikRenk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, AltBaslik ?? string.Empty, AltYazi, new Rectangle(metinX, 35, metinG, 18), altRenk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            float cx = Width - 24f;
            float cy = Height / 2f;
            RectangleF halka = new RectangleF(cx - 10f, cy - 10f, 20f, 20f);
            if (secili && aktif)
            {
                Tema.YuvarlakDoldur(g, halka, 10f, Tema.Amber);
                using (Pen kalem = new Pen(Tema.Lacivert, 2.2f))
                {
                    kalem.StartCap = LineCap.Round;
                    kalem.EndCap = LineCap.Round;
                    kalem.LineJoin = LineJoin.Round;
                    g.DrawLines(kalem, new PointF[]
                    {
                        new PointF(cx - 4.4f, cy + 0.1f),
                        new PointF(cx - 1.2f, cy + 3.3f),
                        new PointF(cx + 4.6f, cy - 3.1f)
                    });
                }
            }
            else
            {
                Tema.YuvarlakDoldur(g, halka, 10f, aktif ? Color.White : Color.FromArgb(248, 250, 252));
                Tema.YuvarlakCiz(g, halka, 10f, Color.FromArgb(203, 213, 225), 1.5f);
            }
        }
    }

    internal sealed class FisOnizlemeKontrol : Panel
    {
        private sealed class Tuval : Panel
        {
            public Tuval()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }
        }

        private static readonly Color OnizlemeArka = Color.FromArgb(233, 238, 245);
        private static readonly Color KagitKenar = Color.FromArgb(203, 213, 225);
        private static readonly Color Golge = Color.FromArgb(32, 15, 23, 42);

        private readonly Tuval tuval = new Tuval();
        private FisBilgi bilgi;
        private FisBoyut boyut = FisBoyut.Termal80;
        private List<FisSayfasi> sayfalar = new List<FisSayfasi>();
        private int sayfaIndeksi;
        private float olcek = 1f;
        private Rectangle kagit = Rectangle.Empty;
        private bool yerlesiyor;

        public event EventHandler SayfaDegisti;

        public FisBoyut Boyut { get { return boyut; } }
        public int SayfaSayisi { get { return sayfalar.Count; } }
        public int SayfaIndeksi { get { return sayfaIndeksi; } }

        public FisSayfasi GecerliSayfa
        {
            get
            {
                if (sayfalar == null || sayfalar.Count == 0 || sayfaIndeksi < 0 || sayfaIndeksi >= sayfalar.Count) return null;
                return sayfalar[sayfaIndeksi];
            }
        }

        public FisOnizlemeKontrol()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = OnizlemeArka;
            AutoScroll = true;
            TabStop = false;

            tuval.BackColor = OnizlemeArka;
            tuval.Location = Point.Empty;
            tuval.Paint += Tuval_Paint;
            Controls.Add(tuval);

            Resize += delegate { YerlesimGuncelle(); };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            YerlesimGuncelle();
        }

        public void Ayarla(FisBilgi yeniBilgi, FisBoyut yeniBoyut)
        {
            bilgi = yeniBilgi;
            boyut = yeniBoyut;
            sayfalar = FisYerlesim.Olustur(bilgi);
            sayfaIndeksi = 0;
            if (IsHandleCreated)
            {
                AutoScrollPosition = Point.Empty;
            }
            YerlesimGuncelle();
            SayfaDegistiBildir();
        }

        public void OncekiSayfa()
        {
            if (sayfaIndeksi <= 0) return;
            sayfaIndeksi--;
            if (IsHandleCreated) AutoScrollPosition = Point.Empty;
            YerlesimGuncelle();
            SayfaDegistiBildir();
        }

        public void SonrakiSayfa()
        {
            if (sayfaIndeksi >= sayfalar.Count - 1) return;
            sayfaIndeksi++;
            if (IsHandleCreated) AutoScrollPosition = Point.Empty;
            YerlesimGuncelle();
            SayfaDegistiBildir();
        }

        private void SayfaDegistiBildir()
        {
            EventHandler isleyici = SayfaDegisti;
            if (isleyici != null) isleyici(this, EventArgs.Empty);
            tuval.Invalidate();
        }

        private void YerlesimGuncelle()
        {
            if (yerlesiyor || IsDisposed || !IsHandleCreated) return;
            yerlesiyor = true;
            try
            {
                float dpi = DeviceDpi > 0 ? DeviceDpi : 96f;
                float mmPx = dpi / 25.4f;

                if (sayfalar == null || sayfalar.Count == 0 || sayfaIndeksi < 0 || sayfaIndeksi >= sayfalar.Count)
                {
                    olcek = 1f;
                    kagit = Rectangle.Empty;
                    AutoScrollPosition = Point.Empty;
                    tuval.Location = Point.Empty;
                    tuval.Size = new Size(Math.Max(1, ClientSize.Width), Math.Max(1, ClientSize.Height));
                    tuval.Invalidate();
                    return;
                }

                int sb = SystemInformation.VerticalScrollBarWidth;

                FisSayfasi sayfa = sayfalar[0];
                float kullanilabilir = Math.Max(140f, ClientSize.Width - sb - 32f);
                float kullanilabilirY = Math.Max(180f, ClientSize.Height - 64f);
                float zoom = Math.Min(kullanilabilir / (sayfa.Genislik * mmPx), kullanilabilirY / (sayfa.Yukseklik * mmPx));
                if (zoom < 0.78f) zoom = 0.78f;
                if (zoom > 1.65f) zoom = 1.65f;

                int kagitW = Math.Max(80, (int)Math.Round(sayfa.Genislik * mmPx * zoom));
                int kagitH = Math.Max(100, (int)Math.Round(sayfa.Yukseklik * mmPx * zoom));
                int sol = Math.Max(12, (int)Math.Round((ClientSize.Width - sb - kagitW) / 2f));
                const int ust = 16;
                const int altBosluk = 24;

                olcek = zoom;
                kagit = new Rectangle(0, ust, kagitW, kagitH);
                AutoScrollPosition = Point.Empty;
                tuval.Location = new Point(sol, 0);
                tuval.Size = new Size(kagitW, ust + kagitH + altBosluk);
                tuval.Invalidate();
            }
            finally
            {
                yerlesiyor = false;
            }
        }

        private void Tuval_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(OnizlemeArka);

            FisSayfasi sayfa = GecerliSayfa;
            if (sayfa == null || kagit.Width <= 0 || kagit.Height <= 0)
            {
                TextRenderer.DrawText(g, "Fiş önizlemesi hazırlanamadı.", Tema.FontNormal, tuval.ClientRectangle, Tema.MetinIkincil, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath golgeYol = Tema.YuvarlakYol(new RectangleF(kagit.X + 2f, kagit.Y + 4f, kagit.Width, kagit.Height), 4f))
            using (SolidBrush golgeFirca = new SolidBrush(Golge))
            {
                g.FillPath(golgeFirca, golgeYol);
            }

            using (SolidBrush kagitFirca = new SolidBrush(Color.White))
            {
                g.FillRectangle(kagitFirca, kagit);
            }
            using (Pen kenar = new Pen(KagitKenar, 1f))
            {
                g.DrawRectangle(kenar, kagit.X - 0.5f, kagit.Y - 0.5f, kagit.Width + 1f, kagit.Height + 1f);
            }

            GraphicsState eski = g.Save();
            try
            {
                g.SetClip(kagit);
                float dpi = g.DpiX > 0f ? g.DpiX : 96f;
                g.PageUnit = GraphicsUnit.Millimeter;
                g.ScaleTransform(olcek, olcek);
                g.TranslateTransform(kagit.X * 25.4f / dpi, kagit.Y * 25.4f / dpi, MatrixOrder.Append);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                FisYerlesim.Ciz(g, sayfa);
            }
            finally
            {
                g.Restore(eski);
            }
        }
    }

    internal sealed class FormFis : Form
    {
        private readonly int siparisID;

        private readonly Panel pnlUst = new Panel();
        private readonly Label lblBaslik = new Label();
        private readonly Label lblAltBaslik = new Label();
        private readonly DurumPili pillDurum = new DurumPili();

        private readonly Panel pnlSol = new Panel();
        private readonly TemaKart kartOnizleme = new TemaKart();
        private readonly FisOnizlemeKontrol onizleme = new FisOnizlemeKontrol();
        private readonly Panel pnlOnizlemeAlt = new Panel();
        private readonly Label lblBoyutBilgi = new Label();
        private readonly Panel pnlSayfaNav = new Panel();
        private readonly TemaButon btnOnceki = new TemaButon();
        private readonly TemaButon btnSonraki = new TemaButon();
        private readonly Label lblSayfaNo = new Label();
        private readonly Label lblTekParca = new Label();

        private readonly Panel pnlSag = new Panel();
        private readonly Label lblBoyutBaslik = new Label();
        private readonly BoyutSecenegi secenekTermal = new BoyutSecenegi();
        private readonly TemaKart notKart = new TemaKart();
        private readonly Label lblNotBaslik = new Label();
        private readonly Label lblNotMetin = new Label();
        private readonly TemaKart ozetKart = new TemaKart();
        private readonly Label lblOzetBaslik = new Label();
        private readonly Label lblOzetFisEtiket = new Label();
        private readonly Label lblOzetFisDeger = new Label();
        private readonly Label lblOzetUrunEtiket = new Label();
        private readonly Label lblOzetUrunDeger = new Label();
        private readonly Label lblOzetOdemeEtiket = new Label();
        private readonly Label lblOzetOdemeDeger = new Label();
        private readonly Label lblOzetToplamEtiket = new Label();
        private readonly Label lblOzetToplam = new Label();
        private readonly TemaButon btnYazdir = new TemaButon();
        private readonly TemaButon btnKapat = new TemaButon();
        private readonly Label lblPdfIpucu = new Label();
        private readonly ToolTip ipucu = new ToolTip();

        private FisBilgi bilgi;
        private FisBoyut seciliBoyut = FisBoyut.Termal80;
        private bool navAcik;
        private bool tekParcaAcik;

        public FormFis(int siparisID)
        {
            this.siparisID = siparisID;
            Text = "Fiş Önizleme · Sevgiden Tatlar";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1020, 760);
            BackColor = Tema.ArkaPlan;
            Font = Tema.FontNormal;
            Tema.IkonUygula(this);

            Kurulum();
            Load += delegate { FisYukle(); };
        }

        private void Kurulum()
        {
            BaslikPaneliHazirla();
            OnizlemePaneliHazirla();
            SagPaneliHazirla();

            Controls.Add(pnlSol);
            Controls.Add(pnlSag);
            Controls.Add(pnlUst);

            CancelButton = btnKapat;
            AcceptButton = btnYazdir;

            ipucu.SetToolTip(btnYazdir, "Yazıcı penceresini açar; fişi yazdırır veya PDF olarak kaydeder.");
            ipucu.SetToolTip(btnKapat, "Fiş önizlemesini kapatır. (Esc)");
            ipucu.SetToolTip(btnOnceki, "Önceki sayfa");
            ipucu.SetToolTip(btnSonraki, "Sonraki sayfa");
            ipucu.SetToolTip(secenekTermal, "80 mm termal rulo için dar, tek parça fiş önizlemesi");
        }

        private void BaslikPaneliHazirla()
        {
            pnlUst.Name = "pnlFisUst";
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 84;
            pnlUst.BackColor = Tema.ArkaPlan;
            pnlUst.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen kalem = new Pen(Color.FromArgb(226, 232, 240)))
                {
                    e.Graphics.DrawLine(kalem, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1);
                }
            };

            lblBaslik.Name = "lblFisBaslik";
            lblBaslik.Text = "Fiş Önizleme";
            lblBaslik.Font = Tema.Yazi(19F, FontStyle.Bold);
            lblBaslik.ForeColor = Tema.Metin;
            lblBaslik.BackColor = Tema.ArkaPlan;
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(28, 15);

            lblAltBaslik.Name = "lblFisAltBaslik";
            lblAltBaslik.Text = "Sevgiden Tatlar";
            lblAltBaslik.Font = Tema.Yazi(9.6F);
            lblAltBaslik.ForeColor = Tema.MetinIkincil;
            lblAltBaslik.BackColor = Tema.ArkaPlan;
            lblAltBaslik.AutoSize = false;
            lblAltBaslik.AutoEllipsis = true;
            lblAltBaslik.TextAlign = ContentAlignment.MiddleLeft;
            lblAltBaslik.Location = new Point(30, 49);
            lblAltBaslik.Size = new Size(600, 20);

            pillDurum.Name = "pillFisDurum";
            pillDurum.Location = new Point(800, 29);

            pnlUst.Controls.Add(pillDurum);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Resize += delegate { BaslikYerlesim(); };
        }

        private void BaslikYerlesim()
        {
            int w = pnlUst.ClientSize.Width;
            pillDurum.Location = new Point(Math.Max(8, w - pillDurum.Width - 30), 29);
            lblAltBaslik.Width = Math.Max(120, pillDurum.Left - lblAltBaslik.Left - 20);
        }

        private void OnizlemePaneliHazirla()
        {
            pnlSol.Name = "pnlFisSol";
            pnlSol.Dock = DockStyle.Fill;
            pnlSol.BackColor = Tema.ArkaPlan;
            pnlSol.Padding = new Padding(24, 12, 8, 20);

            kartOnizleme.Name = "kartFisOnizleme";
            kartOnizleme.Dock = DockStyle.Fill;
            kartOnizleme.Padding = new Padding(0);
            kartOnizleme.Margin = new Padding(0);

            onizleme.Name = "fisOnizleme";
            onizleme.Dock = DockStyle.Fill;
            onizleme.SayfaDegisti += delegate { SayfaGezinmesiniGuncelle(); };

            pnlOnizlemeAlt.Name = "pnlOnizlemeAlt";
            pnlOnizlemeAlt.Dock = DockStyle.Bottom;
            pnlOnizlemeAlt.Height = 42;
            pnlOnizlemeAlt.BackColor = Color.White;
            pnlOnizlemeAlt.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen kalem = new Pen(Tema.KenarCizgi))
                {
                    e.Graphics.DrawLine(kalem, 0, 0, pnlOnizlemeAlt.Width, 0);
                }
            };

            lblBoyutBilgi.Name = "lblFisBoyutBilgi";
            lblBoyutBilgi.AutoSize = false;
            lblBoyutBilgi.AutoEllipsis = true;
            lblBoyutBilgi.Font = Tema.FontKucukKalin;
            lblBoyutBilgi.ForeColor = Tema.Metin;
            lblBoyutBilgi.BackColor = Color.White;
            lblBoyutBilgi.TextAlign = ContentAlignment.MiddleLeft;
            lblBoyutBilgi.Location = new Point(16, 0);
            lblBoyutBilgi.Size = new Size(320, 42);
            lblBoyutBilgi.Text = string.Empty;

            pnlSayfaNav.Name = "pnlFisSayfaNav";
            pnlSayfaNav.Size = new Size(158, 32);
            pnlSayfaNav.BackColor = Color.White;
            pnlSayfaNav.Location = new Point(10, 5);

            btnOnceki.Name = "btnFisOncekiSayfa";
            btnOnceki.Text = "Önceki";
            btnOnceki.AccessibleName = "Önceki sayfa";
            btnOnceki.Tur = ButonTuru.Ikincil;
            btnOnceki.Ikon = IkonTipi.SolOk;
            btnOnceki.IkonSadece = true;
            btnOnceki.Size = new Size(32, 30);
            btnOnceki.Location = new Point(0, 1);
            btnOnceki.Click += delegate { onizleme.OncekiSayfa(); };

            lblSayfaNo.Name = "lblFisSayfaNo";
            lblSayfaNo.AutoSize = false;
            lblSayfaNo.Font = Tema.FontKucukKalin;
            lblSayfaNo.ForeColor = Tema.Metin;
            lblSayfaNo.BackColor = Color.White;
            lblSayfaNo.TextAlign = ContentAlignment.MiddleCenter;
            lblSayfaNo.Location = new Point(37, 0);
            lblSayfaNo.Size = new Size(84, 32);
            lblSayfaNo.Text = "Sayfa 1 / 1";

            btnSonraki.Name = "btnFisSonrakiSayfa";
            btnSonraki.Text = "Sonraki";
            btnSonraki.AccessibleName = "Sonraki sayfa";
            btnSonraki.Tur = ButonTuru.Ikincil;
            btnSonraki.Ikon = IkonTipi.SagOk;
            btnSonraki.IkonSadece = true;
            btnSonraki.Size = new Size(32, 30);
            btnSonraki.Location = new Point(126, 1);
            btnSonraki.Click += delegate { onizleme.SonrakiSayfa(); };

            pnlSayfaNav.Controls.Add(btnOnceki);
            pnlSayfaNav.Controls.Add(lblSayfaNo);
            pnlSayfaNav.Controls.Add(btnSonraki);

            lblTekParca.Name = "lblFisTekParca";
            lblTekParca.AutoSize = false;
            lblTekParca.Font = Tema.FontKucuk;
            lblTekParca.ForeColor = Tema.MetinSoluk;
            lblTekParca.BackColor = Color.White;
            lblTekParca.TextAlign = ContentAlignment.MiddleRight;
            lblTekParca.Location = new Point(10, 0);
            lblTekParca.Size = new Size(180, 42);
            lblTekParca.Text = "Tek parça · Dikey rulo";
            lblTekParca.Visible = false;

            pnlOnizlemeAlt.Controls.Add(lblBoyutBilgi);
            pnlOnizlemeAlt.Controls.Add(pnlSayfaNav);
            pnlOnizlemeAlt.Controls.Add(lblTekParca);
            pnlOnizlemeAlt.Resize += delegate { OnizlemeAltYerlesim(); };

            kartOnizleme.Controls.Add(onizleme);
            kartOnizleme.Controls.Add(pnlOnizlemeAlt);

            pnlSol.Controls.Add(kartOnizleme);
        }

        private void OnizlemeAltYerlesim()
        {
            int w = pnlOnizlemeAlt.ClientSize.Width;
            if (w <= 0) return;
            pnlSayfaNav.Location = new Point(Math.Max(0, w - pnlSayfaNav.Width - 12), 5);
            lblTekParca.Location = new Point(Math.Max(0, w - lblTekParca.Width - 18), 0);

            int sagKenar = w;
            if (navAcik) sagKenar = pnlSayfaNav.Left;
            else if (tekParcaAcik) sagKenar = lblTekParca.Left;
            lblBoyutBilgi.Width = Math.Max(60, sagKenar - lblBoyutBilgi.Left - 12);
        }

        private void SagPaneliHazirla()
        {
            pnlSag.Name = "pnlFisSag";
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Width = 292;
            pnlSag.BackColor = Tema.ArkaPlan;

            lblBoyutBaslik.Name = "lblFisBoyutBaslik";
            lblBoyutBaslik.Text = "FİŞ BOYUTU";
            lblBoyutBaslik.Font = Tema.Yazi(8.5F, FontStyle.Bold);
            lblBoyutBaslik.ForeColor = Tema.MetinIkincil;
            lblBoyutBaslik.BackColor = Tema.ArkaPlan;
            lblBoyutBaslik.AutoSize = true;
            lblBoyutBaslik.Location = new Point(4, 13);

            secenekTermal.Name = "secenekTermal80";
            secenekTermal.Boyut = FisBoyut.Termal80;
            secenekTermal.Baslik = "80 mm Termal Fiş";
            secenekTermal.AltBaslik = "Yazarkasa rulosu · dar fiş";
            secenekTermal.Ikon = IkonTipi.Fis;
            secenekTermal.Vurgu = Tema.Amber;
            secenekTermal.AccessibleName = "80 mm Termal Fiş";
            secenekTermal.Location = new Point(4, 36);
            secenekTermal.Size = new Size(264, 76);
            secenekTermal.Click += delegate { BoyutSec(FisBoyut.Termal80); };

            notKart.Name = "kartFisNot";
            notKart.KartRengi = Color.FromArgb(248, 250, 252);
            notKart.BackColor = Color.FromArgb(248, 250, 252);
            notKart.KenarRengi = Tema.KartKenar;
            notKart.Location = new Point(4, 128);
            notKart.Size = new Size(264, 146);
            notKart.Padding = new Padding(0);

            lblNotBaslik.Text = "Nasıl kullanılır?";
            lblNotBaslik.Font = Tema.FontKucukKalin;
            lblNotBaslik.ForeColor = Tema.Metin;
            lblNotBaslik.BackColor = notKart.KartRengi;
            lblNotBaslik.AutoSize = true;
            lblNotBaslik.Location = new Point(14, 11);

            lblNotMetin.AutoSize = false;
            lblNotMetin.Font = Tema.Yazi(8.6F);
            lblNotMetin.ForeColor = Tema.MetinIkincil;
            lblNotMetin.BackColor = notKart.KartRengi;
            lblNotMetin.Location = new Point(14, 33);
            lblNotMetin.Size = new Size(236, 102);
            lblNotMetin.Text = string.Empty;

            notKart.Controls.Add(lblNotBaslik);
            notKart.Controls.Add(lblNotMetin);

            ozetKart.Name = "kartFisOzet";
            ozetKart.Location = new Point(4, 286);
            ozetKart.Size = new Size(264, 134);
            ozetKart.Padding = new Padding(0);

            lblOzetBaslik.Text = "FİŞ ÖZETİ";
            lblOzetBaslik.Font = Tema.Yazi(8.5F, FontStyle.Bold);
            lblOzetBaslik.ForeColor = Tema.MetinIkincil;
            lblOzetBaslik.BackColor = Color.White;
            lblOzetBaslik.AutoSize = true;
            lblOzetBaslik.Location = new Point(14, 11);

            OzetSatiriHazirla(lblOzetFisEtiket, "Fiş No", 14, 34, 94);
            OzetSatiriHazirla(lblOzetFisDeger, "-", 118, 34, 132);
            DegerStili(lblOzetFisDeger);

            OzetSatiriHazirla(lblOzetUrunEtiket, "Ürünler", 14, 54, 94);
            OzetSatiriHazirla(lblOzetUrunDeger, "-", 118, 54, 132);
            DegerStili(lblOzetUrunDeger);

            OzetSatiriHazirla(lblOzetOdemeEtiket, "Ödeme", 14, 74, 94);
            OzetSatiriHazirla(lblOzetOdemeDeger, "-", 118, 74, 132);
            DegerStili(lblOzetOdemeDeger);

            lblOzetToplamEtiket.AutoSize = false;
            lblOzetToplamEtiket.Text = "Toplam";
            lblOzetToplamEtiket.Font = Tema.FontKucukKalin;
            lblOzetToplamEtiket.ForeColor = Tema.Metin;
            lblOzetToplamEtiket.BackColor = Color.White;
            lblOzetToplamEtiket.TextAlign = ContentAlignment.MiddleLeft;
            lblOzetToplamEtiket.Location = new Point(14, 99);
            lblOzetToplamEtiket.Size = new Size(80, 28);

            lblOzetToplam.AutoSize = false;
            lblOzetToplam.Text = "0,00 ₺";
            lblOzetToplam.Font = Tema.Yazi(12.5F, FontStyle.Bold);
            lblOzetToplam.ForeColor = Tema.AmberKoyu;
            lblOzetToplam.BackColor = Color.White;
            lblOzetToplam.TextAlign = ContentAlignment.MiddleRight;
            lblOzetToplam.Location = new Point(90, 96);
            lblOzetToplam.Size = new Size(160, 32);

            ozetKart.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen kalem = new Pen(Tema.KenarCizgi))
                {
                    e.Graphics.DrawLine(kalem, 14, 95, ozetKart.Width - 14, 95);
                }
            };

            ozetKart.Controls.Add(lblOzetBaslik);
            ozetKart.Controls.Add(lblOzetFisEtiket);
            ozetKart.Controls.Add(lblOzetFisDeger);
            ozetKart.Controls.Add(lblOzetUrunEtiket);
            ozetKart.Controls.Add(lblOzetUrunDeger);
            ozetKart.Controls.Add(lblOzetOdemeEtiket);
            ozetKart.Controls.Add(lblOzetOdemeDeger);
            ozetKart.Controls.Add(lblOzetToplamEtiket);
            ozetKart.Controls.Add(lblOzetToplam);

            btnYazdir.Name = "btnFisYazdir";
            btnYazdir.Text = "Yazdır / PDF";
            btnYazdir.Tur = ButonTuru.Birincil;
            btnYazdir.Ikon = IkonTipi.Yazdir;
            btnYazdir.Size = new Size(264, 44);
            btnYazdir.Location = new Point(4, 520);
            btnYazdir.Click += BtnYazdir_Click;

            btnKapat.Name = "btnFisKapat";
            btnKapat.Text = "Kapat";
            btnKapat.Tur = ButonTuru.Ikincil;
            btnKapat.Size = new Size(264, 40);
            btnKapat.Location = new Point(4, 572);
            btnKapat.DialogResult = DialogResult.Cancel;

            lblPdfIpucu.Name = "lblFisPdfIpucu";
            lblPdfIpucu.Text = "PDF için yazıcı penceresinde 'Microsoft Print to PDF' seçeneğini seçin.";
            lblPdfIpucu.Font = Tema.Yazi(8.2F);
            lblPdfIpucu.ForeColor = Tema.MetinIkincil;
            lblPdfIpucu.BackColor = Tema.ArkaPlan;
            lblPdfIpucu.AutoSize = false;
            lblPdfIpucu.TextAlign = ContentAlignment.MiddleCenter;
            lblPdfIpucu.Location = new Point(4, 620);
            lblPdfIpucu.Size = new Size(264, 34);

            pnlSag.Controls.Add(lblBoyutBaslik);
            pnlSag.Controls.Add(secenekTermal);
            pnlSag.Controls.Add(notKart);
            pnlSag.Controls.Add(ozetKart);
            pnlSag.Controls.Add(btnYazdir);
            pnlSag.Controls.Add(btnKapat);
            pnlSag.Controls.Add(lblPdfIpucu);
            pnlSag.Resize += delegate { SagYerlesim(); };
        }

        private static void OzetSatiriHazirla(Label etiket, string metin, int x, int y, int genislik)
        {
            etiket.AutoSize = false;
            etiket.Text = metin;
            etiket.Font = Tema.FontKucuk;
            etiket.ForeColor = Tema.MetinIkincil;
            etiket.BackColor = Color.White;
            etiket.TextAlign = ContentAlignment.MiddleLeft;
            etiket.Location = new Point(x, y);
            etiket.Size = new Size(genislik, 18);
        }

        private static void DegerStili(Label etiket)
        {
            etiket.TextAlign = ContentAlignment.MiddleRight;
            etiket.Font = Tema.FontKucukKalin;
            etiket.ForeColor = Tema.Metin;
        }

        private void SagYerlesim()
        {
            int h = pnlSag.ClientSize.Height;
            if (h <= 0) return;
            int alt = h - 20;
            lblPdfIpucu.Location = new Point(4, alt - lblPdfIpucu.Height);
            btnKapat.Location = new Point(4, lblPdfIpucu.Top - 8 - btnKapat.Height);
            btnYazdir.Location = new Point(4, btnKapat.Top - 10 - btnYazdir.Height);
        }

        private void FisYukle()
        {
            try
            {
                bilgi = FisBilgi.Yukle(siparisID);
            }
            catch (Exception ex)
            {
                bilgi = null;
                lblAltBaslik.Text = "Fiş bilgileri yüklenemedi";
                pillDurum.Ayarla(string.Empty);
                secenekTermal.Enabled = false;
                btnYazdir.Enabled = false;
                lblBoyutBilgi.Text = "Fiş bilgisi bulunamadı";
                navAcik = false;
                tekParcaAcik = false;
                pnlSayfaNav.Visible = false;
                lblTekParca.Visible = false;
                OnizlemeAltYerlesim();
                onizleme.Ayarla(null, FisBoyut.Termal80);
                Mesajlar.Hata(this, "Fiş bilgileri yüklenemedi.", ex);
                return;
            }

            lblAltBaslik.Text = "Sevgiden Tatlar   ·   Fiş No " + bilgi.FisNo + "   ·   Sipariş #" + bilgi.SiparisID + "   ·   Masa " + bilgi.MasaNo;
            pillDurum.Ayarla(bilgi.Durum);
            BaslikYerlesim();
            OzetGuncelle();
            BoyutSec(FisBoyut.Termal80);
        }

        private void OzetGuncelle()
        {
            if (bilgi == null) return;
            int cesit = bilgi.Kalemler.Count;
            int adet = 0;
            foreach (FisKalemi kalem in bilgi.Kalemler) adet += kalem.Adet;

            lblOzetFisDeger.Text = bilgi.FisNo;
            lblOzetUrunDeger.Text = cesit + " çeşit · " + adet + " adet";

            string odeme;
            if (bilgi.Odendi) odeme = bilgi.OdemeTuru;
            else if (bilgi.Durum == "İptal") odeme = "İptal edildi";
            else odeme = "Ödenmedi";
            lblOzetOdemeDeger.Text = odeme;
            lblOzetToplam.Text = Tema.Para(bilgi.Toplam);
        }

        private void BoyutSec(FisBoyut yeni)
        {
            if (bilgi == null) return;
            seciliBoyut = yeni;
            secenekTermal.Secili = true;
            NotuGuncelle();
            onizleme.Ayarla(bilgi, yeni);
        }

        private void NotuGuncelle()
        {
            lblNotMetin.Text = "• 80 mm termal rulo için tek parça, dikey fiş.\r\n" +
                               "• Kâğıt genişliği 80 mm; uzunluk içeriğe göre otomatik uzar.\r\n" +
                               "• Yazarkasa veya termal yazıcıya doğrudan gönderilebilir.";
        }

        private void SayfaGezinmesiniGuncelle()
        {
            if (bilgi == null) return;
            FisSayfasi sayfa = onizleme.GecerliSayfa;

            if (sayfa == null)
            {
                lblBoyutBilgi.Text = string.Empty;
                navAcik = false;
                tekParcaAcik = false;
                pnlSayfaNav.Visible = false;
                lblTekParca.Visible = false;
                OnizlemeAltYerlesim();
                return;
            }

            string uzunluk = Math.Ceiling(sayfa.Yukseklik).ToString("0", Tema.Kultur);
            lblBoyutBilgi.Text = "80 mm × " + uzunluk + " mm  ·  Termal rulo";
            navAcik = false;
            tekParcaAcik = true;
            lblTekParca.Text = "Tek parça · Dikey rulo";
            pnlSayfaNav.Visible = navAcik;
            lblTekParca.Visible = tekParcaAcik;
            OnizlemeAltYerlesim();
        }

        private void BtnYazdir_Click(object sender, EventArgs e)
        {
            if (bilgi == null) return;
            try
            {
                using (FisYazdirici yazici = new FisYazdirici(bilgi, seciliBoyut))
                using (PrintDialog pencere = new PrintDialog())
                {
                    pencere.Document = yazici.Belge;
                    pencere.UseEXDialog = true;
                    pencere.AllowPrintToFile = true;
                    pencere.AllowSomePages = false;
                    pencere.ShowHelp = false;
                    pencere.ShowNetwork = true;
                    if (pencere.ShowDialog(this) != DialogResult.OK) return;

                    yazici.YazdirmayaBasla();
                    yazici.Belge.Print();
                }

                Mesajlar.Bilgi(this, "Fiş, 80 mm termal rulo düzeninde yazıcıya gönderildi.\n\nPDF olarak kaydettiyseniz seçtiğiniz konuma kaydedildi.", "Yazdırma Tamamlandı");
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(this, "Fiş yazdırılamadı.", ex);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ipucu.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
