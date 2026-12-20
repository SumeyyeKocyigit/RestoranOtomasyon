using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    internal class FormSiparisYeni : Form
    {
        private readonly ComboBox cboMasa = new ComboBox();
        private readonly ComboBox cboGarson = new ComboBox();
        private readonly ComboBox cboMusteri = new ComboBox();
        private readonly TemaButon btnKaydet = new TemaButon();
        private readonly TemaButon btnVazgec = new TemaButon();
        private readonly int? onMasaID;

        public int YeniSiparisID { get; private set; }
        public int MasaNo { get; private set; }

        public FormSiparisYeni(int? masaID)
        {
            onMasaID = masaID;
            Text = "Yeni Sipariş";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(468, 430);
            BackColor = Tema.GirisArka;
            Font = Tema.FontNormal;
            Tema.IkonUygula(this);

            Controls.Add(Tema.Etiket("Yeni Sipariş Aç", Tema.Yazi(14F, FontStyle.Bold), Tema.Metin, 24, 18));
            Controls.Add(Tema.Etiket("Boş bir masa ve görevli garson seçerek siparişi başlatın.", Tema.FontKucuk, Tema.MetinIkincil, 26, 48));

            Controls.Add(Tema.Etiket("Masa", Tema.FontKucukKalin, Tema.Metin, 26, 86));
            cboMasa.Name = "cboMasa";
            cboMasa.Font = Tema.FontGiris;
            cboMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMasa.Location = new Point(26, 108);
            cboMasa.Size = new Size(416, 28);
            cboMasa.MaxDropDownItems = 12;

            Controls.Add(Tema.Etiket("Görevli Garson", Tema.FontKucukKalin, Tema.Metin, 26, 146));
            cboGarson.Name = "cboGarson";
            cboGarson.Font = Tema.FontGiris;
            cboGarson.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGarson.Location = new Point(26, 168);
            cboGarson.Size = new Size(416, 28);

            Controls.Add(Tema.Etiket("Müşteri (isteğe bağlı)", Tema.FontKucukKalin, Tema.Metin, 26, 206));
            cboMusteri.Name = "cboMusteri";
            cboMusteri.Font = Tema.FontGiris;
            cboMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMusteri.Location = new Point(26, 228);
            cboMusteri.Size = new Size(416, 28);

            Label bilgi = new Label();
            bilgi.Text = "Sipariş açıldığında masa 'Dolu' duruma geçer. Ürünleri sipariş detayındaki ürün listesinden ekleyebilirsiniz.";
            bilgi.Font = Tema.FontKucuk;
            bilgi.ForeColor = Tema.MetinIkincil;
            bilgi.BackColor = Color.FromArgb(238, 242, 247);
            bilgi.AutoSize = false;
            bilgi.Location = new Point(26, 274);
            bilgi.Size = new Size(416, 50);
            bilgi.Padding = new Padding(10, 0, 10, 0);
            bilgi.TextAlign = ContentAlignment.MiddleLeft;

            btnVazgec.Text = "Vazgeç";
            btnVazgec.Tur = ButonTuru.Ikincil;
            btnVazgec.Location = new Point(216, 366);
            btnVazgec.Size = new Size(100, 38);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.DialogResult = DialogResult.Cancel;

            btnKaydet.Text = "Siparişi Aç";
            btnKaydet.Tur = ButonTuru.Birincil;
            btnKaydet.Ikon = IkonTipi.Onay;
            btnKaydet.Location = new Point(324, 366);
            btnKaydet.Size = new Size(118, 38);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Click += BtnKaydet_Click;

            Controls.Add(cboMasa);
            Controls.Add(cboGarson);
            Controls.Add(cboMusteri);
            Controls.Add(bilgi);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);

            AcceptButton = btnKaydet;
            CancelButton = btnVazgec;

            Load += delegate { VerileriYukle(); };
        }

        private void VerileriYukle()
        {
            try
            {
                DataTable masalar = Veri.Tablo("sp_MasaRead");
                DataTable siparisler = Veri.Tablo("sp_SiparisRead");
                DataTable calisanlar = Veri.Tablo("sp_CalisanRead");
                DataTable musteriler = Veri.Tablo("sp_MusteriRead");

                DataTable bosMasalar = new DataTable("BosMasalar");
                bosMasalar.Columns.Add("ID", typeof(int));
                bosMasalar.Columns.Add("MasaNo", typeof(int));
                bosMasalar.Columns.Add("Gosterim", typeof(string));
                int secilecekMasa = -1;
                foreach (DataRow masa in masalar.Rows)
                {
                    int masaID = Convert.ToInt32(masa["MasaID"]);
                    bool acikVar = false;
                    foreach (DataRow siparis in siparisler.Rows)
                    {
                        if (Convert.ToInt32(siparis["MasaID"]) == masaID && Tema.MetinAl(siparis["Durum"]) == "Açık")
                        {
                            acikVar = true;
                            break;
                        }
                    }
                    if (acikVar) continue;
                    int masaNo = Convert.ToInt32(masa["MasaNo"]);
                    bosMasalar.Rows.Add(masaID, masaNo, "Masa " + masaNo + "  ·  " + Convert.ToInt32(masa["Kapasite"]) + " kişilik");
                    if (onMasaID.HasValue && masaID == onMasaID.Value) secilecekMasa = masaID;
                }
                cboMasa.DisplayMember = "Gosterim";
                cboMasa.ValueMember = "ID";
                cboMasa.DataSource = bosMasalar;
                if (secilecekMasa > 0) cboMasa.SelectedValue = secilecekMasa;

                DataTable garsonlar = new DataTable("Garsonlar");
                garsonlar.Columns.Add("ID", typeof(int));
                garsonlar.Columns.Add("Gosterim", typeof(string));
                foreach (DataRow calisan in calisanlar.Rows)
                {
                    if (Tema.MetinAl(calisan["Gorev"]) != "Garson") continue;
                    garsonlar.Rows.Add(Convert.ToInt32(calisan["CalisanID"]), Tema.MetinAl(calisan["Ad"]) + " " + Tema.MetinAl(calisan["Soyad"]));
                }
                cboGarson.DisplayMember = "Gosterim";
                cboGarson.ValueMember = "ID";
                cboGarson.DataSource = garsonlar;

                DataTable musteriKopya = new DataTable("MusteriSecim");
                musteriKopya.Columns.Add("ID", typeof(object));
                musteriKopya.Columns.Add("Gosterim", typeof(string));
                musteriKopya.Rows.Add(DBNull.Value, "Misafir (Müşteri seçilmedi)");
                foreach (DataRow musteri in musteriler.Rows)
                {
                    string ad = Tema.MetinAl(musteri["Ad"]) + " " + Tema.MetinAl(musteri["Soyad"]);
                    string telefon = Tema.MetinAl(musteri["Telefon"]);
                    musteriKopya.Rows.Add(Convert.ToInt32(musteri["MusteriID"]), telefon.Length > 0 ? ad + "  ·  " + telefon : ad);
                }
                cboMusteri.DisplayMember = "Gosterim";
                cboMusteri.ValueMember = "ID";
                cboMusteri.DataSource = musteriKopya;
                cboMusteri.SelectedIndex = 0;

                btnKaydet.Enabled = bosMasalar.Rows.Count > 0 && garsonlar.Rows.Count > 0;
                if (bosMasalar.Rows.Count == 0)
                {
                    Mesajlar.Uyari(this, "Şu anda boş masa bulunmuyor. Yeni sipariş açmak için önce bir masayı boşaltmalısınız (ödeme alın veya siparişi iptal edin).", "Boş Masa Yok");
                }
                else if (garsonlar.Rows.Count == 0)
                {
                    Mesajlar.Uyari(this, "Görevi 'Garson' olan çalışan bulunmuyor. Çalışanlar ekranından en az bir garson tanımlayınız.", "Garson Bulunamadı");
                }
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(this, "Sipariş formu verileri yüklenemedi.", ex);
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cboMasa.SelectedValue == null)
            {
                Mesajlar.Uyari(this, "Lütfen bir masa seçiniz.", "Eksik Bilgi");
                cboMasa.Focus();
                return;
            }
            if (cboGarson.SelectedValue == null)
            {
                Mesajlar.Uyari(this, "Lütfen görevli garsonu seçiniz.", "Eksik Bilgi");
                cboGarson.Focus();
                return;
            }

            int masaID = Convert.ToInt32(cboMasa.SelectedValue);
            int calisanID = Convert.ToInt32(cboGarson.SelectedValue);
            int? musteriID = null;
            if (cboMusteri.SelectedValue != null && cboMusteri.SelectedValue != DBNull.Value)
            {
                musteriID = Convert.ToInt32(cboMusteri.SelectedValue);
            }

            try
            {
                btnKaydet.Enabled = false;
                YeniSiparisID = Islemler.YeniSiparis(masaID, calisanID, musteriID);
                DataRowView secili = cboMasa.SelectedItem as DataRowView;
                MasaNo = secili != null ? Convert.ToInt32(secili["MasaNo"]) : 0;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                btnKaydet.Enabled = true;
                Mesajlar.Hata(this, "Sipariş açılamadı.", ex);
                VerileriYukle();
            }
        }
    }
}
