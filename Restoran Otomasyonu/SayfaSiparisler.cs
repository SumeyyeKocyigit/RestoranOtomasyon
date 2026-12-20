using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class SayfaSiparisler : SayfaBase
    {
        private readonly TemaButon btnTumu = new TemaButon();
        private readonly TemaButon btnAcik = new TemaButon();
        private readonly TemaButon btnOdendi = new TemaButon();
        private readonly TemaButon btnIptal = new TemaButon();
        private readonly AramaKutusu arama = new AramaKutusu("Masa, müşteri, garson veya no ara...");
        private readonly TemaButon btnYenile = new TemaButon();
        private readonly TemaButon btnYeni = new TemaButon();

        private readonly DataGridView gridSiparisler = new DataGridView();
        private readonly DataGridView gridDetay = new DataGridView();
        private readonly Panel pnlUstBilgi = new Panel();
        private readonly Panel pnlEkle = new Panel();
        private readonly Panel pnlToplam = new Panel();
        private readonly Panel pnlButonlar = new Panel();
        private readonly Label lblSiparisBaslik = new Label();
        private readonly Label lblBilgi1 = new Label();
        private readonly Label lblBilgi2 = new Label();
        private readonly DurumPili pillDurum = new DurumPili();
        private readonly Label lblUrunEtiket = new Label();
        private readonly Label lblAdetEtiket = new Label();
        private readonly ComboBox cboUrun = new ComboBox();
        private readonly NumericUpDown numAdet = new NumericUpDown();
        private readonly TemaButon btnEkle = new TemaButon();
        private readonly Label lblToplamEtiket = new Label();
        private readonly Label lblToplam = new Label();
        private readonly TemaButon btnAdetGuncelle = new TemaButon();
        private readonly TemaButon btnSatirSil = new TemaButon();
        private readonly TemaButon btnOdemeAl = new TemaButon();
        private readonly TemaButon btnFis = new TemaButon();
        private readonly TemaButon btnIptalEt = new TemaButon();
        private readonly TemaButon btnSil = new TemaButon();
        private readonly ToolTip ipucu = new ToolTip();

        private DataTable siparisTablosu;
        private DataView gorunum;
        private string filtre = "Tümü";
        private int? seciliSiparisID;
        private bool seciliAcik;
        private bool yukleniyor;

        public SayfaSiparisler(IAnaKabuk kabuk) : base(kabuk)
        {
            Kurulum();
        }

        private void Kurulum()
        {
            Panel pnlUst = new Panel();
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 54;
            pnlUst.BackColor = Tema.ArkaPlan;

            FlowLayoutPanel pnlSol = new FlowLayoutPanel();
            pnlSol.Dock = DockStyle.Left;
            pnlSol.AutoSize = true;
            pnlSol.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSol.WrapContents = false;
            pnlSol.FlowDirection = FlowDirection.LeftToRight;
            pnlSol.BackColor = Tema.ArkaPlan;
            pnlSol.Padding = new Padding(0);
            pnlSol.Margin = new Padding(0);

            ChipHazirla(btnTumu, "chipTumu", "Tümü", 100, 0);
            ChipHazirla(btnAcik, "chipAcik", "Açık", 92, 8);
            ChipHazirla(btnOdendi, "chipOdendi", "Ödendi", 106, 8);
            ChipHazirla(btnIptal, "chipIptal", "İptal", 92, 8);
            btnTumu.Click += delegate { FiltreSec("Tümü"); };
            btnAcik.Click += delegate { FiltreSec("Açık"); };
            btnOdendi.Click += delegate { FiltreSec("Ödendi"); };
            btnIptal.Click += delegate { FiltreSec("İptal"); };

            pnlSol.Controls.Add(btnTumu);
            pnlSol.Controls.Add(btnAcik);
            pnlSol.Controls.Add(btnOdendi);
            pnlSol.Controls.Add(btnIptal);

            arama.Name = "aramaSiparis";
            arama.Size = new Size(330, 34);
            arama.Margin = new Padding(6, 10, 0, 10);
            arama.MetinDegisti += delegate { FiltreyiUygula(); };
            pnlSol.Controls.Add(arama);

            FlowLayoutPanel pnlSag = new FlowLayoutPanel();
            pnlSag.Dock = DockStyle.Right;
            pnlSag.AutoSize = true;
            pnlSag.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSag.WrapContents = false;
            pnlSag.FlowDirection = FlowDirection.LeftToRight;
            pnlSag.BackColor = Tema.ArkaPlan;
            pnlSag.Padding = new Padding(0);
            pnlSag.Margin = new Padding(0);

            btnYenile.Name = "btnSiparisYenile";
            btnYenile.Text = "Yenile";
            btnYenile.Tur = ButonTuru.Ikincil;
            btnYenile.Ikon = IkonTipi.Yenile;
            btnYenile.Size = new Size(96, 38);
            btnYenile.Margin = new Padding(0, 8, 8, 8);
            btnYenile.Click += delegate { Yenile(); };

            btnYeni.Name = "btnYeniSiparis";
            btnYeni.Text = "Yeni Sipariş";
            btnYeni.Tur = ButonTuru.Birincil;
            btnYeni.Ikon = IkonTipi.Ekle;
            btnYeni.Size = new Size(146, 38);
            btnYeni.Margin = new Padding(0, 8, 0, 8);
            btnYeni.Click += delegate { YeniSiparisAc(null); };

            pnlSag.Controls.Add(btnYenile);
            pnlSag.Controls.Add(btnYeni);

            pnlUst.Controls.Add(pnlSol);
            pnlUst.Controls.Add(pnlSag);

            TableLayoutPanel tblAna = new TableLayoutPanel();
            tblAna.Dock = DockStyle.Fill;
            tblAna.ColumnCount = 2;
            tblAna.RowCount = 1;
            tblAna.Margin = new Padding(0);
            tblAna.Padding = new Padding(0);
            tblAna.BackColor = Tema.ArkaPlan;
            tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TemaKart kartSol = new TemaKart();
            kartSol.Dock = DockStyle.Fill;
            kartSol.Margin = new Padding(0, 0, 7, 0);
            kartSol.Padding = new Padding(8, 46, 8, 8);

            Tema.GridHazirla(gridSiparisler);
            gridSiparisler.Name = "gridSiparisler";
            gridSiparisler.Dock = DockStyle.Fill;
            gridSiparisler.RowTemplate.Height = 40;
            gridSiparisler.ColumnHeadersHeight = 40;
            gridSiparisler.Columns.Add(Tema.Kolon("SiparisID", "No", 36F, DataGridViewContentAlignment.MiddleCenter));
            gridSiparisler.Columns.Add(Tema.Kolon("Tarih", "Tarih", 89F, DataGridViewContentAlignment.MiddleLeft, "dd.MM.yy HH:mm"));
            gridSiparisler.Columns.Add(Tema.Kolon("MasaNo", "Masa", 57F));
            gridSiparisler.Columns.Add(Tema.Kolon("MusteriAdSoyad", "Müşteri", 94F));
            gridSiparisler.Columns.Add(Tema.Kolon("CalisanAdSoyad", "Garson", 94F));
            gridSiparisler.Columns.Add(Tema.Kolon("ToplamTutar", "Tutar (₺)", 61F, DataGridViewContentAlignment.MiddleRight, "N2"));
            gridSiparisler.Columns.Add(Tema.Kolon("Durum", "Durum", 64F, DataGridViewContentAlignment.MiddleLeft));
            gridSiparisler.CellFormatting += GridSiparisler_CellFormatting;
            gridSiparisler.CellPainting += GridSiparisler_CellPainting;
            gridSiparisler.SelectionChanged += GridSiparisler_SelectionChanged;

            kartSol.Controls.Add(gridSiparisler);
            kartSol.Controls.Add(Tema.BaslikSatiri("Sipariş Listesi", 18, 13));

            TemaKart kartSag = new TemaKart();
            kartSag.Dock = DockStyle.Fill;
            kartSag.Margin = new Padding(7, 0, 0, 0);
            kartSag.Padding = new Padding(0);

            UstBilgiHazirla();
            EklePaneliHazirla();
            ToplamHazirla();
            ButonlarHazirla();

            Tema.GridHazirla(gridDetay);
            gridDetay.Name = "gridDetay";
            gridDetay.Dock = DockStyle.Fill;
            gridDetay.RowTemplate.Height = 36;
            gridDetay.ColumnHeadersHeight = 36;
            gridDetay.Columns.Add(Tema.Kolon("UrunAdi", "Ürün", 56F));
            gridDetay.Columns.Add(Tema.Kolon("Adet", "Adet", 14F, DataGridViewContentAlignment.MiddleCenter));
            gridDetay.Columns.Add(Tema.Kolon("BirimFiyat", "Birim Fiyat", 28F, DataGridViewContentAlignment.MiddleRight, "N2"));
            gridDetay.Columns.Add(Tema.Kolon("SatirTutar", "Tutar", 30F, DataGridViewContentAlignment.MiddleRight, "N2"));
            gridDetay.SelectionChanged += delegate { DetayButonlariniGuncelle(); };

            kartSag.Controls.Add(gridDetay);
            kartSag.Controls.Add(pnlToplam);
            kartSag.Controls.Add(pnlButonlar);
            kartSag.Controls.Add(pnlEkle);
            kartSag.Controls.Add(pnlUstBilgi);

            tblAna.Controls.Add(kartSol, 0, 0);
            tblAna.Controls.Add(kartSag, 1, 0);

            Controls.Add(tblAna);
            Controls.Add(pnlUst);

            ipucu.SetToolTip(btnAdetGuncelle, "Seçili ürün satırının adedini günceller (stok farkı otomatik yansır).");
            ipucu.SetToolTip(btnSatirSil, "Seçili ürün satırını siparişten çıkarır, stoğu geri yükler.");
            ipucu.SetToolTip(btnOdemeAl, "Siparişin tamamı için nakit veya kart tahsilatı yapar.");
            ipucu.SetToolTip(btnFis, "Sevgiden Tatlar başlıklı fişi 80 mm termal rulo boyutunda önizler.");
            ipucu.SetToolTip(btnIptalEt, "Açık siparişi iptal eder; stokları geri yükler, masayı boşaltır.");
            ipucu.SetToolTip(btnSil, "Yalnızca açık siparişi tamamen siler.");
            ipucu.SetToolTip(btnEkle, "Seçili ürünü belirtilen adetle siparişe ekler.");

            ChipleriIsaretle();
            DetayTemizle();
        }

        private void ChipHazirla(TemaButon buton, string ad, string metin, int genislik, int solBosluk)
        {
            buton.Name = ad;
            buton.Text = metin;
            buton.Tur = ButonTuru.Ikincil;
            buton.Size = new Size(genislik, 34);
            buton.Margin = new Padding(solBosluk, 10, 0, 10);
            buton.Font = Tema.FontKucukKalin;
        }

        private void UstBilgiHazirla()
        {
            pnlUstBilgi.Dock = DockStyle.Top;
            pnlUstBilgi.Height = 96;
            pnlUstBilgi.BackColor = Color.White;
            pnlUstBilgi.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen kalem = new Pen(Tema.KenarCizgi))
                {
                    e.Graphics.DrawLine(kalem, 0, pnlUstBilgi.Height - 1, pnlUstBilgi.Width, pnlUstBilgi.Height - 1);
                }
            };
            pnlUstBilgi.Resize += delegate { UstBilgiYerlesim(); };

            lblSiparisBaslik.AutoSize = true;
            lblSiparisBaslik.Font = Tema.Yazi(15F, FontStyle.Bold);
            lblSiparisBaslik.ForeColor = Tema.Metin;
            lblSiparisBaslik.BackColor = Color.White;
            lblSiparisBaslik.Location = new Point(18, 11);
            lblSiparisBaslik.Text = "Sipariş Detayı";

            lblBilgi1.AutoSize = false;
            lblBilgi1.AutoEllipsis = true;
            lblBilgi1.Font = Tema.FontKucuk;
            lblBilgi1.ForeColor = Tema.MetinIkincil;
            lblBilgi1.BackColor = Color.White;
            lblBilgi1.Location = new Point(20, 47);
            lblBilgi1.Size = new Size(300, 19);
            lblBilgi1.Text = string.Empty;

            lblBilgi2.AutoSize = false;
            lblBilgi2.AutoEllipsis = true;
            lblBilgi2.Font = Tema.FontKucuk;
            lblBilgi2.ForeColor = Tema.MetinIkincil;
            lblBilgi2.BackColor = Color.White;
            lblBilgi2.Location = new Point(20, 67);
            lblBilgi2.Size = new Size(300, 19);
            lblBilgi2.Text = string.Empty;

            pillDurum.Name = "pillSiparisDurum";
            pillDurum.Location = new Point(420, 16);

            pnlUstBilgi.Controls.Add(pillDurum);
            pnlUstBilgi.Controls.Add(lblSiparisBaslik);
            pnlUstBilgi.Controls.Add(lblBilgi1);
            pnlUstBilgi.Controls.Add(lblBilgi2);
        }

        private void UstBilgiYerlesim()
        {
            int genislik = Math.Max(80, pnlUstBilgi.ClientSize.Width - 40);
            lblBilgi1.Width = genislik;
            lblBilgi2.Width = genislik;
            pillDurum.Location = new Point(Math.Max(8, pnlUstBilgi.ClientSize.Width - pillDurum.Width - 16), 16);
        }

        private void EklePaneliHazirla()
        {
            pnlEkle.Dock = DockStyle.Top;
            pnlEkle.Height = 56;
            pnlEkle.BackColor = Color.White;
            pnlEkle.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen kalem = new Pen(Tema.KenarCizgi))
                {
                    e.Graphics.DrawLine(kalem, 0, pnlEkle.Height - 1, pnlEkle.Width, pnlEkle.Height - 1);
                }
            };
            pnlEkle.Resize += delegate { EklePaneliYerlesim(); };

            lblUrunEtiket.Name = "lblUrunEtiket";
            lblUrunEtiket.Text = "ÜRÜN SEÇ";
            lblUrunEtiket.Font = Tema.Yazi(8F, FontStyle.Bold);
            lblUrunEtiket.ForeColor = Tema.MetinIkincil;
            lblUrunEtiket.BackColor = Color.White;
            lblUrunEtiket.AutoSize = true;
            lblUrunEtiket.Location = new Point(18, 5);

            lblAdetEtiket.Name = "lblAdetEtiket";
            lblAdetEtiket.Text = "ADET";
            lblAdetEtiket.Font = Tema.Yazi(8F, FontStyle.Bold);
            lblAdetEtiket.ForeColor = Tema.MetinIkincil;
            lblAdetEtiket.BackColor = Color.White;
            lblAdetEtiket.AutoSize = true;
            lblAdetEtiket.Location = new Point(240, 5);

            cboUrun.Name = "cboUrun";
            cboUrun.Font = Tema.FontGiris;
            cboUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUrun.DropDownWidth = 360;
            cboUrun.MaxDropDownItems = 14;
            cboUrun.Location = new Point(18, 21);
            cboUrun.Size = new Size(210, 28);

            numAdet.Name = "numAdet";
            numAdet.Font = Tema.FontGiris;
            numAdet.Minimum = 1;
            numAdet.Maximum = 999;
            numAdet.Value = 1;
            numAdet.TextAlign = HorizontalAlignment.Center;
            numAdet.Location = new Point(300, 22);
            numAdet.Size = new Size(62, 26);

            btnEkle.Name = "btnDetayEkle";
            btnEkle.Text = "Ekle";
            btnEkle.Tur = ButonTuru.Birincil;
            btnEkle.Ikon = IkonTipi.Ekle;
            btnEkle.Size = new Size(88, 30);
            btnEkle.Location = new Point(400, 20);
            btnEkle.Click += BtnEkle_Click;

            pnlEkle.Controls.Add(lblUrunEtiket);
            pnlEkle.Controls.Add(lblAdetEtiket);
            pnlEkle.Controls.Add(cboUrun);
            pnlEkle.Controls.Add(numAdet);
            pnlEkle.Controls.Add(btnEkle);
            EklePaneliYerlesim();
        }

        private void EklePaneliYerlesim()
        {
            int w = pnlEkle.ClientSize.Width;
            if (w <= 0) return;
            btnEkle.Location = new Point(Math.Max(8, w - 14 - btnEkle.Width), 20);
            numAdet.Location = new Point(Math.Max(8, btnEkle.Left - 8 - numAdet.Width), 22);
            lblAdetEtiket.Location = new Point(numAdet.Left, 5);
            int urunGenislik = Math.Max(80, numAdet.Left - 8 - 18);
            cboUrun.Location = new Point(18, 21);
            cboUrun.Size = new Size(urunGenislik, 28);
        }

        private void ToplamHazirla()
        {
            pnlToplam.Dock = DockStyle.Bottom;
            pnlToplam.Height = 40;
            pnlToplam.BackColor = Color.White;
            pnlToplam.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen kalem = new Pen(Tema.KenarCizgi))
                {
                    e.Graphics.DrawLine(kalem, 0, 0, pnlToplam.Width, 0);
                }
            };
            pnlToplam.Resize += delegate { ToplamYerlesim(); };

            lblToplamEtiket.AutoSize = false;
            lblToplamEtiket.Font = Tema.FontKucukKalin;
            lblToplamEtiket.ForeColor = Tema.MetinIkincil;
            lblToplamEtiket.BackColor = Color.White;
            lblToplamEtiket.TextAlign = ContentAlignment.MiddleLeft;
            lblToplamEtiket.Location = new Point(20, 8);
            lblToplamEtiket.Size = new Size(160, 24);
            lblToplamEtiket.Text = "Toplam Tutar";

            lblToplam.Name = "lblSiparisToplam";
            lblToplam.AutoSize = false;
            lblToplam.Font = Tema.Yazi(16.5F, FontStyle.Bold);
            lblToplam.ForeColor = Tema.Metin;
            lblToplam.BackColor = Color.White;
            lblToplam.TextAlign = ContentAlignment.MiddleRight;
            lblToplam.Location = new Point(300, 4);
            lblToplam.Size = new Size(200, 32);
            lblToplam.Text = Tema.Para(0m);

            pnlToplam.Controls.Add(lblToplamEtiket);
            pnlToplam.Controls.Add(lblToplam);
            ToplamYerlesim();
        }

        private void ToplamYerlesim()
        {
            lblToplam.Location = new Point(Math.Max(170, pnlToplam.ClientSize.Width - 18 - lblToplam.Width), 4);
        }

        private void ButonlarHazirla()
        {
            pnlButonlar.Dock = DockStyle.Bottom;
            pnlButonlar.Height = 90;
            pnlButonlar.BackColor = Color.White;

            btnAdetGuncelle.Name = "btnAdetGuncelle";
            btnAdetGuncelle.Text = "Adet Güncelle";
            btnAdetGuncelle.Tur = ButonTuru.Ikincil;
            btnAdetGuncelle.Ikon = IkonTipi.Duzenle;
            btnAdetGuncelle.Location = new Point(8, 6);
            btnAdetGuncelle.Size = new Size(134, 34);
            btnAdetGuncelle.Click += BtnAdetGuncelle_Click;

            btnSatirSil.Name = "btnSatirSil";
            btnSatirSil.Text = "Satır Sil";
            btnSatirSil.Tur = ButonTuru.TehlikeYumusak;
            btnSatirSil.Ikon = IkonTipi.Sil;
            btnSatirSil.Location = new Point(148, 6);
            btnSatirSil.Size = new Size(104, 34);
            btnSatirSil.Click += BtnSatirSil_Click;

            btnOdemeAl.Name = "btnSiparisOdemeAl";
            btnOdemeAl.Text = "Ödeme Al";
            btnOdemeAl.Tur = ButonTuru.Basari;
            btnOdemeAl.Ikon = IkonTipi.Para;
            btnOdemeAl.Location = new Point(8, 44);
            btnOdemeAl.Size = new Size(118, 38);
            btnOdemeAl.Click += delegate
            {
                if (seciliSiparisID.HasValue) Kabuk.OdemeAl(seciliSiparisID.Value);
            };

            btnFis.Name = "btnSiparisFis";
            btnFis.Text = "Fiş";
            btnFis.Tur = ButonTuru.Koyu;
            btnFis.Ikon = IkonTipi.Fis;
            btnFis.Location = new Point(132, 44);
            btnFis.Size = new Size(74, 38);
            btnFis.Click += BtnFis_Click;

            btnIptalEt.Name = "btnSiparisIptal";
            btnIptalEt.Text = "İptal Et";
            btnIptalEt.Tur = ButonTuru.Tehlike;
            btnIptalEt.Ikon = IkonTipi.Kapat;
            btnIptalEt.Location = new Point(212, 44);
            btnIptalEt.Size = new Size(102, 38);
            btnIptalEt.Click += BtnIptalEt_Click;

            btnSil.Name = "btnSiparisSil";
            btnSil.Text = "Sil";
            btnSil.Tur = ButonTuru.TehlikeYumusak;
            btnSil.Ikon = IkonTipi.Sil;
            btnSil.Location = new Point(320, 44);
            btnSil.Size = new Size(74, 38);
            btnSil.Click += BtnSil_Click;

            pnlButonlar.Controls.Add(btnAdetGuncelle);
            pnlButonlar.Controls.Add(btnSatirSil);
            pnlButonlar.Controls.Add(btnOdemeAl);
            pnlButonlar.Controls.Add(btnFis);
            pnlButonlar.Controls.Add(btnIptalEt);
            pnlButonlar.Controls.Add(btnSil);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ipucu.Dispose();
            }
            base.Dispose(disposing);
        }

        public override void Yenile()
        {
            try
            {
                UrunleriYukle();
                SiparisleriYukle(null);
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Siparişler yüklenemedi.", ex);
            }
        }

        private void UrunleriYukle()
        {
            int? onceki = null;
            DataRowView eskiSecim = cboUrun.SelectedItem as DataRowView;
            if (eskiSecim != null) onceki = Convert.ToInt32(eskiSecim["UrunID"]);

            DataTable urunler = Veri.Tablo("sp_UrunRead");
            DataTable liste = new DataTable("UrunSecim");
            liste.Columns.Add("UrunID", typeof(int));
            liste.Columns.Add("UrunAdi", typeof(string));
            liste.Columns.Add("Stok", typeof(int));
            liste.Columns.Add("Gosterim", typeof(string));

            foreach (DataRow satir in urunler.Rows)
            {
                int id = Convert.ToInt32(satir["UrunID"]);
                string ad = Tema.MetinAl(satir["UrunAdi"]);
                int stok = Convert.ToInt32(satir["Stok"]);
                decimal fiyat = Tema.Ondalik(satir["Fiyat"]);
                string stokMetni = stok > 0 ? stok + " adet stok" : "stok yok";
                string gosterim = ad + "  ·  " + stokMetni + "  ·  " + Tema.Para(fiyat);
                liste.Rows.Add(id, ad, stok, gosterim);
            }

            cboUrun.DisplayMember = "Gosterim";
            cboUrun.ValueMember = "UrunID";
            cboUrun.DataSource = liste;
            if (onceki.HasValue)
            {
                foreach (DataRow satir in liste.Rows)
                {
                    if (Convert.ToInt32(satir["UrunID"]) == onceki.Value)
                    {
                        cboUrun.SelectedValue = onceki.Value;
                        break;
                    }
                }
            }
        }

        private void SiparisleriYukle(int? secilecekID)
        {
            yukleniyor = true;
            try
            {
                siparisTablosu = Veri.Tablo("sp_SiparisRead");
                if (string.IsNullOrWhiteSpace(siparisTablosu.TableName)) siparisTablosu.TableName = "sp_SiparisRead";
                ChipMetinleriniGuncelle();
                if (gorunum == null)
                {
                    gorunum = new DataView(siparisTablosu);
                    gorunum.Sort = "SiparisID ASC";
                }
                else
                {
                    gorunum.Table = siparisTablosu;
                }
                gorunum.RowFilter = FiltreIfadesi();
                gridSiparisler.DataSource = null;
                gridSiparisler.DataSource = gorunum;
            }
            finally
            {
                yukleniyor = false;
            }

            int? hedef = secilecekID ?? seciliSiparisID;
            if (hedef.HasValue && SatirBul(hedef.Value) != null)
            {
                if (GorunurSatirBul(hedef.Value) != null || secilecekID.HasValue)
                {
                    SiparisSec(hedef.Value);
                    return;
                }
            }
            IlkSatiriSec();
        }

        private DataRow SatirBul(int siparisID)
        {
            if (siparisTablosu == null) return null;
            foreach (DataRow satir in siparisTablosu.Rows)
            {
                if (Convert.ToInt32(satir["SiparisID"]) == siparisID) return satir;
            }
            return null;
        }

        private DataGridViewRow GorunurSatirBul(int siparisID)
        {
            foreach (DataGridViewRow satir in gridSiparisler.Rows)
            {
                DataRowView gorunumSatiri = satir.DataBoundItem as DataRowView;
                if (gorunumSatiri != null && Convert.ToInt32(gorunumSatiri["SiparisID"]) == siparisID) return satir;
            }
            return null;
        }

        private void ChipMetinleriniGuncelle()
        {
            int toplam = 0, acik = 0, odendi = 0, iptal = 0;
            if (siparisTablosu != null)
            {
                foreach (DataRow satir in siparisTablosu.Rows)
                {
                    toplam++;
                    string durum = Tema.MetinAl(satir["Durum"]);
                    if (durum == "Açık") acik++;
                    else if (durum == "Ödendi") odendi++;
                    else if (durum == "İptal") iptal++;
                }
            }
            btnTumu.Text = "Tümü (" + toplam + ")";
            btnAcik.Text = "Açık (" + acik + ")";
            btnOdendi.Text = "Ödendi (" + odendi + ")";
            btnIptal.Text = "İptal (" + iptal + ")";
        }

        private void ChipleriIsaretle()
        {
            btnTumu.Tur = filtre == "Tümü" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnAcik.Tur = filtre == "Açık" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnOdendi.Tur = filtre == "Ödendi" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnIptal.Tur = filtre == "İptal" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnTumu.Invalidate();
            btnAcik.Invalidate();
            btnOdendi.Invalidate();
            btnIptal.Invalidate();
        }

        private static string RowFilterKacis(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return string.Empty;
            string temiz = metin.Replace("'", "''");
            temiz = temiz.Replace("[", string.Empty).Replace("]", string.Empty).Replace("%", string.Empty).Replace("*", string.Empty);
            return temiz.Trim();
        }

        private string FiltreIfadesi()
        {
            string durumIfade = string.Empty;
            string q = RowFilterKacis(arama.Metin);
            string aramaIfade = string.Empty;

            if (q.Length > 0)
            {
                List<string> parcalar = new List<string>();
                parcalar.Add("MusteriAdSoyad LIKE '%" + q + "%'");
                parcalar.Add("CalisanAdSoyad LIKE '%" + q + "%'");
                parcalar.Add("Durum LIKE '%" + q + "%'");
                int sayi;
                if (int.TryParse(q, out sayi))
                {
                    parcalar.Add("SiparisID = " + sayi);
                    parcalar.Add("MasaNo = " + sayi);
                }
                aramaIfade = "(" + string.Join(" OR ", parcalar.ToArray()) + ")";
            }

            switch (filtre)
            {
                case "Açık": durumIfade = "Durum = 'Açık'"; break;
                case "Ödendi": durumIfade = "Durum = 'Ödendi'"; break;
                case "İptal": durumIfade = "Durum = 'İptal'"; break;
                default: durumIfade = string.Empty; break;
            }

            if (durumIfade.Length > 0 && aramaIfade.Length > 0) return durumIfade + " AND " + aramaIfade;
            if (durumIfade.Length > 0) return durumIfade;
            return aramaIfade;
        }

        private void FiltreSec(string yeniFiltre)
        {
            if (filtre == yeniFiltre)
            {
                ChipleriIsaretle();
                return;
            }
            filtre = yeniFiltre;
            ChipleriIsaretle();
            FiltreyiUygula();
        }

        private void FiltreyiUygula()
        {
            if (gorunum == null) return;
            int? eski = seciliSiparisID;
            yukleniyor = true;
            try
            {
                gorunum.RowFilter = FiltreIfadesi();
            }
            finally
            {
                yukleniyor = false;
            }
            if (eski.HasValue && GorunurSatirBul(eski.Value) != null) SiparisSec(eski.Value);
            else IlkSatiriSec();
        }

        public void SiparisSec(int siparisID)
        {
            if (siparisTablosu == null)
            {
                SiparisleriYukle(siparisID);
                return;
            }
            DataRow satir = SatirBul(siparisID);
            if (satir == null)
            {
                SiparisleriYukle(siparisID);
                return;
            }

            DataGridViewRow gridSatiri = GorunurSatirBul(siparisID);
            if (gridSatiri == null)
            {
                filtre = "Tümü";
                ChipleriIsaretle();
                gorunum.RowFilter = FiltreIfadesi();
                gridSatiri = GorunurSatirBul(siparisID);
            }
            if (gridSatiri == null) return;

            yukleniyor = true;
            try
            {
                gridSiparisler.ClearSelection();
                gridSiparisler.CurrentCell = gridSatiri.Cells[0];
                gridSatiri.Selected = true;
                try { gridSiparisler.FirstDisplayedScrollingRowIndex = gridSatiri.Index; } catch { }
            }
            finally
            {
                yukleniyor = false;
            }
            seciliSiparisID = siparisID;
            DetayYukle(satir);
        }

        private void IlkSatiriSec()
        {
            if (gridSiparisler.Rows.Count == 0)
            {
                DetayTemizle();
                return;
            }
            DataGridViewRow satir = gridSiparisler.Rows[0];
            yukleniyor = true;
            try
            {
                gridSiparisler.ClearSelection();
                gridSiparisler.CurrentCell = satir.Cells[0];
                satir.Selected = true;
                try { gridSiparisler.FirstDisplayedScrollingRowIndex = 0; } catch { }
            }
            finally
            {
                yukleniyor = false;
            }
            DataRowView gorunumSatiri = satir.DataBoundItem as DataRowView;
            if (gorunumSatiri == null)
            {
                DetayTemizle();
                return;
            }
            seciliSiparisID = Convert.ToInt32(gorunumSatiri["SiparisID"]);
            DetayYukle(gorunumSatiri.Row);
        }

        private void GridSiparisler_SelectionChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            if (gridSiparisler.SelectedRows.Count == 0)
            {
                if (gridSiparisler.Rows.Count == 0) DetayTemizle();
                return;
            }
            DataGridViewRow satir = gridSiparisler.SelectedRows[0];
            DataRowView gorunumSatiri = satir.DataBoundItem as DataRowView;
            if (gorunumSatiri == null) return;
            int id = Convert.ToInt32(gorunumSatiri["SiparisID"]);
            if (seciliSiparisID == id && seciliAcik == (Tema.MetinAl(gorunumSatiri["Durum"]) == "Açık")) return;
            seciliSiparisID = id;
            DetayYukle(gorunumSatiri.Row);
        }

        private void DetayYukle(DataRow siparis)
        {
            int id = Convert.ToInt32(siparis["SiparisID"]);
            string durum = Tema.MetinAl(siparis["Durum"]);
            seciliSiparisID = id;
            seciliAcik = durum == "Açık";

            lblSiparisBaslik.Text = "Sipariş #" + id;
            lblBilgi1.Text = "Tarih: " + Tema.Tarih(Convert.ToDateTime(siparis["Tarih"])) + "   ·   Masa: Masa " + Convert.ToInt32(siparis["MasaNo"]);
            string musteri = siparis["MusteriID"] == DBNull.Value ? "Misafir" : Tema.MetinAl(siparis["MusteriAdSoyad"]);
            lblBilgi2.Text = "Müşteri: " + musteri + "   ·   Garson: " + Tema.MetinAl(siparis["CalisanAdSoyad"]);
            pillDurum.Ayarla(durum);
            UstBilgiYerlesim();
            lblToplam.Text = Tema.Para(Tema.Ondalik(siparis["ToplamTutar"]));

            try
            {
                DataTable detay = Veri.Tablo("sp_SiparisDetayRead", Veri.Int("@SiparisID", id));
                gridDetay.DataSource = detay;
            }
            catch (Exception ex)
            {
                gridDetay.DataSource = null;
                Mesajlar.Hata(FindForm(), "Sipariş detayları yüklenemedi.", ex);
            }

            cboUrun.Enabled = seciliAcik;
            numAdet.Enabled = seciliAcik;
            btnEkle.Enabled = seciliAcik && cboUrun.Items.Count > 0;
            btnOdemeAl.Enabled = seciliAcik;
            btnIptalEt.Enabled = seciliAcik;
            btnSil.Enabled = seciliAcik;
            btnFis.Enabled = true;
            DetayButonlariniGuncelle();
        }

        private void DetayTemizle()
        {
            seciliSiparisID = null;
            seciliAcik = false;
            lblSiparisBaslik.Text = "Sipariş Detayı";
            lblBilgi1.Text = "Listeden bir sipariş seçiniz.";
            lblBilgi2.Text = string.Empty;
            pillDurum.Ayarla(string.Empty);
            UstBilgiYerlesim();
            lblToplam.Text = Tema.Para(0m);
            gridDetay.DataSource = null;
            cboUrun.Enabled = false;
            numAdet.Enabled = false;
            btnEkle.Enabled = false;
            btnOdemeAl.Enabled = false;
            btnIptalEt.Enabled = false;
            btnSil.Enabled = false;
            btnFis.Enabled = false;
            DetayButonlariniGuncelle();
        }

        private DataRowView SeciliDetay()
        {
            if (gridDetay.CurrentRow == null) return null;
            return gridDetay.CurrentRow.DataBoundItem as DataRowView;
        }

        private void DetayButonlariniGuncelle()
        {
            bool satirVar = SeciliDetay() != null && gridDetay.SelectedRows.Count > 0;
            btnAdetGuncelle.Enabled = seciliAcik && satirVar;
            btnSatirSil.Enabled = seciliAcik && satirVar;
        }

        private void GridSiparisler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (gridSiparisler.Columns[e.ColumnIndex].Name == "kol_MasaNo" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = "Masa " + e.Value;
                e.FormattingApplied = true;
            }
        }

        private void GridSiparisler_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && gridSiparisler.Columns[e.ColumnIndex].Name == "kol_Durum")
            {
                Tema.DurumPiliCiz(e, Convert.ToString(e.Value));
            }
        }

        public void YeniSiparisAc(int? masaID)
        {
            using (FormSiparisYeni dialog = new FormSiparisYeni(masaID))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    SiparisleriYukle(dialog.YeniSiparisID);
                    Mesajlar.Bilgi(FindForm(), "Sipariş #" + dialog.YeniSiparisID + " açıldı. (Masa " + dialog.MasaNo + ")\n\nÜrünleri sağdaki 'Ürün Seç' alanından ekleyebilirsiniz.", "Sipariş Açıldı");
                }
                catch (Exception ex)
                {
                    Mesajlar.Hata(FindForm(), "Sipariş listesi yenilenemedi.", ex);
                }
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!seciliSiparisID.HasValue || !seciliAcik) return;
            DataRowView urun = cboUrun.SelectedItem as DataRowView;
            if (urun == null)
            {
                Mesajlar.Uyari(FindForm(), "Lütfen siparişe eklenecek ürünü seçiniz.", "Ürün Seçilmedi");
                return;
            }
            int urunID = Convert.ToInt32(urun["UrunID"]);
            string ad = Tema.MetinAl(urun["UrunAdi"]);
            int stok = Convert.ToInt32(urun["Stok"]);
            int adet = (int)numAdet.Value;
            if (stok <= 0)
            {
                Mesajlar.Uyari(FindForm(), ad + " için stok tükenmiş. Siparişe eklenemez.", "Stok Yetersiz");
                return;
            }
            if (adet > stok)
            {
                Mesajlar.Uyari(FindForm(), "Yeterli stok yok.\n\n" + ad + " için kalan stok: " + stok + " adet.", "Stok Yetersiz");
                numAdet.Focus();
                numAdet.Select(0, numAdet.Text.Length);
                return;
            }

            int siparisID = seciliSiparisID.Value;
            try
            {
                Islemler.DetayEkle(siparisID, urunID, adet);
                numAdet.Value = 1;
                UrunleriYukle();
                SiparisleriYukle(siparisID);
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Ürün siparişe eklenemedi.", ex);
                try
                {
                    UrunleriYukle();
                    SiparisleriYukle(siparisID);
                }
                catch { }
            }
        }

        private void BtnAdetGuncelle_Click(object sender, EventArgs e)
        {
            DataRowView detay = SeciliDetay();
            if (detay == null || !seciliAcik) return;
            int detayID = Convert.ToInt32(detay["DetayID"]);
            string urunAdi = Tema.MetinAl(detay["UrunAdi"]);
            int mevcutAdet = Convert.ToInt32(detay["Adet"]);
            using (FormAdetDuzenle dialog = new FormAdetDuzenle(urunAdi, mevcutAdet))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                if (dialog.YeniAdet == mevcutAdet) return;
                try
                {
                    Islemler.DetayGuncelle(detayID, dialog.YeniAdet);
                    UrunleriYukle();
                    SiparisleriYukle(seciliSiparisID);
                }
                catch (Exception ex)
                {
                    Mesajlar.Hata(FindForm(), "Adet güncellenemedi.", ex);
                    try
                    {
                        UrunleriYukle();
                        SiparisleriYukle(seciliSiparisID);
                    }
                    catch { }
                }
            }
        }

        private void BtnSatirSil_Click(object sender, EventArgs e)
        {
            DataRowView detay = SeciliDetay();
            if (detay == null || !seciliAcik) return;
            int detayID = Convert.ToInt32(detay["DetayID"]);
            string urunAdi = Tema.MetinAl(detay["UrunAdi"]);
            int adet = Convert.ToInt32(detay["Adet"]);
            string onay = urunAdi + " (" + adet + " adet) siparişten çıkarılsın mı?\n\nStok miktarı geri yüklenecek ve sipariş toplamı güncellenecek.";
            if (!Mesajlar.Onay(FindForm(), onay, "Satır Silme Onayı")) return;
            try
            {
                Islemler.DetaySil(detayID);
                UrunleriYukle();
                SiparisleriYukle(seciliSiparisID);
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Sipariş satırı silinemedi.", ex);
                try
                {
                    UrunleriYukle();
                    SiparisleriYukle(seciliSiparisID);
                }
                catch { }
            }
        }

        private void BtnIptalEt_Click(object sender, EventArgs e)
        {
            if (!seciliSiparisID.HasValue || !seciliAcik) return;
            int siparisID = seciliSiparisID.Value;
            string onay = "Sipariş #" + siparisID + " iptal edilsin mi?\n\n" +
                          "• Siparişteki ürünlerin stoğu geri yüklenir.\n" +
                          "• Masa boş duruma alınır.\n" +
                          "• Sipariş 'İptal' olarak listede kalmaya devam eder.\n\n" +
                          "İptal edilen sipariş silinemez.";
            if (!Mesajlar.Onay(FindForm(), onay, "Sipariş İptal Onayı")) return;
            try
            {
                Islemler.SiparisIptal(siparisID);
                SiparisleriYukle(null);
                SiparisSec(siparisID);
                Mesajlar.Bilgi(FindForm(), "Sipariş #" + siparisID + " iptal edildi. Stoklar geri yüklendi ve masa boşaltıldı.", "Sipariş İptal Edildi");
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Sipariş iptal edilemedi.", ex);
                SiparisleriYukle(null);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!seciliSiparisID.HasValue || !seciliAcik) return;
            int siparisID = seciliSiparisID.Value;
            string onay = "Sipariş #" + siparisID + " kalıcı olarak silinsin mi?\n\n" +
                          "Sipariş kaydı ve içindeki ürün satırları silinir; stoklar geri yüklenir ve masa boşaltılır.\n" +
                          "Bu işlem geri alınamaz.";
            if (!Mesajlar.Onay(FindForm(), onay, "Sipariş Silme Onayı")) return;
            try
            {
                Islemler.SiparisSil(siparisID);
                seciliSiparisID = null;
                seciliAcik = false;
                SiparisleriYukle(null);
                Mesajlar.Bilgi(FindForm(), "Sipariş #" + siparisID + " silindi. Stoklar geri yüklendi ve masa boşaltıldı.", "Sipariş Silindi");
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Sipariş silinemedi.", ex);
                SiparisleriYukle(null);
            }
        }

        private void BtnFis_Click(object sender, EventArgs e)
        {
            if (!seciliSiparisID.HasValue) return;
            using (FormFis fis = new FormFis(seciliSiparisID.Value))
            {
                fis.ShowDialog(FindForm());
            }
        }
    }
}
