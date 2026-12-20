using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal enum ButonTuru
    {
        Birincil, Koyu, Ikincil, Tehlike, TehlikeYumusak, Basari, Hayalet
    }

    internal class TemaButon : Button
    {
        private bool ustunde;
        private bool basili;

        public ButonTuru Tur { get; set; }
        public IkonTipi? Ikon { get; set; }
        public bool IkonSadece { get; set; }

        public TemaButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Font = Tema.FontButon;
            Cursor = Cursors.Hand;
            Size = new Size(120, 38);
            TabStop = true;
            SetStyle(ControlStyles.Selectable, true);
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
            basili = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left) basili = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            basili = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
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

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color zemin = Parent != null ? Parent.BackColor : Tema.ArkaPlan;
            if (zemin.A == 0 || Parent is TemaKart) zemin = Color.White;
            using (SolidBrush zeminFirca = new SolidBrush(zemin))
            {
                g.FillRectangle(zeminFirca, ClientRectangle);
            }

            Color arka, yazi, kenar;
            RenkleriAl(zemin, out arka, out yazi, out kenar);

            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Tema.YuvarlakDoldur(g, alan, 8f, arka);
            if (kenar != Color.Empty)
            {
                Tema.YuvarlakCiz(g, alan, 8f, kenar, 1f);
            }
            if (Focused && ShowFocusCues)
            {
                Color odak = Tur == ButonTuru.Birincil || Tur == ButonTuru.Basari || Tur == ButonTuru.Tehlike || Tur == ButonTuru.Koyu
                    ? Color.FromArgb(160, 255, 255, 255)
                    : Color.FromArgb(140, 100, 116, 139);
                Tema.YuvarlakCiz(g, new RectangleF(3f, 3f, Width - 6.5f, Height - 6.5f), 6f, odak, 1.2f);
            }

            bool ikonVar = Ikon.HasValue;
            if (IkonSadece && ikonVar)
            {
                int boy = Math.Max(14, Math.Min(20, Math.Min(Width, Height) - 14));
                Rectangle ikonAlan = new Rectangle((Width - boy) / 2, (Height - boy) / 2, boy, boy);
                Tema.IkonCiz(g, ikonAlan, Ikon.Value, yazi);
                return;
            }

            string metin = Text ?? string.Empty;
            Size metinBoyut = TextRenderer.MeasureText(g, metin, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            int ikonGenislik = ikonVar ? 20 : 0;
            int bosluk = ikonVar && metin.Length > 0 ? 7 : 0;
            int toplam = metinBoyut.Width + ikonGenislik + bosluk;
            int baslaX = Math.Max(8, (Width - toplam) / 2);
            int icerikYukseklik = Math.Max(metinBoyut.Height, ikonVar ? 18 : 0);
            int icerikY = (Height - icerikYukseklik) / 2;

            if (ikonVar)
            {
                Rectangle ikonAlan = new Rectangle(baslaX, (Height - 18) / 2, 18, 18);
                Tema.IkonCiz(g, ikonAlan, Ikon.Value, yazi);
            }
            if (metin.Length > 0)
            {
                Rectangle metinAlan = new Rectangle(baslaX + ikonGenislik + bosluk, 0, Math.Max(1, Width - (baslaX + ikonGenislik + bosluk) - 4), Height);
                TextRenderer.DrawText(g, metin, Font, metinAlan, yazi, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
        }

        private void RenkleriAl(Color zemin, out Color arka, out Color yazi, out Color kenar)
        {
            kenar = Color.Empty;
            if (!Enabled)
            {
                arka = Color.FromArgb(226, 232, 240);
                yazi = Color.FromArgb(148, 163, 184);
                return;
            }

            switch (Tur)
            {
                case ButonTuru.Birincil:
                    arka = basili ? Tema.AmberKoyu : (ustunde ? Color.FromArgb(251, 191, 36) : Tema.Amber);
                    yazi = Tema.Lacivert;
                    break;
                case ButonTuru.Koyu:
                    arka = basili ? Color.FromArgb(15, 23, 42) : (ustunde ? Color.FromArgb(51, 65, 85) : Tema.Lacivert2);
                    yazi = Color.White;
                    break;
                case ButonTuru.Tehlike:
                    arka = basili ? Tema.KirmiziKoyu : (ustunde ? Color.FromArgb(239, 68, 68) : Tema.Kirmizi);
                    yazi = Color.White;
                    break;
                case ButonTuru.TehlikeYumusak:
                    arka = basili ? Color.FromArgb(254, 202, 202) : (ustunde ? Color.FromArgb(254, 226, 226) : Color.FromArgb(254, 242, 242));
                    yazi = Tema.KirmiziKoyu;
                    kenar = Color.FromArgb(254, 202, 202);
                    break;
                case ButonTuru.Basari:
                    arka = basili ? Tema.YesilKoyu : (ustunde ? Color.FromArgb(34, 197, 94) : Tema.Yesil);
                    yazi = Color.White;
                    break;
                case ButonTuru.Hayalet:
                    arka = basili ? Color.FromArgb(226, 232, 240) : (ustunde ? Color.FromArgb(241, 245, 249) : zemin);
                    yazi = Tema.MetinIkincil;
                    break;
                default:
                    arka = basili ? Color.FromArgb(226, 232, 240) : (ustunde ? Color.FromArgb(248, 250, 252) : Color.White);
                    yazi = Tema.Metin;
                    kenar = Color.FromArgb(203, 213, 225);
                    break;
            }
        }
    }

    internal class TemaKart : Panel
    {
        private int yaricap = 12;

        public int Yaricap
        {
            get { return yaricap; }
            set
            {
                yaricap = Math.Max(0, value);
                BolgeGuncelle();
                Invalidate();
            }
        }

        public Color KartRengi { get; set; }
        public Color KenarRengi { get; set; }
        public bool KenarCizilsin { get; set; }

        public TemaKart()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            KartRengi = Color.White;
            KenarRengi = Tema.KartKenar;
            KenarCizilsin = true;
            BackColor = Color.White;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BolgeGuncelle();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            BolgeGuncelle();
        }

        private void BolgeGuncelle()
        {
            if (Width <= 0 || Height <= 0) return;
            Region eski = Region;
            using (GraphicsPath yol = Tema.YuvarlakYol(new RectangleF(0f, 0f, Width, Height), yaricap))
            {
                Region = new Region(yol);
            }
            if (eski != null) eski.Dispose();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(KartRengi);
            if (KenarCizilsin)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Tema.YuvarlakCiz(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), yaricap, KenarRengi, 1f);
            }
            base.OnPaint(e);
        }
    }

    internal class NavButonu : Control
    {
        private bool ustunde;

        public IkonTipi Ikon { get; set; }
        public bool Aktif { get; set; }

        public NavButonu(string baslik, IkonTipi ikon)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = baslik;
            Ikon = ikon;
            Height = 42;
            Width = 216;
            Cursor = Cursors.Hand;
            Font = Tema.FontNormal;
            AccessibleName = baslik;
            AccessibleRole = AccessibleRole.PushButton;
            TabStop = false;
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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Tema.Sidebar);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF zemin = new RectangleF(12f, 3f, Width - 24f, Height - 6f);
            if (Aktif)
            {
                Tema.YuvarlakDoldur(g, zemin, 9f, Tema.SidebarAktif);
                Tema.YuvarlakDoldur(g, new RectangleF(12f, Height / 2f - 9f, 4f, 18f), 2f, Tema.Amber);
            }
            else if (ustunde)
            {
                Tema.YuvarlakDoldur(g, zemin, 9f, Tema.SidebarHover);
            }

            Color ikonRenk = Aktif ? Tema.Amber : (ustunde ? Tema.SidebarMetin : Tema.SidebarSoluk);
            Color yaziRenk = Aktif ? Color.White : (ustunde ? Color.White : Tema.SidebarMetin);
            Tema.IkonCiz(g, new Rectangle(28, (Height - 18) / 2, 18, 18), Ikon, ikonRenk);
            Font yaziFont = Aktif ? Tema.FontKalin : Tema.FontNormal;
            TextRenderer.DrawText(g, Text, yaziFont, new Rectangle(56, 0, Width - 68, Height), yaziRenk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }
    }

    internal class DurumPili : Control
    {
        private string durum = string.Empty;

        public DurumPili()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Height = 24;
            Width = 64;
            Font = Tema.FontPil;
        }

        public void Ayarla(string yeniDurum)
        {
            durum = yeniDurum ?? string.Empty;
            Size boyut = TextRenderer.MeasureText(durum, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            Width = Math.Max(58, boyut.Width + 22);
            Height = 24;
            AccessibleName = durum;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color zemin = Parent != null ? Parent.BackColor : Color.White;
            g.Clear(zemin);
            if (durum.Length == 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color arka, yazi;
            Tema.DurumRenkleri(durum, out arka, out yazi);
            RectangleF alan = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            Tema.YuvarlakDoldur(g, alan, 12f, arka);
            TextRenderer.DrawText(g, durum, Font, ClientRectangle, yazi, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    internal class KpiKarti : TemaKart
    {
        private string baslik = string.Empty;
        private string deger = string.Empty;
        private string altMetin = string.Empty;
        private IkonTipi ikon = IkonTipi.Panel;
        private Color vurgu = Tema.Amber;

        public KpiKarti()
        {
            Height = 124;
        }

        public void Ayarla(string yeniBaslik, string yeniDeger, string yeniAltMetin, IkonTipi yeniIkon, Color yeniVurgu)
        {
            baslik = yeniBaslik ?? string.Empty;
            deger = yeniDeger ?? string.Empty;
            altMetin = yeniAltMetin ?? string.Empty;
            ikon = yeniIkon;
            vurgu = yeniVurgu;
            AccessibleName = baslik + ": " + deger;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF ikonKutu = new RectangleF(Width - 66f, 18f, 46f, 46f);
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(26, vurgu)))
            {
                using (GraphicsPath yol = Tema.YuvarlakYol(ikonKutu, 12f))
                {
                    g.FillPath(firca, yol);
                }
            }
            Tema.IkonCiz(g, new Rectangle((int)(Width - 53f), 31, 20, 20), ikon, vurgu);

            int metinGenislik = Math.Max(10, Width - 94);
            TextRenderer.DrawText(g, baslik.ToUpper(Tema.Kultur), Tema.FontKucukKalin, new Rectangle(20, 16, metinGenislik, 18), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, deger, Tema.FontKpiDeger, new Rectangle(20, 36, Math.Max(10, Width - 34), 34), Tema.Metin, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, altMetin, Tema.FontKucuk, new Rectangle(20, Height - 36, Math.Max(10, Width - 34), 20), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }
    }

    internal class RaporVerisi
    {
        public string Baslik = string.Empty;
        public string Aciklama = string.Empty;
        public string AnaDeger = string.Empty;
        public string AltSatir1 = string.Empty;
        public string AltSatir2 = string.Empty;
        public IkonTipi Ikon = IkonTipi.Rapor;
        public Color Vurgu = Tema.Amber;
        public bool VeriVar = true;
    }

    internal class RaporKarti : TemaKart
    {
        private RaporVerisi veri = new RaporVerisi();

        public RaporKarti()
        {
            Height = 132;
        }

        public void Ayarla(RaporVerisi yeni)
        {
            veri = yeni ?? new RaporVerisi();
            AccessibleName = veri.Baslik + ": " + (veri.VeriVar ? veri.AnaDeger : "Kayıt bulunamadı");
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF ikonKutu = new RectangleF(20f, 22f, 52f, 52f);
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(26, veri.Vurgu)))
            using (GraphicsPath yol = Tema.YuvarlakYol(ikonKutu, 14f))
            {
                g.FillPath(firca, yol);
            }
            Tema.IkonCiz(g, new Rectangle(36, 38, 20, 20), veri.Ikon, veri.Vurgu);

            int x = 88;
            int genislik = Math.Max(10, Width - x - 18);
            TextRenderer.DrawText(g, veri.Baslik.ToUpper(Tema.Kultur), Tema.FontKucukKalin, new Rectangle(x, 15, genislik, 18), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            if (veri.VeriVar)
            {
                TextRenderer.DrawText(g, veri.AnaDeger, Tema.FontRaporDeger, new Rectangle(x, 35, genislik, 28), Tema.Metin, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, veri.AltSatir1, Tema.FontKucuk, new Rectangle(x, 68, genislik, 20), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, veri.AltSatir2, Tema.FontKucuk, new Rectangle(x, 91, genislik, 20), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
            else
            {
                TextRenderer.DrawText(g, "Kayıt bulunamadı", Tema.FontRaporDeger, new Rectangle(x, 35, genislik, 28), Tema.MetinSoluk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, veri.Aciklama, Tema.FontKucuk, new Rectangle(x, 68, genislik, 40), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.WordBreak);
            }
        }
    }

    internal class GrafikCubuk : Control
    {
        private readonly List<KeyValuePair<DateTime, decimal>> gunler = new List<KeyValuePair<DateTime, decimal>>();
        private readonly ToolTip ipucu = new ToolTip();
        private int sonVurgu = -1;
        private static readonly Font eksenFont = Tema.Yazi(8F);
        private static readonly Font degerFont = Tema.Yazi(7.5F, FontStyle.Bold);
        private static readonly Font bosFont = Tema.Yazi(9.5F);

        public GrafikCubuk()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public void Ayarla(IEnumerable<KeyValuePair<DateTime, decimal>> veri)
        {
            gunler.Clear();
            if (veri != null) gunler.AddRange(veri);
            sonVurgu = -1;
            Invalidate();
        }

        private static decimal GuzelTavan(decimal enBuyuk)
        {
            if (enBuyuk <= 0m) return 100m;
            double ham = (double)enBuyuk / 4.0;
            double us = Math.Pow(10, Math.Floor(Math.Log10(ham)));
            double kat = ham / us;
            double guzel;
            if (kat <= 1) guzel = 1;
            else if (kat <= 2) guzel = 2;
            else if (kat <= 2.5) guzel = 2.5;
            else if (kat <= 5) guzel = 5;
            else guzel = 10;
            return (decimal)(guzel * us * 4.0);
        }

        private Rectangle CizimAlani()
        {
            return new Rectangle(58, 20, Math.Max(10, Width - 70), Math.Max(10, Height - 52));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int yeni = -1;
            Rectangle alan = CizimAlani();
            if (gunler.Count > 0 && e.X >= alan.Left && e.X <= alan.Right && e.Y >= alan.Top && e.Y <= alan.Bottom)
            {
                double oran = (double)(e.X - alan.Left) / Math.Max(1, alan.Width);
                yeni = Math.Min(gunler.Count - 1, Math.Max(0, (int)(oran * gunler.Count)));
            }
            if (yeni != sonVurgu)
            {
                sonVurgu = yeni;
                Invalidate();
            }
            if (yeni >= 0)
            {
                KeyValuePair<DateTime, decimal> g = gunler[yeni];
                ipucu.SetToolTip(this, g.Key.ToString("dd MMMM yyyy, dddd", Tema.Kultur) + "\nTahsilat: " + Tema.Para(g.Value));
            }
            else
            {
                ipucu.SetToolTip(this, string.Empty);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (sonVurgu != -1)
            {
                sonVurgu = -1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle alan = CizimAlani();
            if (alan.Width < 30 || alan.Height < 30) return;

            decimal enBuyuk = 0m;
            for (int i = 0; i < gunler.Count; i++)
            {
                if (gunler[i].Value > enBuyuk) enBuyuk = gunler[i].Value;
            }
            decimal tavan = GuzelTavan(enBuyuk);

            using (Pen izgara = new Pen(Color.FromArgb(238, 242, 246), 1f))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float oran = i / 4f;
                    float y = alan.Bottom - oran * alan.Height;
                    g.DrawLine(izgara, alan.Left, y, alan.Right, y);
                    decimal deger = tavan * i / 4m;
                    string etiket = "₺" + deger.ToString("N0", Tema.Kultur);
                    TextRenderer.DrawText(g, etiket, eksenFont, new Rectangle(0, (int)y - 9, alan.Left - 10, 18), Tema.MetinSoluk, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }

            if (gunler.Count == 0 || enBuyuk <= 0m)
            {
                TextRenderer.DrawText(g, "Son 30 günde tahsilat bulunmuyor.", bosFont, alan, Tema.MetinSoluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                return;
            }

            int adet = gunler.Count;
            float dilim = (float)alan.Width / adet;
            float cubukGenislik = Math.Max(4f, Math.Min(26f, dilim * 0.58f));

            for (int i = 0; i < adet; i++)
            {
                decimal tutar = gunler[i].Value;
                float merkezX = alan.Left + dilim * (i + 0.5f);
                if (tutar > 0m)
                {
                    float yukseklik = Math.Max(3f, (float)(tutar / tavan) * alan.Height);
                    RectangleF cubuk = new RectangleF(merkezX - cubukGenislik / 2f, alan.Bottom - yukseklik, cubukGenislik, yukseklik);
                    Color ust = i == sonVurgu ? Tema.Lacivert2 : Color.FromArgb(251, 191, 36);
                    Color alt = i == sonVurgu ? Tema.Lacivert : Tema.Amber;
                    using (GraphicsPath yol = Tema.YuvarlakYol(cubuk, Math.Min(5f, cubukGenislik / 2f)))
                    using (LinearGradientBrush firca = new LinearGradientBrush(new RectangleF(cubuk.X, cubuk.Y - 1f, Math.Max(1f, cubuk.Width), Math.Max(1f, cubuk.Height + 2f)), ust, alt, LinearGradientMode.Vertical))
                    {
                        g.FillPath(firca, yol);
                    }
                    if (dilim >= 24f)
                    {
                        string degerMetni = tutar.ToString("N0", Tema.Kultur);
                        Size b = TextRenderer.MeasureText(g, degerMetni, degerFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                        int tx = (int)(merkezX - b.Width / 2f);
                        tx = Math.Max(alan.Left, Math.Min(alan.Right - b.Width, tx));
                        int ty = Math.Max(2, (int)(cubuk.Y - b.Height - 2));
                        TextRenderer.DrawText(g, degerMetni, degerFont, new Point(tx, ty), Tema.MetinIkincil, TextFormatFlags.NoPadding);
                    }
                }

                if ((adet - 1 - i) % 7 == 0)
                {
                    string etiket = gunler[i].Key.ToString("dd MMM", Tema.Kultur);
                    int genislik = 60;
                    int lx = (int)Math.Max(alan.Left - 10, Math.Min(Width - genislik, merkezX - genislik / 2f));
                    TextRenderer.DrawText(g, etiket, eksenFont, new Rectangle(lx, alan.Bottom + 6, genislik, 18), Tema.MetinSoluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }
    }

    internal class GrafikHalka : Control
    {
        private decimal nakit;
        private decimal kart;
        private static readonly Font oranFont = Tema.Yazi(9.5F);
        private static readonly Font tutarFont = Tema.Yazi(11F, FontStyle.Bold);
        private static readonly Font toplamFont = Tema.Yazi(12.5F, FontStyle.Bold);
        private static readonly Font toplamAltFont = Tema.Yazi(8F);

        public GrafikHalka()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public void Ayarla(decimal yeniNakit, decimal yeniKart)
        {
            nakit = yeniNakit;
            kart = yeniKart;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int d = Math.Min(Math.Min(150, Height - 32), Width - 190);
            if (d < 84) d = Math.Min(84, Math.Max(40, Height - 20));
            int x = 20;
            int y = (Height - d) / 2;
            float kalinlik = Math.Max(14f, d * 0.165f);
            decimal toplam = nakit + kart;

            RectangleF halka = new RectangleF(x + kalinlik / 2f, y + kalinlik / 2f, d - kalinlik, d - kalinlik);
            using (Pen arkaKalem = new Pen(Color.FromArgb(226, 232, 240), kalinlik))
            {
                arkaKalem.StartCap = LineCap.Flat;
                arkaKalem.EndCap = LineCap.Flat;
                g.DrawEllipse(arkaKalem, halka);
            }

            if (toplam > 0m)
            {
                float nakitAci = (float)(nakit / toplam) * 360f;
                if (nakitAci > 0.05f)
                {
                    using (Pen nakitKalem = new Pen(Tema.Yesil, kalinlik))
                    {
                        nakitKalem.StartCap = LineCap.Flat;
                        nakitKalem.EndCap = LineCap.Flat;
                        g.DrawArc(nakitKalem, halka, -90f, nakitAci);
                    }
                }
                float kartAci = 360f - nakitAci;
                if (kartAci > 0.05f)
                {
                    using (Pen kartKalem = new Pen(Tema.Mavi, kalinlik))
                    {
                        kartKalem.StartCap = LineCap.Flat;
                        kartKalem.EndCap = LineCap.Flat;
                        g.DrawArc(kartKalem, halka, -90f + nakitAci, kartAci);
                    }
                }
            }

            Rectangle merkez = new Rectangle(x, y, d, d);
            TextRenderer.DrawText(g, Tema.Para(toplam), toplamFont, new Rectangle(x + 8, y + d / 2 - 20, d - 16, 24), Tema.Metin, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, "Toplam Tahsilat", toplamAltFont, new Rectangle(x, y + d / 2 + 6, d, 18), Tema.MetinIkincil, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            int lx = x + d + 24;
            int genislik = Math.Max(30, Width - lx - 14);
            int basY = Height / 2 - 42;
            HalkaSatiriCiz(g, lx, basY, genislik, "Nakit", nakit, toplam, Tema.Yesil);
            HalkaSatiriCiz(g, lx, basY + 48, genislik, "Kart", kart, toplam, Tema.Mavi);
        }

        private static void HalkaSatiriCiz(Graphics g, int x, int y, int genislik, string ad, decimal tutar, decimal toplam, Color renk)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Tema.YuvarlakDoldur(g, new RectangleF(x, y + 5, 10, 10), 5f, renk);
            string oran = toplam > 0m ? "%" + Math.Round(tutar / toplam * 100m).ToString("0", Tema.Kultur) : "%0";
            TextRenderer.DrawText(g, ad + "  ·  " + oran, oranFont, new Rectangle(x + 17, y, Math.Max(10, genislik - 17), 20), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, Tema.Para(tutar), tutarFont, new Rectangle(x + 17, y + 19, Math.Max(10, genislik - 17), 22), Tema.Metin, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }
    }

    internal class AramaKutusu : TemaKart
    {
        private readonly TextBox kutu = new TextBox();
        private readonly Label yerTutucu = new Label();
        private readonly string yerTutucuMetin;

        public event EventHandler MetinDegisti;

        public string Metin
        {
            get { return kutu.Text; }
            set
            {
                kutu.Text = value ?? string.Empty;
                YerTutucuGuncelle();
            }
        }

        public AramaKutusu(string yerTutucuMetin = "Ara...")
        {
            this.yerTutucuMetin = yerTutucuMetin ?? string.Empty;
            Yaricap = 8;
            Height = 34;
            Width = 220;
            BackColor = Color.White;
            KartRengi = Color.White;
            Cursor = Cursors.IBeam;
            TabStop = false;

            kutu.BorderStyle = BorderStyle.None;
            kutu.Font = Tema.FontNormal;
            kutu.BackColor = Color.White;
            kutu.ForeColor = Tema.Metin;
            kutu.Location = new Point(32, 7);
            kutu.Width = 170;
            kutu.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            kutu.TextChanged += delegate
            {
                YerTutucuGuncelle();
                EventHandler olay = MetinDegisti;
                if (olay != null) olay(this, EventArgs.Empty);
            };

            yerTutucu.AutoSize = false;
            yerTutucu.Font = Tema.FontNormal;
            yerTutucu.ForeColor = Tema.MetinSoluk;
            yerTutucu.BackColor = Color.White;
            yerTutucu.Text = this.yerTutucuMetin;
            yerTutucu.AutoEllipsis = true;
            yerTutucu.TextAlign = ContentAlignment.MiddleLeft;
            yerTutucu.Location = new Point(33, 6);
            yerTutucu.Size = new Size(170, 22);
            yerTutucu.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            yerTutucu.Click += delegate { kutu.Focus(); };

            Controls.Add(kutu);
            Controls.Add(yerTutucu);
            Click += delegate { kutu.Focus(); };
            Resize += delegate { GenislikAyarla(); };
            GenislikAyarla();
        }

        public void Odaklan()
        {
            kutu.Focus();
        }

        private void GenislikAyarla()
        {
            int genislik = Math.Max(60, Width - 32 - 12);
            kutu.Width = genislik;
            yerTutucu.Width = genislik;
        }

        private void YerTutucuGuncelle()
        {
            yerTutucu.Visible = kutu.Text.Length == 0;
            yerTutucu.Text = yerTutucuMetin;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Tema.IkonCiz(g, new Rectangle(10, 9, 16, 16), IkonTipi.Ara, kutu.Focused ? Tema.AmberKoyu : Tema.MetinSoluk);
        }
    }
}
