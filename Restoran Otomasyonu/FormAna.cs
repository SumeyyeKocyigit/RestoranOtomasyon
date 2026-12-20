using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class FormAna : Form, IAnaKabuk
    {
        private readonly Panel pnlKenar = new Panel();
        private readonly FlowLayoutPanel pnlMenu = new FlowLayoutPanel();
        private readonly Panel pnlMarka = new Panel();
        private readonly Panel pnlAlt = new Panel();
        private readonly Panel pnlSag = new Panel();
        private readonly Panel pnlBaslik = new Panel();
        private readonly Panel pnlSayfaHost = new Panel();
        private readonly Label lblBaslik = new Label();
        private readonly Label lblAltBaslik = new Label();
        private readonly Label lblUstBilgi = new Label();
        private readonly Label lblDurum = new Label();
        private readonly Label lblDb = new Label();
        private readonly Dictionary<string, NavButonu> navlar = new Dictionary<string, NavButonu>();
        private readonly Dictionary<string, SayfaBase> sayfalar = new Dictionary<string, SayfaBase>();
        private readonly Timer zamanlayici = new Timer();
        private SayfaBase aktifSayfa;
        private string aktifAnahtar = string.Empty;
        private string kullaniciAdi = "Yönetici";
        private string gorev = "Müdür";
        private bool bagli;
        private bool cikisYapildi;
        private readonly TemaButon btnCikis = new TemaButon();
        private readonly Dictionary<string, Label> menuBasliklari = new Dictionary<string, Label>();
        private readonly Dictionary<string, string> menuGruplari = new Dictionary<string, string>();

        public bool CikisYapildi { get { return cikisYapildi; } }

        public string KullaniciAdi
        {
            get { return kullaniciAdi; }
            set { kullaniciAdi = string.IsNullOrWhiteSpace(value) ? "Yönetici" : value.Trim(); }
        }

        public void OturumAc(OturumBilgi oturum)
        {
            if (oturum == null) return;
            kullaniciAdi = oturum.AdSoyad;
            gorev = string.IsNullOrWhiteSpace(oturum.Gorev) ? "Müdür" : oturum.Gorev.Trim();
            GorevMenusunuUygula();
            GuncelleSaat();
        }

        public FormAna()
        {
            Text = "Sevgiden Tatlar | Restoran Otomasyonu";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            BackColor = Tema.ArkaPlan;
            Font = Tema.FontNormal;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1240, 740);
            DoubleBuffered = true;
            Tema.IkonUygula(this);
            Kurulum();
        }

        private void Kurulum()
        {
            pnlKenar.Dock = DockStyle.Left;
            pnlKenar.Width = 240;
            pnlKenar.BackColor = Tema.Sidebar;

            pnlMarka.Dock = DockStyle.Top;
            pnlMarka.Height = 84;
            pnlMarka.BackColor = Tema.Sidebar;
            pnlMarka.Paint += Marka_Paint;

            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Height = 58;
            pnlAlt.BackColor = Color.FromArgb(12, 22, 37);
            pnlAlt.Paint += Alt_Paint;

            lblDurum.AutoSize = true;
            lblDurum.Text = "SQL Server Bağlı";
            lblDurum.Font = Tema.FontKucukKalin;
            lblDurum.ForeColor = Tema.SidebarMetin;
            lblDurum.BackColor = pnlAlt.BackColor;
            lblDurum.Location = new Point(38, 12);

            lblDb.AutoSize = true;
            lblDb.Text = "RestoranOtomasyon";
            lblDb.Font = Tema.Yazi(8.5F);
            lblDb.ForeColor = Tema.SidebarSoluk;
            lblDb.BackColor = pnlAlt.BackColor;
            lblDb.Location = new Point(38, 32);
            pnlAlt.Controls.Add(lblDb);
            pnlAlt.Controls.Add(lblDurum);

            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.FlowDirection = FlowDirection.TopDown;
            pnlMenu.WrapContents = false;
            pnlMenu.AutoScroll = false;
            pnlMenu.BackColor = Tema.Sidebar;
            pnlMenu.Padding = new Padding(0, 4, 0, 4);

            MenuBasligi("GENEL", "genel");
            MenuButonu("panel", "Gösterge Paneli", IkonTipi.Panel, true, "genel");
            MenuBasligi("OPERASYON", "operasyon");
            MenuButonu("masalar", "Masalar", IkonTipi.Masa, true, "operasyon");
            MenuButonu("siparisler", "Siparişler", IkonTipi.Siparis, true, "operasyon");
            MenuButonu("odemeler", "Ödemeler", IkonTipi.Odeme, true, "operasyon");
            MenuBasligi("YÖNETİM", "yonetim");
            MenuButonu("urunler", "Ürünler", IkonTipi.Urun, false, "yonetim");
            MenuButonu("kategoriler", "Kategoriler", IkonTipi.Kategori, false, "yonetim");
            MenuButonu("musteriler", "Müşteriler", IkonTipi.Musteri, false, "yonetim");
            MenuButonu("calisanlar", "Çalışanlar", IkonTipi.Calisan, false, "yonetim");
            MenuBasligi("ANALİZ", "analiz");
            MenuButonu("raporlar", "Raporlar", IkonTipi.Rapor, true, "analiz");

            btnCikis.Name = "btnAnaCikis";
            btnCikis.Text = "Çıkış";
            btnCikis.Tur = ButonTuru.Hayalet;
            btnCikis.Ikon = IkonTipi.Kapat;
            btnCikis.Size = new Size(216, 36);
            btnCikis.Margin = new Padding(12, 10, 12, 4);
            btnCikis.Click += delegate
            {
                cikisYapildi = true;
                Close();
            };
            pnlMenu.Controls.Add(btnCikis);

            pnlKenar.Controls.Add(pnlMenu);
            pnlKenar.Controls.Add(pnlAlt);
            pnlKenar.Controls.Add(pnlMarka);

            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 88;
            pnlBaslik.BackColor = Tema.ArkaPlan;
            pnlBaslik.Paint += Baslik_Paint;

            lblBaslik.AutoSize = true;
            lblBaslik.Font = Tema.FontSayfaBaslik;
            lblBaslik.ForeColor = Tema.Metin;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Location = new Point(26, 15);
            lblBaslik.Text = "Gösterge Paneli";

            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = Tema.FontAltBaslik;
            lblAltBaslik.ForeColor = Tema.MetinIkincil;
            lblAltBaslik.BackColor = Color.Transparent;
            lblAltBaslik.Location = new Point(28, 57);
            lblAltBaslik.Text = "Restoranın anlık durumu";

            lblUstBilgi.AutoSize = false;
            lblUstBilgi.AutoEllipsis = true;
            lblUstBilgi.Dock = DockStyle.Right;
            lblUstBilgi.Width = 430;
            lblUstBilgi.TextAlign = ContentAlignment.MiddleRight;
            lblUstBilgi.Font = Tema.FontKucuk;
            lblUstBilgi.ForeColor = Tema.MetinIkincil;
            lblUstBilgi.BackColor = Color.Transparent;
            lblUstBilgi.Padding = new Padding(0, 4, 24, 0);

            pnlBaslik.Controls.Add(lblUstBilgi);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Controls.Add(lblBaslik);

            pnlSayfaHost.Dock = DockStyle.Fill;
            pnlSayfaHost.BackColor = Tema.ArkaPlan;
            pnlSayfaHost.Padding = new Padding(24, 0, 24, 22);

            pnlSag.Dock = DockStyle.Fill;
            pnlSag.BackColor = Tema.ArkaPlan;
            pnlSag.Controls.Add(pnlSayfaHost);
            pnlSag.Controls.Add(pnlBaslik);

            Controls.Add(pnlSag);
            Controls.Add(pnlKenar);

            zamanlayici.Interval = 10000;
            zamanlayici.Tick += Zamanlayici_Tick;
        }

        private void MenuBasligi(string metin, string grup)
        {
            Label baslik = new Label();
            baslik.Text = metin;
            baslik.Font = Tema.Yazi(8F, FontStyle.Bold);
            baslik.ForeColor = Tema.SidebarSoluk;
            baslik.BackColor = Tema.Sidebar;
            baslik.Width = 216;
            baslik.Height = 28;
            baslik.Margin = new Padding(12, 6, 12, 0);
            baslik.TextAlign = ContentAlignment.BottomLeft;
            baslik.Padding = new Padding(16, 0, 0, 5);
            pnlMenu.Controls.Add(baslik);
            menuBasliklari[grup] = baslik;
        }

        private void MenuButonu(string anahtar, string baslik, IkonTipi ikon, bool sayfa, string grup)
        {
            NavButonu buton = new NavButonu(baslik, ikon);
            buton.Name = "nav_" + anahtar;
            buton.Width = 216;
            buton.Height = 40;
            buton.Margin = new Padding(12, 1, 12, 1);
            if (sayfa)
            {
                buton.Click += delegate { SayfaGoster(anahtar); };
            }
            else
            {
                buton.Click += delegate { YonetimAc(anahtar); };
            }
            pnlMenu.Controls.Add(buton);
            navlar[anahtar] = buton;
            menuGruplari[anahtar] = grup;
        }

        private bool MenuIzinli(string anahtar)
        {
            if (string.Equals(gorev, "Müdür", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(gorev, "Şef", StringComparison.OrdinalIgnoreCase))
            {
                return anahtar == "panel" || anahtar == "urunler";
            }
            if (string.Equals(gorev, "Kasiyer", StringComparison.OrdinalIgnoreCase))
            {
                return anahtar == "panel" || anahtar == "siparisler" || anahtar == "odemeler";
            }
            if (string.Equals(gorev, "Garson", StringComparison.OrdinalIgnoreCase))
            {
                return anahtar == "masalar" || anahtar == "siparisler";
            }
            return true;
        }

        private void GorevMenusunuUygula()
        {
            foreach (KeyValuePair<string, NavButonu> cift in navlar)
            {
                cift.Value.Visible = MenuIzinli(cift.Key);
            }

            foreach (KeyValuePair<string, Label> cift in menuBasliklari)
            {
                bool gorunur = false;
                foreach (KeyValuePair<string, string> menu in menuGruplari)
                {
                    if (menu.Value == cift.Key && navlar[menu.Key].Visible)
                    {
                        gorunur = true;
                        break;
                    }
                }
                cift.Value.Visible = gorunur;
            }
        }

        private string IlkIzinliSayfa()
        {
            string[] sira = { "panel", "masalar", "siparisler", "odemeler", "raporlar" };
            foreach (string anahtar in sira)
            {
                if (MenuIzinli(anahtar)) return anahtar;
            }
            return "panel";
        }

        private void Marka_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF logoAlan = new RectangleF(16f, 12f, 60f, 60f);
            if (!Tema.LogoDoldur(g, logoAlan, 13f))
            {
                Tema.YuvarlakDoldur(g, logoAlan, 13f, Tema.Amber);
                using (Font logoFont = Tema.Yazi(15F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, "ST", logoFont, Rectangle.Round(logoAlan), Tema.Lacivert, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }

            Rectangle adAlan = new Rectangle(88, 21, 144, 24);
            Rectangle altAlan = new Rectangle(88, 45, 144, 20);
            using (Font adFont = Tema.Yazi(12.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Sevgiden Tatlar", adFont, adAlan, Color.White, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
            TextRenderer.DrawText(g, "Restoran Otomasyonu", Tema.FontKucuk, altAlan, Tema.SidebarSoluk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }

        private void Alt_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen kalem = new Pen(Color.FromArgb(28, 46, 70)))
            {
                g.DrawLine(kalem, 0, 0, pnlAlt.Width, 0);
            }
            Color nokta = bagli ? Color.FromArgb(34, 197, 94) : Color.FromArgb(239, 68, 68);
            using (SolidBrush firca = new SolidBrush(nokta))
            {
                g.FillEllipse(firca, 21, 25, 8, 8);
            }
        }

        private void Baslik_Paint(object sender, PaintEventArgs e)
        {
            using (Pen kalem = new Pen(Color.FromArgb(226, 232, 240)))
            {
                e.Graphics.DrawLine(kalem, 0, pnlBaslik.Height - 1, pnlBaslik.Width, pnlBaslik.Height - 1);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GuncelleSaat();
            zamanlayici.Start();
            TestBaglanti();
            GorevMenusunuUygula();
            SayfaGoster(IlkIzinliSayfa());
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            zamanlayici.Stop();
            base.OnFormClosed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                zamanlayici.Stop();
                zamanlayici.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            GuncelleSaat();
        }

        private void GuncelleSaat()
        {
            DateTime simdi = DateTime.Now;
            lblUstBilgi.Text = kullaniciAdi + "  ·  " + gorev + "   ·   " + simdi.ToString("dd MMMM yyyy, dddd", Tema.Kultur) + "   ·   " + simdi.ToString("HH:mm", Tema.Kultur);
        }

        private void TestBaglanti()
        {
            string hata;
            bagli = Veri.BaglantiTest(out hata);
            lblDurum.Text = bagli ? "SQL Server Bağlı" : "Bağlantı Kurulamadı";
            lblDb.Text = bagli ? "RestoranOtomasyon" : "Ayarları kontrol edin";
            pnlAlt.Invalidate();
        }

        private void GuncelleBaslik(string anahtar)
        {
            switch (anahtar)
            {
                case "masalar":
                    lblBaslik.Text = "Masalar";
                    lblAltBaslik.Text = "Salon planı, masa durumları ve hızlı sipariş işlemleri";
                    break;
                case "siparisler":
                    lblBaslik.Text = "Siparişler";
                    lblAltBaslik.Text = "Sipariş oluşturma, ürün ekleme, iptal ve ödeme işlemleri";
                    break;
                case "odemeler":
                    lblBaslik.Text = "Ödemeler";
                    lblAltBaslik.Text = "Tahsilat kayıtları, ödeme türü değişikliği ve geri alma";
                    break;
                case "raporlar":
                    lblBaslik.Text = "Raporlar";
                    lblAltBaslik.Text = "Özel sorgular ve ürün değişiklik geçmişi";
                    break;
                default:
                    lblBaslik.Text = "Gösterge Paneli";
                    lblAltBaslik.Text = "Restoranın anlık durumu, ciro ve stok özeti";
                    break;
            }
        }

        private SayfaBase SayfaOlustur(string anahtar)
        {
            switch (anahtar)
            {
                case "masalar":
                    return new SayfaMasalar(this);
                case "siparisler":
                    return new SayfaSiparisler(this);
                case "odemeler":
                    return new SayfaOdemeler(this);
                case "raporlar":
                    return new SayfaRaporlar(this);
                case "panel":
                    return new SayfaPanel(this);
                default:
                    return null;
            }
        }

        public void SayfaGoster(string anahtar)
        {
            if (!MenuIzinli(anahtar))
            {
                Mesajlar.Uyari(this, "Bu ekran " + gorev + " görevi için açık değildir.", "Yetki");
                return;
            }

            try
            {
                SayfaBase sayfa;
                if (!sayfalar.TryGetValue(anahtar, out sayfa))
                {
                    sayfa = SayfaOlustur(anahtar);
                    if (sayfa == null) return;
                    sayfa.Name = "sayfa_" + anahtar;
                    sayfalar[anahtar] = sayfa;
                }

                if (aktifSayfa == sayfa)
                {
                    sayfa.Yenile();
                    return;
                }

                pnlSayfaHost.SuspendLayout();
                pnlSayfaHost.Controls.Clear();
                pnlSayfaHost.Controls.Add(sayfa);
                pnlSayfaHost.ResumeLayout();

                aktifSayfa = sayfa;
                aktifAnahtar = anahtar;
                foreach (KeyValuePair<string, NavButonu> cift in navlar)
                {
                    cift.Value.Aktif = cift.Key == anahtar;
                }
                GuncelleBaslik(anahtar);
                sayfa.Yenile();
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(this, "Sayfa açılırken hata oluştu.", ex);
            }
        }

        private void YonetimAc(string anahtar)
        {
            if (!MenuIzinli(anahtar))
            {
                Mesajlar.Uyari(this, "Bu ekran " + gorev + " görevi için açık değildir.", "Yetki");
                return;
            }

            try
            {
                Form pencere = null;
                if (anahtar == "urunler") pencere = new Form1();
                else if (anahtar == "kategoriler") pencere = new Form2();
                else if (anahtar == "musteriler") pencere = new Form3();
                else if (anahtar == "calisanlar") pencere = new Form4();
                if (pencere == null) return;

                using (pencere)
                {
                    pencere.ShowDialog(this);
                }
                AktifSayfayiYenile();
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(this, "Yönetim penceresi açılırken hata oluştu.", ex);
            }
        }

        public void YeniSiparisBaslat(int? masaID)
        {
            SayfaGoster("siparisler");
            SayfaSiparisler siparisler = aktifSayfa as SayfaSiparisler;
            if (siparisler != null)
            {
                siparisler.YeniSiparisAc(masaID);
            }
        }

        public void OdemeAl(int? siparisID)
        {
            try
            {
                using (FormOdemeAl dialog = new FormOdemeAl(siparisID))
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    AktifSayfayiYenile();
                    SayfaSiparisler siparisler = aktifSayfa as SayfaSiparisler;
                    if (siparisler != null && dialog.OdenenSiparisID > 0)
                    {
                        siparisler.SiparisSec(dialog.OdenenSiparisID);
                    }
                    Mesajlar.Bilgi(this, dialog.BasariMesaji, "Ödeme Alındı");
                }
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(this, "Ödeme işlemi sırasında hata oluştu.", ex);
            }
        }

        public void SiparisiGoster(int siparisID)
        {
            SayfaGoster("siparisler");
            SayfaSiparisler siparisler = aktifSayfa as SayfaSiparisler;
            if (siparisler != null)
            {
                siparisler.SiparisSec(siparisID);
            }
        }

        public void AktifSayfayiYenile()
        {
            if (aktifSayfa != null)
            {
                try
                {
                    aktifSayfa.Yenile();
                }
                catch (Exception ex)
                {
                    Mesajlar.Hata(this, "Sayfa yenilenirken hata oluştu.", ex);
                }
            }
            if (aktifAnahtar.Length > 0)
            {
                TestBaglanti();
            }
        }
    }
}
