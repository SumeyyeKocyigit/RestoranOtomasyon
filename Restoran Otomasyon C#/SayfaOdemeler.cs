using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class SayfaOdemeler : SayfaBase
    {
        private readonly KpiKarti kpiToplam = new KpiKarti();
        private readonly KpiKarti kpiNakit = new KpiKarti();
        private readonly KpiKarti kpiKart = new KpiKarti();
        private readonly KpiKarti kpiAdet = new KpiKarti();
        private readonly TemaButon btnTumu = new TemaButon();
        private readonly TemaButon btnNakit = new TemaButon();
        private readonly TemaButon btnKart = new TemaButon();
        private readonly AramaKutusu arama = new AramaKutusu("Masa, sipariş no veya tür ara...");
        private readonly TemaButon btnYenile = new TemaButon();
        private readonly TemaButon btnFis = new TemaButon();
        private readonly TemaButon btnOdemeAl = new TemaButon();
        private readonly TemaButon btnTur = new TemaButon();
        private readonly TemaButon btnSil = new TemaButon();
        private readonly DataGridView grid = new DataGridView();
        private readonly ToolTip ipucu = new ToolTip();

        private DataTable odemeTablosu;
        private DataView gorunum;
        private string filtre = "Tümü";
        private bool yukleniyor;
        private int? seciliOdemeID;

        public SayfaOdemeler(IAnaKabuk kabuk) : base(kabuk)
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
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel kpiSatir = new TableLayoutPanel();
            kpiSatir.Dock = DockStyle.Fill;
            kpiSatir.ColumnCount = 4;
            kpiSatir.RowCount = 1;
            kpiSatir.Margin = new Padding(0);
            kpiSatir.BackColor = Tema.ArkaPlan;
            for (int i = 0; i < 4; i++) kpiSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            KpiKarti[] kartlar = new KpiKarti[] { kpiToplam, kpiNakit, kpiKart, kpiAdet };
            for (int i = 0; i < kartlar.Length; i++)
            {
                kartlar[i].Dock = DockStyle.Fill;
                kartlar[i].Margin = new Padding(i == 0 ? 0 : 7, 0, i == 3 ? 0 : 7, 14);
                kpiSatir.Controls.Add(kartlar[i], i, 0);
            }

            Panel pnlArac = new Panel();
            pnlArac.Dock = DockStyle.Fill;
            pnlArac.Margin = new Padding(0);
            pnlArac.BackColor = Tema.ArkaPlan;

            FlowLayoutPanel pnlSol = new FlowLayoutPanel();
            pnlSol.Dock = DockStyle.Left;
            pnlSol.AutoSize = true;
            pnlSol.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSol.WrapContents = false;
            pnlSol.FlowDirection = FlowDirection.LeftToRight;
            pnlSol.BackColor = Tema.ArkaPlan;
            pnlSol.Margin = new Padding(0);
            pnlSol.Padding = new Padding(0);

            ChipHazirla(btnTumu, "chipOdemeTumu", "Tümü", 84, 0);
            ChipHazirla(btnNakit, "chipOdemeNakit", "Nakit", 86, 6);
            ChipHazirla(btnKart, "chipOdemeKart", "Kart", 84, 6);
            btnTumu.Click += delegate { FiltreSec("Tümü"); };
            btnNakit.Click += delegate { FiltreSec("Nakit"); };
            btnKart.Click += delegate { FiltreSec("Kart"); };
            pnlSol.Controls.Add(btnTumu);
            pnlSol.Controls.Add(btnNakit);
            pnlSol.Controls.Add(btnKart);

            arama.Name = "aramaOdeme";
            arama.Size = new Size(250, 34);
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
            pnlSag.Margin = new Padding(0);
            pnlSag.Padding = new Padding(0);

            btnYenile.Name = "btnOdemeYenile";
            btnYenile.Text = "Yenile";
            btnYenile.Tur = ButonTuru.Ikincil;
            btnYenile.Ikon = IkonTipi.Yenile;
            btnYenile.IkonSadece = true;
            btnYenile.AccessibleName = "Yenile";
            btnYenile.Size = new Size(38, 38);
            btnYenile.Margin = new Padding(0, 8, 6, 8);
            btnYenile.Click += delegate { Yenile(); };

            btnFis.Name = "btnOdemeFis";
            btnFis.Text = "Fiş";
            btnFis.Tur = ButonTuru.Koyu;
            btnFis.Ikon = IkonTipi.Fis;
            btnFis.Size = new Size(68, 38);
            btnFis.Margin = new Padding(0, 8, 6, 8);
            btnFis.Click += BtnFis_Click;

            btnOdemeAl.Name = "btnOdemeAl";
            btnOdemeAl.Text = "Ödeme Al";
            btnOdemeAl.Tur = ButonTuru.Basari;
            btnOdemeAl.Ikon = IkonTipi.Para;
            btnOdemeAl.Size = new Size(102, 38);
            btnOdemeAl.Margin = new Padding(0, 8, 6, 8);
            btnOdemeAl.Click += delegate { Kabuk.OdemeAl(null); };

            btnTur.Name = "btnOdemeTur";
            btnTur.Text = "Tür Değiştir";
            btnTur.Tur = ButonTuru.Ikincil;
            btnTur.Ikon = IkonTipi.Duzenle;
            btnTur.Size = new Size(118, 38);
            btnTur.Margin = new Padding(0, 8, 6, 8);
            btnTur.Click += BtnTur_Click;

            btnSil.Name = "btnOdemeSil";
            btnSil.Text = "Ödemeyi Sil";
            btnSil.Tur = ButonTuru.TehlikeYumusak;
            btnSil.Ikon = IkonTipi.Sil;
            btnSil.Size = new Size(128, 38);
            btnSil.Margin = new Padding(0, 8, 0, 8);
            btnSil.Click += BtnSil_Click;

            pnlSag.Controls.Add(btnYenile);
            pnlSag.Controls.Add(btnFis);
            pnlSag.Controls.Add(btnOdemeAl);
            pnlSag.Controls.Add(btnTur);
            pnlSag.Controls.Add(btnSil);

            pnlArac.Controls.Add(pnlSol);
            pnlArac.Controls.Add(pnlSag);

            TemaKart kart = new TemaKart();
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(0);
            kart.Padding = new Padding(8, 46, 8, 8);

            Tema.GridHazirla(grid);
            grid.Name = "gridOdemeler";
            grid.Dock = DockStyle.Fill;
            grid.RowTemplate.Height = 42;
            grid.ColumnHeadersHeight = 42;
            grid.Columns.Add(Tema.Kolon("OdemeID", "Ödeme No", 54F, DataGridViewContentAlignment.MiddleCenter));
            grid.Columns.Add(Tema.Kolon("OdemeTarihi", "Tarih", 104F, DataGridViewContentAlignment.MiddleLeft, "dd.MM.yyyy HH:mm"));
            grid.Columns.Add(Tema.Kolon("MasaNo", "Masa", 62F));
            grid.Columns.Add(Tema.Kolon("SiparisID", "Sipariş", 62F));
            grid.Columns.Add(Tema.Kolon("OdemeTuru", "Tür", 74F, DataGridViewContentAlignment.MiddleLeft));
            grid.Columns.Add(Tema.Kolon("Tutar", "Tutar (₺)", 80F, DataGridViewContentAlignment.MiddleRight, "N2"));
            grid.CellFormatting += Grid_CellFormatting;
            grid.CellPainting += Grid_CellPainting;
            grid.SelectionChanged += delegate { SecimDegisti(); };

            kart.Controls.Add(grid);
            kart.Controls.Add(Tema.BaslikSatiri("Ödeme Kayıtları", 18, 13));

            kok.Controls.Add(kpiSatir, 0, 0);
            kok.Controls.Add(pnlArac, 0, 1);
            kok.Controls.Add(kart, 0, 2);
            Controls.Add(kok);

            ipucu.SetToolTip(btnFis, "Seçili ödemenin 'Sevgiden Tatlar' başlıklı fişini önizle ve yazdır.");
            ipucu.SetToolTip(btnTur, "Seçili ödemenin türünü Nakit ↔ Kart olarak değiştirir.");
            ipucu.SetToolTip(btnSil, "Seçili ödemeyi siler ve siparişi yeniden 'Açık' duruma alır (geri alma).");
            ipucu.SetToolTip(btnOdemeAl, "Açık bir sipariş için yeni ödeme alır.");
            ipucu.SetToolTip(btnYenile, "Ödeme listesini yeniler.");

            ChipleriIsaretle();
            ButonDurumlariniGuncelle();
        }

        private void ChipHazirla(TemaButon buton, string ad, string metin, int genislik, int solBosluk)
        {
            buton.Name = ad;
            buton.Text = metin;
            buton.Tur = ButonTuru.Ikincil;
            buton.Font = Tema.FontKucukKalin;
            buton.Size = new Size(genislik, 34);
            buton.Margin = new Padding(solBosluk, 10, 0, 10);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) ipucu.Dispose();
            base.Dispose(disposing);
        }

        public override void Yenile()
        {
            try
            {
                OdemeleriYukle(null);
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Ödemeler yüklenemedi.", ex);
            }
        }

        private void OdemeleriYukle(int? secilecekID)
        {
            int? hedef = secilecekID ?? seciliOdemeID;
            odemeTablosu = Veri.Tablo("sp_OdemeRead");
            if (string.IsNullOrWhiteSpace(odemeTablosu.TableName)) odemeTablosu.TableName = "sp_OdemeRead";
            KpiVeChipGuncelle();

            if (gorunum == null)
            {
                gorunum = new DataView(odemeTablosu);
                gorunum.Sort = "OdemeID ASC";
            }
            else
            {
                gorunum.Table = odemeTablosu;
            }

            yukleniyor = true;
            try
            {
                gorunum.RowFilter = FiltreIfadesi();
                grid.DataSource = null;
                grid.DataSource = gorunum;
            }
            finally
            {
                yukleniyor = false;
            }

            if (hedef.HasValue && GorunurSatirBul(hedef.Value) != null)
            {
                OdemeSec(hedef.Value, false);
            }
            else if (secilecekID.HasValue && hedef.HasValue)
            {
                OdemeSec(hedef.Value, true);
            }
            else
            {
                IlkSatiriSec();
            }
        }

        private void KpiVeChipGuncelle()
        {
            decimal toplam = 0m, nakit = 0m, kart = 0m, bugun = 0m;
            int adet = 0;
            DateTime bugunTarih = DateTime.Today;
            if (odemeTablosu != null)
            {
                foreach (DataRow satir in odemeTablosu.Rows)
                {
                    decimal tutar = Tema.Ondalik(satir["Tutar"]);
                    string tur = Tema.MetinAl(satir["OdemeTuru"]);
                    toplam += tutar;
                    adet++;
                    if (tur == "Nakit") nakit += tutar;
                    else if (tur == "Kart") kart += tutar;
                    if (Convert.ToDateTime(satir["OdemeTarihi"]).Date == bugunTarih) bugun += tutar;
                }
            }

            int oranNakit = toplam > 0m ? (int)Math.Round(nakit / toplam * 100m) : 0;
            int oranKart = toplam > 0m ? (int)Math.Round(kart / toplam * 100m) : 0;
            decimal ortalama = adet > 0 ? Math.Round(toplam / adet, 2) : 0m;

            kpiToplam.Ayarla("Toplam Tahsilat", Tema.Para(toplam), "Bugün: " + Tema.Para(bugun), IkonTipi.Para, Tema.Amber);
            kpiNakit.Ayarla("Nakit Tahsilat", Tema.Para(nakit), "Payı: %" + oranNakit, IkonTipi.Para, Tema.Yesil);
            kpiKart.Ayarla("Kart Tahsilat", Tema.Para(kart), "Payı: %" + oranKart, IkonTipi.Odeme, Tema.Mavi);
            kpiAdet.Ayarla("Ödeme Adedi", adet + " işlem", "Ortalama: " + Tema.Para(ortalama), IkonTipi.Fis, Tema.Turuncu);

            int cNakit = 0, cKart = 0;
            if (odemeTablosu != null)
            {
                foreach (DataRow satir in odemeTablosu.Rows)
                {
                    string tur = Tema.MetinAl(satir["OdemeTuru"]);
                    if (tur == "Nakit") cNakit++;
                    else if (tur == "Kart") cKart++;
                }
            }
            btnTumu.Text = "Tümü (" + adet + ")";
            btnNakit.Text = "Nakit (" + cNakit + ")";
            btnKart.Text = "Kart (" + cKart + ")";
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
            string aramaIfade = string.Empty;
            string q = RowFilterKacis(arama.Metin);
            if (q.Length > 0)
            {
                List<string> parcalar = new List<string>();
                parcalar.Add("OdemeTuru LIKE '%" + q + "%'");
                int sayi;
                if (int.TryParse(q, out sayi))
                {
                    parcalar.Add("OdemeID = " + sayi);
                    parcalar.Add("SiparisID = " + sayi);
                    parcalar.Add("MasaNo = " + sayi);
                }
                aramaIfade = "(" + string.Join(" OR ", parcalar.ToArray()) + ")";
            }
            switch (filtre)
            {
                case "Nakit": durumIfade = "OdemeTuru = 'Nakit'"; break;
                case "Kart": durumIfade = "OdemeTuru = 'Kart'"; break;
                default: durumIfade = string.Empty; break;
            }
            if (durumIfade.Length > 0 && aramaIfade.Length > 0) return durumIfade + " AND " + aramaIfade;
            if (durumIfade.Length > 0) return durumIfade;
            return aramaIfade;
        }

        private void ChipleriIsaretle()
        {
            btnTumu.Tur = filtre == "Tümü" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnNakit.Tur = filtre == "Nakit" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnKart.Tur = filtre == "Kart" ? ButonTuru.Koyu : ButonTuru.Ikincil;
            btnTumu.Invalidate();
            btnNakit.Invalidate();
            btnKart.Invalidate();
        }

        private void FiltreSec(string yeni)
        {
            if (filtre == yeni)
            {
                ChipleriIsaretle();
                return;
            }
            filtre = yeni;
            ChipleriIsaretle();
            FiltreyiUygula();
        }

        private void FiltreyiUygula()
        {
            if (gorunum == null) return;
            int? eski = seciliOdemeID;
            yukleniyor = true;
            try
            {
                gorunum.RowFilter = FiltreIfadesi();
            }
            finally
            {
                yukleniyor = false;
            }
            if (eski.HasValue && GorunurSatirBul(eski.Value) != null) OdemeSec(eski.Value, false);
            else IlkSatiriSec();
        }

        private DataGridViewRow GorunurSatirBul(int odemeID)
        {
            foreach (DataGridViewRow satir in grid.Rows)
            {
                DataRowView rv = satir.DataBoundItem as DataRowView;
                if (rv != null && Convert.ToInt32(rv["OdemeID"]) == odemeID) return satir;
            }
            return null;
        }

        private void OdemeSec(int odemeID, bool filtreDegistir)
        {
            DataGridViewRow satir = GorunurSatirBul(odemeID);
            if (satir == null && filtreDegistir)
            {
                filtre = "Tümü";
                ChipleriIsaretle();
                yukleniyor = true;
                try
                {
                    gorunum.RowFilter = FiltreIfadesi();
                }
                finally
                {
                    yukleniyor = false;
                }
                satir = GorunurSatirBul(odemeID);
            }
            if (satir == null)
            {
                IlkSatiriSec();
                return;
            }
            yukleniyor = true;
            try
            {
                grid.ClearSelection();
                grid.CurrentCell = satir.Cells[0];
                satir.Selected = true;
                try { grid.FirstDisplayedScrollingRowIndex = satir.Index; } catch { }
            }
            finally
            {
                yukleniyor = false;
            }
            seciliOdemeID = odemeID;
            ButonDurumlariniGuncelle();
        }

        private void IlkSatiriSec()
        {
            if (grid.Rows.Count == 0)
            {
                seciliOdemeID = null;
                ButonDurumlariniGuncelle();
                return;
            }
            DataGridViewRow satir = grid.Rows[0];
            yukleniyor = true;
            try
            {
                grid.ClearSelection();
                grid.CurrentCell = satir.Cells[0];
                satir.Selected = true;
                try { grid.FirstDisplayedScrollingRowIndex = 0; } catch { }
            }
            finally
            {
                yukleniyor = false;
            }
            DataRowView rv = satir.DataBoundItem as DataRowView;
            seciliOdemeID = rv != null ? (int?)Convert.ToInt32(rv["OdemeID"]) : null;
            ButonDurumlariniGuncelle();
        }

        private void SecimDegisti()
        {
            if (yukleniyor) return;
            if (grid.SelectedRows.Count == 0)
            {
                seciliOdemeID = null;
                ButonDurumlariniGuncelle();
                return;
            }
            DataRowView rv = grid.SelectedRows[0].DataBoundItem as DataRowView;
            seciliOdemeID = rv != null ? (int?)Convert.ToInt32(rv["OdemeID"]) : null;
            ButonDurumlariniGuncelle();
        }

        private void ButonDurumlariniGuncelle()
        {
            bool var = seciliOdemeID.HasValue;
            btnFis.Enabled = var;
            btnTur.Enabled = var;
            btnSil.Enabled = var;
        }

        private DataRowView SeciliSatir()
        {
            if (!seciliOdemeID.HasValue) return null;
            DataGridViewRow satir = GorunurSatirBul(seciliOdemeID.Value);
            return satir != null ? satir.DataBoundItem as DataRowView : null;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string kolon = grid.Columns[e.ColumnIndex].Name;
            if (kolon == "kol_MasaNo" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = "Masa " + e.Value;
                e.FormattingApplied = true;
            }
            else if (kolon == "kol_SiparisID" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = "#" + e.Value;
                e.FormattingApplied = true;
            }
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "kol_OdemeTuru")
            {
                Tema.DurumPiliCiz(e, Convert.ToString(e.Value));
            }
        }

        private void BtnFis_Click(object sender, EventArgs e)
        {
            DataRowView satir = SeciliSatir();
            if (satir == null) return;
            int siparisID = Convert.ToInt32(satir["SiparisID"]);
            using (FormFis fis = new FormFis(siparisID))
            {
                fis.ShowDialog(FindForm());
            }
        }

        private void BtnTur_Click(object sender, EventArgs e)
        {
            DataRowView satir = SeciliSatir();
            if (satir == null) return;
            int odemeID = Convert.ToInt32(satir["OdemeID"]);
            string mevcut = Tema.MetinAl(satir["OdemeTuru"]);
            string yeni = mevcut == "Nakit" ? "Kart" : "Nakit";
            string onay = "Ödeme #" + odemeID + " türü değiştirilsin mi?\n\n" +
                          "Mevcut tür : " + mevcut + "\n" +
                          "Yeni tür    : " + yeni + "\n" +
                          "Tutar        : " + Tema.Para(Tema.Ondalik(satir["Tutar"])) + "\n\n" +
                          "Tutar ve sipariş durumu değişmez.";
            if (!Mesajlar.Onay(FindForm(), onay, "Ödeme Türü Değişikliği")) return;
            try
            {
                Islemler.OdemeTuruGuncelle(odemeID, yeni);
                Mesajlar.Bilgi(FindForm(), "Ödeme #" + odemeID + " türü '" + yeni + "' olarak güncellendi.", "Ödeme Türü Değişti");
                OdemeleriYukle(odemeID);
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Ödeme türü değiştirilemedi.", ex);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            DataRowView satir = SeciliSatir();
            if (satir == null) return;
            int odemeID = Convert.ToInt32(satir["OdemeID"]);
            int siparisID = Convert.ToInt32(satir["SiparisID"]);
            int masaNo = Convert.ToInt32(satir["MasaNo"]);
            string tur = Tema.MetinAl(satir["OdemeTuru"]);
            decimal tutar = Tema.Ondalik(satir["Tutar"]);
            string onay = "Ödeme #" + odemeID + " silinsin mi?\n\n" +
                          "Sipariş : #" + siparisID + "  ·  Masa " + masaNo + "\n" +
                          "Tutar    : " + Tema.Para(tutar) + " (" + tur + ")\n\n" +
                          "Bu işlem geri alma amaçlıdır:\n" +
                          "• Ödeme kaydı silinir.\n" +
                          "• Sipariş yeniden 'Açık' duruma alınır.\n" +
                          "• Masa yeniden 'Dolu' olur; dilerseniz tekrar ödeme alabilirsiniz.";
            if (!Mesajlar.Onay(FindForm(), onay, "Ödemeyi Silme Onayı (Geri Al)")) return;
            try
            {
                Islemler.OdemeSil(odemeID);
                seciliOdemeID = null;
                OdemeleriYukle(null);
                Mesajlar.Bilgi(FindForm(), "Ödeme #" + odemeID + " silindi. Sipariş #" + siparisID + " yeniden açıldı; Masa " + masaNo + " 'Dolu' durumuna alındı.", "Ödeme Silindi (Geri Alındı)");
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(FindForm(), "Ödeme silinemedi.", ex);
                Yenile();
            }
        }
    }
}
