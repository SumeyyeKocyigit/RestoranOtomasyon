using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class SayfaRaporlar : SayfaBase
    {
        private readonly TemaButon btnYenile = new TemaButon();
        private readonly RaporKarti kartPahali = new RaporKarti();
        private readonly RaporKarti kartCokSatan = new RaporKarti();
        private readonly RaporKarti kartHarcayan = new RaporKarti();
        private readonly RaporKarti kartUrunAlan = new RaporKarti();
        private readonly Panel pnlLogBaslik = new Panel();
        private readonly ComboBox cboLogUrun = new ComboBox();
        private readonly Label lblLogUrun = new Label();
        private readonly Label lblLogAlt = new Label();
        private readonly DataGridView gridLog = new DataGridView();
        private bool yukleniyor;

        public SayfaRaporlar(IAnaKabuk kabuk) : base(kabuk)
        {
            Kurulum();
        }

        private void Kurulum()
        {
            TableLayoutPanel kok = new TableLayoutPanel();
            kok.Dock = DockStyle.Fill;
            kok.ColumnCount = 1;
            kok.RowCount = 3;
            kok.Margin = new Padding(0);
            kok.Padding = new Padding(0);
            kok.BackColor = Tema.ArkaPlan;
            kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 288F));
            kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel pnlArac = new Panel();
            pnlArac.Dock = DockStyle.Fill;
            pnlArac.Margin = new Padding(0);
            pnlArac.BackColor = Tema.ArkaPlan;

            Label lblAciklama = new Label();
            lblAciklama.Text = "4 özel sorgu canlı olarak hesaplanır  ·  Ürün log kayıtları trigger ile otomatik tutulur";
            lblAciklama.Font = Tema.FontKucuk;
            lblAciklama.ForeColor = Tema.MetinIkincil;
            lblAciklama.BackColor = Tema.ArkaPlan;
            lblAciklama.AutoSize = false;
            lblAciklama.AutoEllipsis = true;
            lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            lblAciklama.Location = new Point(2, 8);
            lblAciklama.Size = new Size(600, 30);
            lblAciklama.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;

            btnYenile.Name = "btnRaporYenile";
            btnYenile.Text = "Yenile";
            btnYenile.Tur = ButonTuru.Ikincil;
            btnYenile.Ikon = IkonTipi.Yenile;
            btnYenile.Size = new Size(96, 34);
            btnYenile.Location = new Point(1000, 6);
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Click += delegate { Yenile(); };

            pnlArac.Controls.Add(lblAciklama);
            pnlArac.Controls.Add(btnYenile);
            pnlArac.Resize += delegate
            {
                btnYenile.Location = new Point(Math.Max(8, pnlArac.ClientSize.Width - btnYenile.Width), 6);
                lblAciklama.Width = Math.Max(120, btnYenile.Left - 16);
            };

            TableLayoutPanel izgara = new TableLayoutPanel();
            izgara.Dock = DockStyle.Fill;
            izgara.ColumnCount = 2;
            izgara.RowCount = 2;
            izgara.Margin = new Padding(0);
            izgara.Padding = new Padding(0);
            izgara.BackColor = Tema.ArkaPlan;
            izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            RaporKarti[] kartlar = new RaporKarti[] { kartPahali, kartCokSatan, kartHarcayan, kartUrunAlan };
            for (int i = 0; i < kartlar.Length; i++)
            {
                int sutun = i % 2;
                int satir = i / 2;
                kartlar[i].Dock = DockStyle.Fill;
                kartlar[i].Margin = new Padding(sutun == 0 ? 0 : 7, 0, sutun == 0 ? 7 : 0, 12);
                izgara.Controls.Add(kartlar[i], sutun, satir);
            }

            TemaKart logKart = new TemaKart();
            logKart.Dock = DockStyle.Fill;
            logKart.Margin = new Padding(0);
            logKart.Padding = new Padding(8);

            pnlLogBaslik.Dock = DockStyle.Top;
            pnlLogBaslik.Height = 46;
            pnlLogBaslik.BackColor = Color.White;
            pnlLogBaslik.Resize += delegate { LogBaslikYerlesim(); };

            Label lblLogBaslik = new Label();
            lblLogBaslik.Text = "Ürün Değişiklik Geçmişi";
            lblLogBaslik.Font = Tema.FontKartBaslik;
            lblLogBaslik.ForeColor = Tema.Metin;
            lblLogBaslik.BackColor = Color.White;
            lblLogBaslik.AutoSize = true;
            lblLogBaslik.Location = new Point(10, 4);

            lblLogAlt.Text = "Fiyat değişiklikleri ve silme işlemleri trigger ile otomatik olarak UrunLog tablosuna yazılır.";
            lblLogAlt.Font = Tema.FontKucuk;
            lblLogAlt.ForeColor = Tema.MetinIkincil;
            lblLogAlt.BackColor = Color.White;
            lblLogAlt.AutoSize = false;
            lblLogAlt.AutoEllipsis = true;
            lblLogAlt.Location = new Point(10, 25);
            lblLogAlt.Size = new Size(380, 17);

            lblLogUrun.Name = "lblLogUrun";
            lblLogUrun.Text = "Ürün:";
            lblLogUrun.Font = Tema.FontKucukKalin;
            lblLogUrun.ForeColor = Tema.Metin;
            lblLogUrun.BackColor = Color.White;
            lblLogUrun.AutoSize = true;
            lblLogUrun.Location = new Point(560, 13);

            cboLogUrun.Name = "cboLogUrun";
            cboLogUrun.Font = Tema.FontNormal;
            cboLogUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLogUrun.Location = new Point(610, 9);
            cboLogUrun.Size = new Size(220, 26);
            cboLogUrun.MaxDropDownItems = 14;
            cboLogUrun.SelectedIndexChanged += delegate
            {
                if (yukleniyor) return;
                LogYukle();
            };

            pnlLogBaslik.Controls.Add(lblLogBaslik);
            pnlLogBaslik.Controls.Add(lblLogAlt);
            pnlLogBaslik.Controls.Add(lblLogUrun);
            pnlLogBaslik.Controls.Add(cboLogUrun);

            Tema.GridHazirla(gridLog);
            gridLog.Name = "gridUrunLog";
            gridLog.Dock = DockStyle.Fill;
            gridLog.RowTemplate.Height = 40;
            gridLog.ColumnHeadersHeight = 40;
            gridLog.Columns.Add(Tema.Kolon("LogID", "No", 34F, DataGridViewContentAlignment.MiddleCenter));
            gridLog.Columns.Add(Tema.Kolon("IslemTarihi", "Tarih", 102F, DataGridViewContentAlignment.MiddleLeft, "dd.MM.yyyy HH:mm"));
            gridLog.Columns.Add(Tema.Kolon("UrunAdi", "Ürün", 126F));
            gridLog.Columns.Add(Tema.Kolon("Islem", "İşlem", 86F, DataGridViewContentAlignment.MiddleLeft));
            gridLog.Columns.Add(Tema.Kolon("EskiFiyat", "Eski Fiyat (₺)", 74F, DataGridViewContentAlignment.MiddleRight, "N2"));
            gridLog.Columns.Add(Tema.Kolon("YeniFiyat", "Yeni Fiyat (₺)", 74F, DataGridViewContentAlignment.MiddleRight, "N2"));
            gridLog.CellFormatting += GridLog_CellFormatting;
            gridLog.CellPainting += GridLog_CellPainting;

            logKart.Controls.Add(gridLog);
            logKart.Controls.Add(pnlLogBaslik);

            kok.Controls.Add(pnlArac, 0, 0);
            kok.Controls.Add(izgara, 0, 1);
            kok.Controls.Add(logKart, 0, 2);
            Controls.Add(kok);
        }

        private void LogBaslikYerlesim()
        {
            int w = pnlLogBaslik.ClientSize.Width;
            cboLogUrun.Location = new Point(Math.Max(150, w - 10 - cboLogUrun.Width), 9);
            lblLogUrun.Location = new Point(Math.Max(10, cboLogUrun.Left - 8 - lblLogUrun.Width), 13);
            lblLogAlt.Width = Math.Max(120, lblLogUrun.Left - lblLogAlt.Left - 12);
        }

        public override void Yenile()
        {
            try
            {
                RaporlariYukle();
                LogUrunleriniYukle();
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Raporlar yüklenemedi.", ex);
            }
        }

        private void RaporlariYukle()
        {
            DataTable pahali = Veri.Tablo("sp_EnPahaliUrun");
            DataTable cokSatan = Veri.Tablo("sp_EnCokSatanUrun");
            DataTable harcayan = Veri.Tablo("sp_EnCokHarcayanMusteri");
            DataTable urunAlan = Veri.Tablo("sp_EnCokUrunSatinAlanMusteri");

            RaporVerisi v = new RaporVerisi();
            v.Baslik = "En Pahalı Ürün";
            v.Ikon = IkonTipi.Urun;
            v.Vurgu = Tema.Amber;
            if (pahali.Rows.Count > 0)
            {
                DataRow r = pahali.Rows[0];
                v.VeriVar = true;
                v.AnaDeger = Tema.MetinAl(r["UrunAdi"]);
                v.AltSatir1 = Tema.MetinAl(r["KategoriAdi"]) + "  ·  " + Tema.Para(Tema.Ondalik(r["Fiyat"]));
                v.AltSatir2 = "Stok: " + Convert.ToInt32(r["Stok"]) + " adet";
            }
            else
            {
                v.VeriVar = false;
                v.Aciklama = "Kayıtlı ürün bulunmuyor.";
            }
            kartPahali.Ayarla(v);

            v = new RaporVerisi();
            v.Baslik = "En Çok Satan Ürün";
            v.Ikon = IkonTipi.Siparis;
            v.Vurgu = Tema.Yesil;
            if (cokSatan.Rows.Count > 0)
            {
                DataRow r = cokSatan.Rows[0];
                v.VeriVar = true;
                v.AnaDeger = Tema.MetinAl(r["UrunAdi"]);
                v.AltSatir1 = Tema.MetinAl(r["KategoriAdi"]) + "  ·  " + Convert.ToInt32(r["ToplamSatilanAdet"]) + " adet satıldı";
                v.AltSatir2 = "Ciro: " + Tema.Para(Tema.Ondalik(r["ToplamCiro"])) + "  ·  " + Convert.ToInt32(r["SiparisSayisi"]) + " sipariş";
            }
            else
            {
                v.VeriVar = false;
                v.Aciklama = "Ödenmiş siparişlerde satılmış ürün bulunmuyor.";
            }
            kartCokSatan.Ayarla(v);

            v = new RaporVerisi();
            v.Baslik = "En Çok Harcayan Müşteri";
            v.Ikon = IkonTipi.Musteri;
            v.Vurgu = Tema.Mavi;
            if (harcayan.Rows.Count > 0)
            {
                DataRow r = harcayan.Rows[0];
                v.VeriVar = true;
                v.AnaDeger = Tema.MetinAl(r["Ad"]) + " " + Tema.MetinAl(r["Soyad"]);
                v.AltSatir1 = "Toplam harcama: " + Tema.Para(Tema.Ondalik(r["ToplamTutar"]));
                v.AltSatir2 = Convert.ToInt32(r["ToplamUrunAdedi"]) + " ürün  ·  " + Convert.ToInt32(r["SiparisSayisi"]) + " sipariş";
            }
            else
            {
                v.VeriVar = false;
                v.Aciklama = "Ödenmiş siparişi olan müşteri bulunmuyor.";
            }
            kartHarcayan.Ayarla(v);

            v = new RaporVerisi();
            v.Baslik = "En Çok Ürün Satın Alan Müşteri";
            v.Ikon = IkonTipi.Kisi;
            v.Vurgu = Tema.Turuncu;
            if (urunAlan.Rows.Count > 0)
            {
                DataRow r = urunAlan.Rows[0];
                v.VeriVar = true;
                v.AnaDeger = Tema.MetinAl(r["Ad"]) + " " + Tema.MetinAl(r["Soyad"]);
                v.AltSatir1 = Convert.ToInt32(r["ToplamUrunAdedi"]) + " ürün satın aldı";
                v.AltSatir2 = "Harcama: " + Tema.Para(Tema.Ondalik(r["ToplamTutar"])) + "  ·  " + Convert.ToInt32(r["SiparisSayisi"]) + " sipariş";
            }
            else
            {
                v.VeriVar = false;
                v.Aciklama = "Ödenmiş siparişi olan müşteri bulunmuyor.";
            }
            kartUrunAlan.Ayarla(v);
        }

        private void LogUrunleriniYukle()
        {
            object onceki = null;
            DataRowView eski = cboLogUrun.SelectedItem as DataRowView;
            if (eski != null && eski["ID"] != DBNull.Value) onceki = eski["ID"];

            DataTable urunler = Veri.Tablo("sp_UrunRead");
            DataTable liste = new DataTable("LogUrunSecim");
            liste.Columns.Add("ID", typeof(object));
            liste.Columns.Add("Gosterim", typeof(string));
            liste.Rows.Add(DBNull.Value, "Tüm Ürünler");
            foreach (DataRow r in urunler.Rows)
            {
                liste.Rows.Add(Convert.ToInt32(r["UrunID"]), Tema.MetinAl(r["UrunAdi"]));
            }

            yukleniyor = true;
            try
            {
                cboLogUrun.DisplayMember = "Gosterim";
                cboLogUrun.ValueMember = "ID";
                cboLogUrun.DataSource = liste;
                if (onceki != null)
                {
                    foreach (DataRow r in liste.Rows)
                    {
                        if (r["ID"] != DBNull.Value && Convert.ToInt32(r["ID"]) == Convert.ToInt32(onceki))
                        {
                            cboLogUrun.SelectedValue = r["ID"];
                            break;
                        }
                    }
                }
                else
                {
                    cboLogUrun.SelectedIndex = 0;
                }
            }
            finally
            {
                yukleniyor = false;
            }
            LogYukle();
        }

        private void LogYukle()
        {
            try
            {
                object urunID = null;
                DataRowView rv = cboLogUrun.SelectedItem as DataRowView;
                if (rv != null && rv["ID"] != DBNull.Value) urunID = rv["ID"];
                DataTable log = Veri.Tablo("sp_UrunLogRead", Veri.Int("@UrunID", urunID));
                gridLog.DataSource = log;
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Ürün log kayıtları yüklenemedi.", ex);
            }
        }

        private void GridLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (gridLog.Columns[e.ColumnIndex].Name == "kol_YeniFiyat")
            {
                DataRowView rv = gridLog.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (rv != null && Tema.MetinAl(rv["Islem"]) == "Silindi")
                {
                    e.Value = "—";
                    e.FormattingApplied = true;
                }
            }
        }

        private void GridLog_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && gridLog.Columns[e.ColumnIndex].Name == "kol_Islem")
            {
                Tema.DurumPiliCiz(e, Convert.ToString(e.Value));
            }
        }
    }
}
