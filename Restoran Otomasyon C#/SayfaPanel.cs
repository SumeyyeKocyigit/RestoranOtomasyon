using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class SayfaPanel : SayfaBase
    {
        private const int KritikStokEsigi = 25;

        private readonly KpiKarti kpiCiro = new KpiKarti();
        private readonly KpiKarti kpiSiparis = new KpiKarti();
        private readonly KpiKarti kpiDoluluk = new KpiKarti();
        private readonly KpiKarti kpiStok = new KpiKarti();
        private readonly GrafikCubuk grafikCiro = new GrafikCubuk();
        private readonly GrafikHalka grafikOdeme = new GrafikHalka();
        private readonly DataGridView gridSonSiparisler = new DataGridView();
        private readonly FlowLayoutPanel pnlKritik = new FlowLayoutPanel();

        public SayfaPanel(IAnaKabuk kabuk) : base(kabuk)
        {
            Kurulum();
        }

        private void Kurulum()
        {
            TableLayoutPanel kok = new TableLayoutPanel();
            kok.Dock = DockStyle.Fill;
            kok.ColumnCount = 1;
            kok.RowCount = 3;
            kok.BackColor = Tema.ArkaPlan;
            kok.Margin = new Padding(0);
            kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
            kok.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            kok.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));

            TableLayoutPanel kpiSatir = new TableLayoutPanel();
            kpiSatir.Dock = DockStyle.Fill;
            kpiSatir.ColumnCount = 4;
            kpiSatir.RowCount = 1;
            kpiSatir.Margin = new Padding(0);
            kpiSatir.BackColor = Tema.ArkaPlan;
            for (int i = 0; i < 4; i++) kpiSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            KpiKarti[] kartlar = new KpiKarti[] { kpiCiro, kpiSiparis, kpiDoluluk, kpiStok };
            for (int i = 0; i < kartlar.Length; i++)
            {
                kartlar[i].Dock = DockStyle.Fill;
                kartlar[i].Margin = new Padding(i == 0 ? 0 : 7, 0, i == 3 ? 0 : 7, 14);
                kartlar[i].Name = "kpi" + i;
                kpiSatir.Controls.Add(kartlar[i], i, 0);
            }

            TableLayoutPanel ortaSatir = new TableLayoutPanel();
            ortaSatir.Dock = DockStyle.Fill;
            ortaSatir.ColumnCount = 2;
            ortaSatir.RowCount = 1;
            ortaSatir.Margin = new Padding(0);
            ortaSatir.BackColor = Tema.ArkaPlan;
            ortaSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            ortaSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            TemaKart ciroKart = new TemaKart();
            ciroKart.Dock = DockStyle.Fill;
            ciroKart.Margin = new Padding(0, 0, 7, 14);
            ciroKart.Padding = new Padding(8, 50, 8, 8);
            grafikCiro.Dock = DockStyle.Fill;
            grafikCiro.Name = "grafikCiro";
            ciroKart.Controls.Add(grafikCiro);
            ciroKart.Controls.Add(Tema.Etiket("Son 30 gün · günlük tahsilat (₺)", Tema.FontKucuk, Tema.MetinIkincil, 20, 34));
            ciroKart.Controls.Add(Tema.BaslikSatiri("Son 30 Gün Ciro", 20, 14));

            TemaKart odemeKart = new TemaKart();
            odemeKart.Dock = DockStyle.Fill;
            odemeKart.Margin = new Padding(7, 0, 0, 14);
            odemeKart.Padding = new Padding(8, 50, 8, 8);
            grafikOdeme.Dock = DockStyle.Fill;
            grafikOdeme.Name = "grafikOdeme";
            odemeKart.Controls.Add(grafikOdeme);
            odemeKart.Controls.Add(Tema.Etiket("Son 30 gün · Nakit / Kart dağılımı", Tema.FontKucuk, Tema.MetinIkincil, 20, 34));
            odemeKart.Controls.Add(Tema.BaslikSatiri("Ödeme Dağılımı", 20, 14));

            ortaSatir.Controls.Add(ciroKart, 0, 0);
            ortaSatir.Controls.Add(odemeKart, 1, 0);

            TableLayoutPanel altSatir = new TableLayoutPanel();
            altSatir.Dock = DockStyle.Fill;
            altSatir.ColumnCount = 2;
            altSatir.RowCount = 1;
            altSatir.Margin = new Padding(0);
            altSatir.BackColor = Tema.ArkaPlan;
            altSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            altSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));

            TemaKart sonKart = new TemaKart();
            sonKart.Dock = DockStyle.Fill;
            sonKart.Margin = new Padding(0, 0, 7, 0);
            sonKart.Padding = new Padding(10, 50, 10, 10);
            Tema.GridHazirla(gridSonSiparisler);
            gridSonSiparisler.Name = "gridSonSiparisler";
            gridSonSiparisler.Dock = DockStyle.Fill;
            gridSonSiparisler.RowTemplate.Height = 40;
            gridSonSiparisler.ColumnHeadersHeight = 38;
            gridSonSiparisler.Columns.Add(Tema.Kolon("SiparisID", "No", 34F, DataGridViewContentAlignment.MiddleCenter));
            gridSonSiparisler.Columns.Add(Tema.Kolon("Tarih", "Tarih", 92F, DataGridViewContentAlignment.MiddleLeft, "dd.MM.yyyy HH:mm"));
            gridSonSiparisler.Columns.Add(Tema.Kolon("MasaNo", "Masa", 46F));
            gridSonSiparisler.Columns.Add(Tema.Kolon("MusteriAdSoyad", "Müşteri", 95F));
            gridSonSiparisler.Columns.Add(Tema.Kolon("CalisanAdSoyad", "Garson", 95F));
            gridSonSiparisler.Columns.Add(Tema.Kolon("ToplamTutar", "Tutar (₺)", 62F, DataGridViewContentAlignment.MiddleRight, "N2"));
            gridSonSiparisler.Columns.Add(Tema.Kolon("Durum", "Durum", 56F, DataGridViewContentAlignment.MiddleLeft));
            gridSonSiparisler.CellFormatting += GridSonSiparisler_CellFormatting;
            gridSonSiparisler.CellPainting += GridSonSiparisler_CellPainting;
            gridSonSiparisler.CellDoubleClick += GridSonSiparisler_CellDoubleClick;
            sonKart.Controls.Add(gridSonSiparisler);
            sonKart.Controls.Add(Tema.Etiket("Son teslim edilen ve açık siparişler · çift tıklayarak Siparişler ekranında açın", Tema.FontKucuk, Tema.MetinIkincil, 20, 34));
            sonKart.Controls.Add(Tema.BaslikSatiri("Son Siparişler", 20, 14));

            TemaKart kritikKart = new TemaKart();
            kritikKart.Dock = DockStyle.Fill;
            kritikKart.Margin = new Padding(7, 0, 0, 0);
            kritikKart.Padding = new Padding(0, 50, 0, 8);
            pnlKritik.Name = "pnlKritik";
            pnlKritik.Dock = DockStyle.Fill;
            pnlKritik.FlowDirection = FlowDirection.TopDown;
            pnlKritik.WrapContents = false;
            pnlKritik.AutoScroll = true;
            pnlKritik.BackColor = Color.White;
            pnlKritik.Padding = new Padding(14, 2, 8, 4);
            pnlKritik.Resize += PnlKritik_Resize;
            kritikKart.Controls.Add(pnlKritik);
            kritikKart.Controls.Add(Tema.Etiket("Stok seviyesi " + KritikStokEsigi + " ve altındaki ürünler", Tema.FontKucuk, Tema.MetinIkincil, 20, 34));
            kritikKart.Controls.Add(Tema.BaslikSatiri("Kritik Stok", 20, 14));

            altSatir.Controls.Add(sonKart, 0, 0);
            altSatir.Controls.Add(kritikKart, 1, 0);

            kok.Controls.Add(kpiSatir, 0, 0);
            kok.Controls.Add(ortaSatir, 0, 1);
            kok.Controls.Add(altSatir, 0, 2);
            Controls.Add(kok);
        }

        private void PnlKritik_Resize(object sender, EventArgs e)
        {
            KritikGenislikAyarla();
        }

        private void KritikGenislikAyarla()
        {
            int genislik = Math.Max(120, pnlKritik.ClientSize.Width - 32);
            foreach (Control kontrol in pnlKritik.Controls)
            {
                kontrol.Width = genislik;
            }
        }

        public override void Yenile()
        {
            try
            {
                DataTable masalar = Veri.Tablo("sp_MasaRead");
                DataTable siparisler = Veri.Tablo("sp_SiparisRead");
                DataTable odemeler = Veri.Tablo("sp_OdemeRead");
                DataTable urunler = Veri.Tablo("sp_UrunRead");

                DateTime bugun = DateTime.Today;
                DateTime baslangic = bugun.AddDays(-29);

                decimal toplamCiro = 0m;
                decimal bugunCiro = 0m;
                decimal son30Nakit = 0m;
                decimal son30Kart = 0m;
                Dictionary<DateTime, decimal> gunluk = new Dictionary<DateTime, decimal>();

                foreach (DataRow satir in odemeler.Rows)
                {
                    decimal tutar = Tema.Ondalik(satir["Tutar"]);
                    DateTime tarih = Convert.ToDateTime(satir["OdemeTarihi"]);
                    string tur = Tema.MetinAl(satir["OdemeTuru"]);
                    toplamCiro += tutar;
                    if (tarih.Date == bugun) bugunCiro += tutar;
                    if (tarih.Date >= baslangic && tarih.Date <= bugun)
                    {
                        decimal mevcut = gunluk.ContainsKey(tarih.Date) ? gunluk[tarih.Date] : 0m;
                        gunluk[tarih.Date] = mevcut + tutar;
                        if (tur == "Nakit") son30Nakit += tutar;
                        else if (tur == "Kart") son30Kart += tutar;
                    }
                }

                List<KeyValuePair<DateTime, decimal>> gunListesi = new List<KeyValuePair<DateTime, decimal>>();
                for (int i = 29; i >= 0; i--)
                {
                    DateTime gun = bugun.AddDays(-i);
                    decimal deger = gunluk.ContainsKey(gun) ? gunluk[gun] : 0m;
                    gunListesi.Add(new KeyValuePair<DateTime, decimal>(gun, deger));
                }
                grafikCiro.Ayarla(gunListesi);
                grafikOdeme.Ayarla(son30Nakit, son30Kart);

                int toplamMasa = masalar.Rows.Count;
                int doluMasa = 0;
                foreach (DataRow satir in masalar.Rows)
                {
                    if (Tema.MetinAl(satir["Durum"]) == "Dolu") doluMasa++;
                }

                int toplamSiparis = siparisler.Rows.Count;
                int acikSiparis = 0;
                int bugunkuSiparis = 0;
                decimal acikTutar = 0m;
                foreach (DataRow satir in siparisler.Rows)
                {
                    string durum = Tema.MetinAl(satir["Durum"]);
                    if (durum == "Açık")
                    {
                        acikSiparis++;
                        acikTutar += Tema.Ondalik(satir["ToplamTutar"]);
                    }
                    if (Convert.ToDateTime(satir["Tarih"]).Date == bugun) bugunkuSiparis++;
                }

                int kritikAdet = 0;
                List<KeyValuePair<DataRow, int>> kritikler = new List<KeyValuePair<DataRow, int>>();
                foreach (DataRow satir in urunler.Rows)
                {
                    int stok = Convert.ToInt32(satir["Stok"]);
                    if (stok <= KritikStokEsigi)
                    {
                        kritikAdet++;
                        kritikler.Add(new KeyValuePair<DataRow, int>(satir, stok));
                    }
                }
                kritikler.Sort(delegate(KeyValuePair<DataRow, int> a, KeyValuePair<DataRow, int> b)
                {
                    int karsilastir = a.Value.CompareTo(b.Value);
                    if (karsilastir != 0) return karsilastir;
                    return string.Compare(Tema.MetinAl(a.Key["UrunAdi"]), Tema.MetinAl(b.Key["UrunAdi"]), StringComparison.CurrentCulture);
                });

                kpiCiro.Ayarla("Toplam Ciro", Tema.Para(toplamCiro), "Bugün: " + Tema.Para(bugunCiro), IkonTipi.Para, Tema.Amber);
                kpiSiparis.Ayarla("Siparişler", toplamSiparis + " adet", "Bugün: " + bugunkuSiparis + "  ·  Açık: " + acikSiparis + " (" + Tema.Para(acikTutar) + ")", IkonTipi.Siparis, Tema.Mavi);
                int doluluk = toplamMasa > 0 ? (int)Math.Round(doluMasa * 100.0 / toplamMasa) : 0;
                kpiDoluluk.Ayarla("Dolu Masalar", doluMasa + " / " + toplamMasa, "Doluluk oranı: %" + doluluk, IkonTipi.Masa, Tema.Turuncu);
                kpiStok.Ayarla("Kritik Stok", kritikAdet + " ürün", "Stok seviyesi " + KritikStokEsigi + " ve altı", IkonTipi.Uyari, kritikAdet > 0 ? Tema.Kirmizi : Tema.Yesil);

                DataView gorunum = siparisler.DefaultView;
                gorunum.Sort = "Tarih DESC, SiparisID DESC";
                DataTable sonTablo = siparisler.Clone();
                sonTablo.TableName = "SonSiparisler";
                int alinan = 0;
                foreach (DataRowView satirView in gorunum)
                {
                    if (alinan >= 6) break;
                    sonTablo.ImportRow(satirView.Row);
                    alinan++;
                }
                sonTablo.DefaultView.Sort = "SiparisID ASC";
                gridSonSiparisler.DataSource = sonTablo.DefaultView;

                KritikleriDoldur(kritikler);
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Gösterge paneli verileri yüklenemedi.", ex);
            }
        }

        private void KritikleriDoldur(List<KeyValuePair<DataRow, int>> kritikler)
        {
            pnlKritik.SuspendLayout();
            pnlKritik.Controls.Clear();
            if (kritikler.Count == 0)
            {
                Label bos = new Label();
                bos.Text = "Kritik stokta ürün bulunmuyor. Tüm ürünlerin stok seviyesi yeterli.";
                bos.Font = Tema.FontKucuk;
                bos.ForeColor = Tema.YesilKoyu;
                bos.BackColor = Tema.YesilAcik;
                bos.AutoSize = false;
                bos.Height = 42;
                bos.Width = Math.Max(120, pnlKritik.ClientSize.Width - 32);
                bos.Margin = new Padding(0, 6, 0, 0);
                bos.Padding = new Padding(10, 0, 10, 0);
                bos.TextAlign = ContentAlignment.MiddleLeft;
                pnlKritik.Controls.Add(bos);
            }
            else
            {
                foreach (KeyValuePair<DataRow, int> cift in kritikler)
                {
                    StokSatiri satir = new StokSatiri(Tema.MetinAl(cift.Key["UrunAdi"]), Tema.MetinAl(cift.Key["KategoriAdi"]), cift.Value);
                    satir.Width = Math.Max(120, pnlKritik.ClientSize.Width - 32);
                    pnlKritik.Controls.Add(satir);
                }
            }
            pnlKritik.ResumeLayout();
            KritikGenislikAyarla();
        }

        private void GridSonSiparisler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (gridSonSiparisler.Columns[e.ColumnIndex].Name == "kol_MasaNo" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = "Masa " + e.Value;
                e.FormattingApplied = true;
            }
        }

        private void GridSonSiparisler_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && gridSonSiparisler.Columns[e.ColumnIndex].Name == "kol_Durum")
            {
                Tema.DurumPiliCiz(e, Convert.ToString(e.Value));
            }
        }

        private void GridSonSiparisler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView satir = gridSonSiparisler.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (satir == null) return;
            int siparisID = Convert.ToInt32(satir["SiparisID"]);
            Kabuk.SiparisiGoster(siparisID);
        }
    }

    internal class StokSatiri : Control
    {
        private readonly string urunAdi;
        private readonly string kategoriAdi;
        private readonly int stok;

        public StokSatiri(string urunAdi, string kategoriAdi, int stok)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.urunAdi = urunAdi ?? string.Empty;
            this.kategoriAdi = kategoriAdi ?? string.Empty;
            this.stok = stok;
            Height = 54;
            Width = 200;
            Margin = new Padding(0, 0, 0, 2);
            BackColor = Color.White;
            AccessibleName = urunAdi + ", stok " + stok;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen kalem = new Pen(Tema.KenarCizgi))
            {
                g.DrawLine(kalem, 0, Height - 1, Width, Height - 1);
            }
            int metinGenislik = Math.Max(20, Width - 86);
            TextRenderer.DrawText(g, urunAdi, Tema.FontKalin, new Rectangle(4, 7, metinGenislik, 21), Tema.Metin, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, kategoriAdi, Tema.FontKucuk, new Rectangle(4, 28, metinGenislik, 18), Tema.MetinIkincil, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            Color arka = stok <= 10 ? Tema.KirmiziAcik : Tema.TuruncuAcik;
            Color yazi = stok <= 10 ? Tema.KirmiziKoyu : Tema.TuruncuKoyu;
            RectangleF pil = new RectangleF(Width - 70, 14, 62, 24);
            Tema.YuvarlakDoldur(g, pil, 12f, arka);
            TextRenderer.DrawText(g, stok + " adet", Tema.FontPil, Rectangle.Round(pil), yazi, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
