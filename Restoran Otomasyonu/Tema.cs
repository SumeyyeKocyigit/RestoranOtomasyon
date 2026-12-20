using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal enum IkonTipi
    {
        Panel, Masa, Siparis, Odeme, Rapor, Urun, Kategori, Musteri, Calisan,
        Ekle, Duzenle, Sil, Yenile, Ara, Para, Uyari, Onay, Kapat, Kisi, Fis, Yazdir, Takvim, Saat, SagOk, SolOk
    }

    internal static class Tema
    {
        public static readonly CultureInfo Kultur = new CultureInfo("tr-TR");

        public static readonly Color ArkaPlan = Color.FromArgb(241, 245, 249);
        public static readonly Color KartArka = Color.White;
        public static readonly Color KartKenar = Color.FromArgb(226, 232, 240);
        public static readonly Color KenarCizgi = Color.FromArgb(238, 242, 246);
        public static readonly Color SatirArka = Color.FromArgb(250, 251, 253);
        public static readonly Color Lacivert = Color.FromArgb(15, 23, 42);
        public static readonly Color Lacivert2 = Color.FromArgb(30, 41, 59);
        public static readonly Color Metin = Color.FromArgb(15, 23, 42);
        public static readonly Color MetinIkincil = Color.FromArgb(100, 116, 139);
        public static readonly Color MetinSoluk = Color.FromArgb(148, 163, 184);
        public static readonly Color Amber = Color.FromArgb(245, 158, 11);
        public static readonly Color AmberKoyu = Color.FromArgb(217, 119, 6);
        public static readonly Color AmberAcik = Color.FromArgb(254, 243, 199);
        public static readonly Color Yesil = Color.FromArgb(22, 163, 74);
        public static readonly Color YesilKoyu = Color.FromArgb(21, 128, 61);
        public static readonly Color YesilAcik = Color.FromArgb(220, 252, 231);
        public static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
        public static readonly Color KirmiziKoyu = Color.FromArgb(185, 28, 28);
        public static readonly Color KirmiziAcik = Color.FromArgb(254, 226, 226);
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        public static readonly Color MaviKoyu = Color.FromArgb(29, 78, 216);
        public static readonly Color MaviAcik = Color.FromArgb(219, 234, 254);
        public static readonly Color Turuncu = Color.FromArgb(234, 88, 12);
        public static readonly Color TuruncuKoyu = Color.FromArgb(194, 65, 12);
        public static readonly Color TuruncuAcik = Color.FromArgb(255, 237, 213);
        public static readonly Color Mor = Color.FromArgb(124, 58, 237);
        public static readonly Color MorAcik = Color.FromArgb(237, 233, 254);
        public static readonly Color Sidebar = Color.FromArgb(15, 27, 45);
        public static readonly Color SidebarHover = Color.FromArgb(27, 43, 67);
        public static readonly Color SidebarAktif = Color.FromArgb(34, 52, 80);
        public static readonly Color SidebarMetin = Color.FromArgb(203, 213, 225);
        public static readonly Color SidebarSoluk = Color.FromArgb(124, 147, 178);
        public static readonly Color GirisArka = Color.FromArgb(248, 250, 252);
        public static readonly Color Secim = Color.FromArgb(254, 243, 199);

        public static readonly Font FontNormal = Yazi(10F);
        public static readonly Font FontKalin = Yazi(10F, FontStyle.Bold);
        public static readonly Font FontKucuk = Yazi(9F);
        public static readonly Font FontKucukKalin = Yazi(9F, FontStyle.Bold);
        public static readonly Font FontPil = Yazi(8.5F, FontStyle.Bold);
        public static readonly Font FontKartBaslik = Yazi(11.5F, FontStyle.Bold);
        public static readonly Font FontSayfaBaslik = Yazi(20F, FontStyle.Bold);
        public static readonly Font FontAltBaslik = Yazi(10F);
        public static readonly Font FontKpiDeger = Yazi(20F, FontStyle.Bold);
        public static readonly Font FontRaporDeger = Yazi(15F, FontStyle.Bold);
        public static readonly Font FontMasaNo = Yazi(15F, FontStyle.Bold);
        public static readonly Font FontBuyuk = Yazi(23F, FontStyle.Bold);
        public static readonly Font FontButon = Yazi(9.5F, FontStyle.Bold);
        public static readonly Font FontGiris = Yazi(10.5F);

        public static Font Yazi(float boyut, FontStyle stil = FontStyle.Regular, string aile = "Segoe UI")
        {
            return new Font(aile, boyut, stil, GraphicsUnit.Point);
        }

        private static Bitmap logo;
        private static Icon uygulamaIkonu;

        public static Image Logo()
        {
            if (logo == null)
            {
                using (Stream akis = typeof(Tema).Assembly.GetManifestResourceStream("Restoran_Otomasyonu.Resimler.logo.png"))
                {
                    if (akis == null) return null;
                    using (Image ham = Image.FromStream(akis))
                    {
                        logo = new Bitmap(ham);
                    }
                }
            }
            return logo;
        }

        public static Icon UygulamaIkonu()
        {
            if (uygulamaIkonu == null)
            {
                using (Stream akis = typeof(Tema).Assembly.GetManifestResourceStream("Restoran_Otomasyonu.Resimler.logo.ico"))
                {
                    if (akis == null) return null;
                    uygulamaIkonu = new Icon(akis);
                }
            }
            return uygulamaIkonu;
        }

        public static void IkonUygula(Form form)
        {
            if (form == null) return;
            Icon ikon = UygulamaIkonu();
            if (ikon == null) return;
            form.ShowIcon = true;
            form.Icon = ikon;
        }

        public static bool LogoDoldur(Graphics g, RectangleF alan, float yaricap)
        {
            Image resim = Logo();
            if (resim == null || alan.Width <= 0f || alan.Height <= 0f) return false;

            GraphicsState eski = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath yol = YuvarlakYol(alan, yaricap))
                using (System.Drawing.Imaging.ImageAttributes nitelik = new System.Drawing.Imaging.ImageAttributes())
                {
                    g.SetClip(yol, CombineMode.Intersect);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    nitelik.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(resim, Rectangle.Round(alan), 0, 0, resim.Width, resim.Height, GraphicsUnit.Pixel, nitelik);
                }
            }
            finally
            {
                g.Restore(eski);
            }
            return true;
        }

        public static string Para(decimal tutar)
        {
            return tutar.ToString("N2", Kultur) + " ₺";
        }

        public static string ParaSade(decimal tutar)
        {
            return tutar.ToString("N2", Kultur);
        }

        public static string Tarih(DateTime tarih)
        {
            return tarih.ToString("dd.MM.yyyy HH:mm", Kultur);
        }

        public static string KisaTarih(DateTime tarih)
        {
            return tarih.ToString("dd MMM", Kultur);
        }

        public static decimal Ondalik(object deger)
        {
            if (deger == null || deger == DBNull.Value) return 0m;
            return Convert.ToDecimal(deger, Kultur);
        }

        public static int TamSayi(object deger)
        {
            if (deger == null || deger == DBNull.Value) return 0;
            return Convert.ToInt32(deger, Kultur);
        }

        public static string MetinAl(object deger)
        {
            if (deger == null || deger == DBNull.Value) return string.Empty;
            return Convert.ToString(deger, Kultur);
        }

        public static GraphicsPath YuvarlakYol(RectangleF alan, float yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            float cap = Math.Min(yaricap * 2f, Math.Min(alan.Width, alan.Height));
            if (cap <= 0f)
            {
                yol.AddRectangle(alan);
                return yol;
            }
            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static void YuvarlakDoldur(Graphics g, RectangleF alan, float yaricap, Color renk)
        {
            using (GraphicsPath yol = YuvarlakYol(alan, yaricap))
            using (SolidBrush firca = new SolidBrush(renk))
            {
                g.FillPath(firca, yol);
            }
        }

        public static void YuvarlakCiz(Graphics g, RectangleF alan, float yaricap, Color renk, float kalinlik = 1f)
        {
            using (GraphicsPath yol = YuvarlakYol(alan, yaricap))
            using (Pen kalem = new Pen(renk, kalinlik))
            {
                g.DrawPath(kalem, yol);
            }
        }

        public static Color Karistir(Color renk, Color zemin, int yuzde)
        {
            int r = zemin.R + (renk.R - zemin.R) * yuzde / 100;
            int g = zemin.G + (renk.G - zemin.G) * yuzde / 100;
            int b = zemin.B + (renk.B - zemin.B) * yuzde / 100;
            return Color.FromArgb(r, g, b);
        }

        public static void DurumRenkleri(string durum, out Color arka, out Color yazi)
        {
            switch (durum)
            {
                case "Açık":
                    arka = MaviAcik; yazi = MaviKoyu; return;
                case "Ödendi":
                    arka = YesilAcik; yazi = YesilKoyu; return;
                case "İptal":
                    arka = KirmiziAcik; yazi = KirmiziKoyu; return;
                case "Nakit":
                    arka = YesilAcik; yazi = YesilKoyu; return;
                case "Kart":
                    arka = MaviAcik; yazi = MaviKoyu; return;
                case "Boş":
                    arka = YesilAcik; yazi = YesilKoyu; return;
                case "Dolu":
                    arka = TuruncuAcik; yazi = TuruncuKoyu; return;
                case "Fiyat Değişti":
                    arka = AmberAcik; yazi = Color.FromArgb(180, 83, 9); return;
                case "Silindi":
                    arka = KirmiziAcik; yazi = KirmiziKoyu; return;
                default:
                    arka = Color.FromArgb(226, 232, 240); yazi = Color.FromArgb(71, 85, 105); return;
            }
        }

        public static void GridHazirla(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = KartArka;
            grid.GridColor = KenarCizgi;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 44;
            grid.ScrollBars = ScrollBars.Vertical;
            grid.StandardTab = true;

            DataGridViewCellStyle baslik = new DataGridViewCellStyle();
            baslik.BackColor = Color.FromArgb(248, 250, 252);
            baslik.ForeColor = MetinIkincil;
            baslik.Font = FontKucukKalin;
            baslik.Alignment = DataGridViewContentAlignment.MiddleLeft;
            baslik.Padding = new Padding(8, 0, 4, 0);
            baslik.SelectionBackColor = Color.FromArgb(248, 250, 252);
            baslik.SelectionForeColor = MetinIkincil;
            baslik.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersDefaultCellStyle = baslik;

            DataGridViewCellStyle hucre = new DataGridViewCellStyle();
            hucre.BackColor = KartArka;
            hucre.ForeColor = Metin;
            hucre.Font = FontNormal;
            hucre.SelectionBackColor = Secim;
            hucre.SelectionForeColor = Metin;
            hucre.Padding = new Padding(8, 0, 8, 0);
            hucre.NullValue = "-";
            hucre.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = hucre;

            DataGridViewCellStyle alternatif = new DataGridViewCellStyle();
            alternatif.BackColor = SatirArka;
            grid.AlternatingRowsDefaultCellStyle = alternatif;

            grid.DataBindingComplete += delegate(object gonderici, DataGridViewBindingCompleteEventArgs olay)
            {
                if (grid.Columns.Count == 0) return;
                if (grid.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.Fill) return;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            };

            grid.DataError += delegate(object gonderici, DataGridViewDataErrorEventArgs olay)
            {
                olay.ThrowException = false;
            };
        }

        public static DataGridViewTextBoxColumn Kolon(string veriAlani, string baslik, float dolgu, DataGridViewContentAlignment hiza = DataGridViewContentAlignment.MiddleLeft, string bicim = null)
        {
            DataGridViewTextBoxColumn kolon = new DataGridViewTextBoxColumn();
            kolon.Name = "kol_" + veriAlani;
            kolon.DataPropertyName = veriAlani;
            kolon.HeaderText = baslik;
            kolon.FillWeight = dolgu;
            kolon.SortMode = DataGridViewColumnSortMode.NotSortable;
            kolon.DefaultCellStyle.Alignment = hiza;
            kolon.DefaultCellStyle.FormatProvider = Kultur;
            if (!string.IsNullOrEmpty(bicim)) kolon.DefaultCellStyle.Format = bicim;
            return kolon;
        }

        public static void DurumPiliCiz(DataGridViewCellPaintingEventArgs e, string durum)
        {
            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);
            if (e.RowIndex >= 0 && !string.IsNullOrEmpty(durum))
            {
                Color arka, yazi;
                DurumRenkleri(durum, out arka, out yazi);
                Graphics g = e.Graphics;
                SmoothingMode eski = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Size boyut = TextRenderer.MeasureText(durum, FontPil, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                int gen = Math.Min(e.CellBounds.Width - 16, Math.Max(60, boyut.Width + 22));
                Rectangle r = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 24) / 2, gen, 24);
                YuvarlakDoldur(g, new RectangleF(r.X, r.Y, r.Width, r.Height), 12f, arka);
                TextRenderer.DrawText(g, durum, FontPil, r, yazi, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                g.SmoothingMode = eski;
            }
            e.Handled = true;
        }

        public static TemaButon Buton(string metin, ButonTuru tur = ButonTuru.Ikincil, IkonTipi? ikon = null, int genislik = 120, int yukseklik = 38)
        {
            TemaButon buton = new TemaButon();
            buton.Text = metin;
            buton.Tur = tur;
            buton.Ikon = ikon;
            buton.Size = new Size(genislik, yukseklik);
            return buton;
        }

        public static Label Etiket(string metin, Font yazi, Color renk, int x, int y)
        {
            Label etiket = new Label();
            etiket.Text = metin;
            etiket.Font = yazi;
            etiket.ForeColor = renk;
            etiket.AutoSize = true;
            etiket.Location = new Point(x, y);
            etiket.BackColor = Color.Transparent;
            return etiket;
        }

        public static TextBox Girdi(string ad, int genislik = 160, int yukseklik = 32)
        {
            TextBox kutu = new TextBox();
            kutu.Name = ad;
            kutu.Font = FontGiris;
            kutu.BorderStyle = BorderStyle.FixedSingle;
            kutu.Size = new Size(genislik, yukseklik);
            kutu.AutoSize = false;
            return kutu;
        }

        public static Label BaslikSatiri(string metin, int x = 20, int y = 16)
        {
            return Etiket(metin, FontKartBaslik, Metin, x, y);
        }

        public static void IkonCiz(Graphics g, Rectangle alan, IkonTipi tip, Color renk)
        {
            float b = Math.Min(alan.Width, alan.Height);
            float x = alan.X + (alan.Width - b) / 2f;
            float y = alan.Y + (alan.Height - b) / 2f;
            float u = b / 16f;
            SmoothingMode eski = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen kalem = new Pen(renk, Math.Max(1.5f, b / 10f)))
            {
                kalem.StartCap = LineCap.Round;
                kalem.EndCap = LineCap.Round;
                kalem.LineJoin = LineJoin.Round;
                switch (tip)
                {
                    case IkonTipi.Panel:
                        YuvarlakCiz(g, new RectangleF(x + 2f * u, y + 2f * u, 5f * u, 5f * u), 1.2f * u, renk, kalem.Width);
                        YuvarlakCiz(g, new RectangleF(x + 9f * u, y + 2f * u, 5f * u, 5f * u), 1.2f * u, renk, kalem.Width);
                        YuvarlakCiz(g, new RectangleF(x + 2f * u, y + 9f * u, 5f * u, 5f * u), 1.2f * u, renk, kalem.Width);
                        YuvarlakCiz(g, new RectangleF(x + 9f * u, y + 9f * u, 5f * u, 5f * u), 1.2f * u, renk, kalem.Width);
                        break;

                    case IkonTipi.Masa:
                        YuvarlakCiz(g, new RectangleF(x + 2f * u, y + 5.5f * u, 12f * u, 4f * u), 1.2f * u, renk, kalem.Width);
                        g.DrawLine(kalem, x + 4f * u, y + 9.5f * u, x + 4f * u, y + 14f * u);
                        g.DrawLine(kalem, x + 12f * u, y + 9.5f * u, x + 12f * u, y + 14f * u);
                        g.DrawLine(kalem, x + 5.2f * u, y + 2.5f * u, x + 5.2f * u, y + 4.3f * u);
                        g.DrawLine(kalem, x + 10.8f * u, y + 2.5f * u, x + 10.8f * u, y + 4.3f * u);
                        break;

                    case IkonTipi.Siparis:
                    case IkonTipi.Fis:
                        if (tip == IkonTipi.Fis)
                        {
                            PointF[] noktalar = new PointF[]
                            {
                                new PointF(x + 3.5f * u, y + 2f * u),
                                new PointF(x + 12.5f * u, y + 2f * u),
                                new PointF(x + 12.5f * u, y + 14f * u),
                                new PointF(x + 10.25f * u, y + 12.4f * u),
                                new PointF(x + 8f * u, y + 14f * u),
                                new PointF(x + 5.75f * u, y + 12.4f * u),
                                new PointF(x + 3.5f * u, y + 14f * u)
                            };
                            g.DrawPolygon(kalem, noktalar);
                            g.DrawLine(kalem, x + 6f * u, y + 6f * u, x + 10f * u, y + 6f * u);
                            g.DrawLine(kalem, x + 6f * u, y + 8.8f * u, x + 10f * u, y + 8.8f * u);
                        }
                        else
                        {
                            YuvarlakCiz(g, new RectangleF(x + 3f * u, y + 1.8f * u, 10f * u, 12.6f * u), 1.5f * u, renk, kalem.Width);
                            g.DrawLine(kalem, x + 5.6f * u, y + 5.4f * u, x + 10.4f * u, y + 5.4f * u);
                            g.DrawLine(kalem, x + 5.6f * u, y + 8.3f * u, x + 10.4f * u, y + 8.3f * u);
                            g.DrawLine(kalem, x + 5.6f * u, y + 11.2f * u, x + 8.4f * u, y + 11.2f * u);
                        }
                        break;

                    case IkonTipi.Odeme:
                        YuvarlakCiz(g, new RectangleF(x + 1.5f * u, y + 3.5f * u, 13f * u, 9f * u), 1.6f * u, renk, kalem.Width);
                        g.DrawLine(kalem, x + 1.5f * u, y + 6.6f * u, x + 14.5f * u, y + 6.6f * u);
                        g.DrawLine(kalem, x + 4f * u, y + 10f * u, x + 7f * u, y + 10f * u);
                        break;

                    case IkonTipi.Rapor:
                        using (SolidBrush firca = new SolidBrush(renk))
                        {
                            g.FillRectangle(firca, x + 3.2f * u, y + 8.5f * u, 2.6f * u, 5.2f * u);
                            g.FillRectangle(firca, x + 6.7f * u, y + 5.3f * u, 2.6f * u, 8.4f * u);
                            g.FillRectangle(firca, x + 10.2f * u, y + 2.2f * u, 2.6f * u, 11.5f * u);
                        }
                        g.DrawLine(kalem, x + 2f * u, y + 14.1f * u, x + 14f * u, y + 14.1f * u);
                        break;

                    case IkonTipi.Urun:
                        g.DrawPolygon(kalem, new PointF[]
                        {
                            new PointF(x + 2f * u, y + 5.5f * u),
                            new PointF(x + 5f * u, y + 2.2f * u),
                            new PointF(x + 11f * u, y + 2.2f * u),
                            new PointF(x + 14f * u, y + 5.5f * u),
                            new PointF(x + 14f * u, y + 14f * u),
                            new PointF(x + 2f * u, y + 14f * u)
                        });
                        g.DrawLine(kalem, x + 2f * u, y + 5.5f * u, x + 14f * u, y + 5.5f * u);
                        g.DrawLine(kalem, x + 8f * u, y + 5.5f * u, x + 8f * u, y + 14f * u);
                        break;

                    case IkonTipi.Kategori:
                        g.DrawPolygon(kalem, new PointF[]
                        {
                            new PointF(x + 8f * u, y + 2f * u),
                            new PointF(x + 14f * u, y + 5.4f * u),
                            new PointF(x + 8f * u, y + 8.8f * u),
                            new PointF(x + 2f * u, y + 5.4f * u)
                        });
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 2.5f * u, y + 9f * u),
                            new PointF(x + 8f * u, y + 12.3f * u),
                            new PointF(x + 13.5f * u, y + 9f * u)
                        });
                        break;

                    case IkonTipi.Musteri:
                    case IkonTipi.Kisi:
                        using (SolidBrush firca = new SolidBrush(renk))
                        {
                            g.FillEllipse(firca, x + 5.3f * u, y + 2.2f * u, 5.4f * u, 5.4f * u);
                        }
                        g.DrawArc(kalem, x + 2.2f * u, y + 8.8f * u, 11.6f * u, 11f * u, 195, 150);
                        break;

                    case IkonTipi.Calisan:
                        using (SolidBrush firca = new SolidBrush(renk))
                        {
                            g.FillEllipse(firca, x + 2.8f * u, y + 3.2f * u, 4f * u, 4f * u);
                            g.FillEllipse(firca, x + 9.2f * u, y + 3.2f * u, 4f * u, 4f * u);
                        }
                        g.DrawArc(kalem, x + 0.8f * u, y + 8.5f * u, 8.6f * u, 8f * u, 195, 150);
                        g.DrawArc(kalem, x + 6.6f * u, y + 8.5f * u, 8.6f * u, 8f * u, 195, 150);
                        break;

                    case IkonTipi.Ekle:
                        g.DrawLine(kalem, x + 8f * u, y + 3f * u, x + 8f * u, y + 13f * u);
                        g.DrawLine(kalem, x + 3f * u, y + 8f * u, x + 13f * u, y + 8f * u);
                        break;

                    case IkonTipi.Duzenle:
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 2.8f * u, y + 13.2f * u),
                            new PointF(x + 3.4f * u, y + 10.2f * u),
                            new PointF(x + 10.8f * u, y + 2.8f * u),
                            new PointF(x + 13.2f * u, y + 5.2f * u),
                            new PointF(x + 5.8f * u, y + 12.6f * u),
                            new PointF(x + 2.8f * u, y + 13.2f * u)
                        });
                        g.DrawLine(kalem, x + 9.3f * u, y + 4.3f * u, x + 11.7f * u, y + 6.7f * u);
                        break;

                    case IkonTipi.Sil:
                        g.DrawLine(kalem, x + 3f * u, y + 4.4f * u, x + 13f * u, y + 4.4f * u);
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 6f * u, y + 4.4f * u),
                            new PointF(x + 6f * u, y + 2.3f * u),
                            new PointF(x + 10f * u, y + 2.3f * u),
                            new PointF(x + 10f * u, y + 4.4f * u)
                        });
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 4.4f * u, y + 4.4f * u),
                            new PointF(x + 5.2f * u, y + 13.8f * u),
                            new PointF(x + 10.8f * u, y + 13.8f * u),
                            new PointF(x + 11.6f * u, y + 4.4f * u)
                        });
                        g.DrawLine(kalem, x + 6.8f * u, y + 7f * u, x + 7f * u, y + 11.4f * u);
                        g.DrawLine(kalem, x + 9.2f * u, y + 7f * u, x + 9f * u, y + 11.4f * u);
                        break;

                    case IkonTipi.Yenile:
                        g.DrawArc(kalem, x + 2.8f * u, y + 2.8f * u, 10.4f * u, 10.4f * u, 200, 150);
                        g.DrawArc(kalem, x + 2.8f * u, y + 2.8f * u, 10.4f * u, 10.4f * u, 20, 150);
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 10.2f * u, y + 2.4f * u),
                            new PointF(x + 12.7f * u, y + 4.6f * u),
                            new PointF(x + 9.8f * u, y + 6.2f * u)
                        });
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 5.8f * u, y + 13.6f * u),
                            new PointF(x + 3.3f * u, y + 11.4f * u),
                            new PointF(x + 6.2f * u, y + 9.8f * u)
                        });
                        break;

                    case IkonTipi.Ara:
                        g.DrawEllipse(kalem, x + 2.5f * u, y + 2.5f * u, 8f * u, 8f * u);
                        g.DrawLine(kalem, x + 9.6f * u, y + 9.6f * u, x + 13.6f * u, y + 13.6f * u);
                        break;

                    case IkonTipi.Para:
                        g.DrawEllipse(kalem, x + 1.8f * u, y + 1.8f * u, 12.4f * u, 12.4f * u);
                        using (Font paraFont = new Font("Segoe UI", b * 0.46f, FontStyle.Bold, GraphicsUnit.Pixel))
                        {
                            TextRenderer.DrawText(g, "₺", paraFont, new Rectangle((int)x, (int)(y - 0.4f * u), (int)b, (int)b), renk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                        }
                        break;

                    case IkonTipi.Uyari:
                        g.DrawPolygon(kalem, new PointF[]
                        {
                            new PointF(x + 8f * u, y + 2f * u),
                            new PointF(x + 14.4f * u, y + 13.4f * u),
                            new PointF(x + 1.6f * u, y + 13.4f * u)
                        });
                        g.DrawLine(kalem, x + 8f * u, y + 6.2f * u, x + 8f * u, y + 9.8f * u);
                        using (SolidBrush firca = new SolidBrush(renk))
                        {
                            g.FillEllipse(firca, x + 7.15f * u, y + 10.6f * u, 1.7f * u, 1.7f * u);
                        }
                        break;

                    case IkonTipi.Onay:
                        g.DrawEllipse(kalem, x + 2.2f * u, y + 2.2f * u, 11.6f * u, 11.6f * u);
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 5f * u, y + 8.2f * u),
                            new PointF(x + 7.2f * u, y + 10.4f * u),
                            new PointF(x + 11f * u, y + 5.8f * u)
                        });
                        break;

                    case IkonTipi.Kapat:
                        g.DrawLine(kalem, x + 4f * u, y + 4f * u, x + 12f * u, y + 12f * u);
                        g.DrawLine(kalem, x + 12f * u, y + 4f * u, x + 4f * u, y + 12f * u);
                        break;

                    case IkonTipi.Yazdir:
                        YuvarlakCiz(g, new RectangleF(x + 4.8f * u, y + 2f * u, 6.4f * u, 4f * u), 0.8f * u, renk, kalem.Width);
                        YuvarlakCiz(g, new RectangleF(x + 2f * u, y + 6f * u, 12f * u, 5.4f * u), 1.4f * u, renk, kalem.Width);
                        YuvarlakCiz(g, new RectangleF(x + 4.8f * u, y + 9.6f * u, 6.4f * u, 4.4f * u), 0.8f * u, renk, kalem.Width);
                        using (SolidBrush firca = new SolidBrush(renk))
                        {
                            g.FillEllipse(firca, x + 11.1f * u, y + 7.3f * u, 1.3f * u, 1.3f * u);
                        }
                        break;

                    case IkonTipi.Takvim:
                        YuvarlakCiz(g, new RectangleF(x + 2.2f * u, y + 3.4f * u, 11.6f * u, 10.4f * u), 1.4f * u, renk, kalem.Width);
                        g.DrawLine(kalem, x + 2.2f * u, y + 6.6f * u, x + 13.8f * u, y + 6.6f * u);
                        g.DrawLine(kalem, x + 5.4f * u, y + 1.8f * u, x + 5.4f * u, y + 4.6f * u);
                        g.DrawLine(kalem, x + 10.6f * u, y + 1.8f * u, x + 10.6f * u, y + 4.6f * u);
                        break;

                    case IkonTipi.Saat:
                        g.DrawEllipse(kalem, x + 2.2f * u, y + 2.2f * u, 11.6f * u, 11.6f * u);
                        g.DrawLine(kalem, x + 8f * u, y + 4.8f * u, x + 8f * u, y + 8.2f * u);
                        g.DrawLine(kalem, x + 8f * u, y + 8.2f * u, x + 10.6f * u, y + 9.8f * u);
                        break;

                    case IkonTipi.SagOk:
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 6f * u, y + 3.2f * u),
                            new PointF(x + 10.8f * u, y + 8f * u),
                            new PointF(x + 6f * u, y + 12.8f * u)
                        });
                        break;

                    case IkonTipi.SolOk:
                        g.DrawLines(kalem, new PointF[]
                        {
                            new PointF(x + 10f * u, y + 3.2f * u),
                            new PointF(x + 5.2f * u, y + 8f * u),
                            new PointF(x + 10f * u, y + 12.8f * u)
                        });
                        break;
                }
            }
            g.SmoothingMode = eski;
        }
    }
}
