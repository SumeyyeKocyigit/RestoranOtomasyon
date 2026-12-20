using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    public partial class Form1 : Form
    {
        private readonly RestoranDataSet dataSet = new RestoranDataSet();
        private readonly RestoranDataSetTableAdapters.UrunlerTableAdapter urunAdapter =
            new RestoranDataSetTableAdapters.UrunlerTableAdapter();
        private readonly RestoranDataSetTableAdapters.KategorilerTableAdapter kategoriAdapter =
            new RestoranDataSetTableAdapters.KategorilerTableAdapter();

        public Form1()
        {
            InitializeComponent();
            Tema.IkonUygula(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYukle();
            GridAyarlari();
        }

        private void VerileriYukle()
        {
            try
            {
                kategoriAdapter.Fill(dataSet.Kategoriler);
                urunAdapter.Fill(dataSet.Urunler);

                cmbkategori.DisplayMember = "KategoriAdi";
                cmbkategori.ValueMember = "KategoriID";
                cmbkategori.DataSource = dataSet.Kategoriler;

                dgvurunler.DataSource = dataSet.Urunler;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanına bağlanırken hata oluştu:\n" + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GridAyarlari()
        {
            dgvurunler.AutoGenerateColumns = true;
            dgvurunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvurunler.MultiSelect = false;
            dgvurunler.ReadOnly = true;
            dgvurunler.AllowUserToAddRows = false;
            dgvurunler.AllowUserToDeleteRows = false;
            dgvurunler.AllowUserToResizeRows = false;
            dgvurunler.RowHeadersVisible = false;
            dgvurunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvurunler.Columns["UrunID"] != null)
            {
                dgvurunler.Columns["UrunID"].HeaderText = "ID";
                dgvurunler.Columns["UrunID"].FillWeight = 40;
            }
            if (dgvurunler.Columns["UrunAdi"] != null)
                dgvurunler.Columns["UrunAdi"].HeaderText = "Ürün Adı";
            if (dgvurunler.Columns["Fiyat"] != null)
            {
                dgvurunler.Columns["Fiyat"].HeaderText = "Fiyat (TL)";
                dgvurunler.Columns["Fiyat"].DefaultCellStyle.Format = "N2";
                dgvurunler.Columns["Fiyat"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvurunler.Columns["Stok"] != null)
            {
                dgvurunler.Columns["Stok"].HeaderText = "Stok";
                dgvurunler.Columns["Stok"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvurunler.Columns["KategoriID"] != null)
                dgvurunler.Columns["KategoriID"].Visible = false;
            if (dgvurunler.Columns["KategoriAdi"] != null)
                dgvurunler.Columns["KategoriAdi"].HeaderText = "Kategori";
        }

        private void dgvurunler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvurunler.CurrentRow == null)
                return;

            DataRowView rowView = dgvurunler.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
                return;

            RestoranDataSet.UrunlerRow satir = rowView.Row as RestoranDataSet.UrunlerRow;
            if (satir == null)
                return;

            txtUrunID.Text = satir.UrunID.ToString();
            txturunadi.Text = satir.UrunAdi;
            txtfiyat.Text = satir.Fiyat.ToString("0.00");
            txtstok.Text = satir.Stok.ToString();
            cmbkategori.SelectedValue = satir.KategoriID;
        }

        private bool BilgileriAl(out string urunAdi, out decimal fiyat, out int stok, out int kategoriID)
        {
            urunAdi = txturunadi.Text.Trim();
            fiyat = 0;
            stok = 0;
            kategoriID = 0;

            if (string.IsNullOrWhiteSpace(urunAdi))
            {
                MessageBox.Show("Ürün adı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txturunadi.Focus();
                return false;
            }

            if (!FiyatOku(txtfiyat.Text, out fiyat) || fiyat < 0)
            {
                MessageBox.Show("Geçerli bir fiyat giriniz. Örnek: 120,50", "Hatalı Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfiyat.Focus();
                return false;
            }

            if (!int.TryParse(txtstok.Text.Trim(), out stok) || stok < 0)
            {
                MessageBox.Show("Geçerli bir stok adedi giriniz. Örnek: 25", "Hatalı Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtstok.Focus();
                return false;
            }

            if (cmbkategori.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir kategori seçiniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbkategori.Focus();
                return false;
            }

            kategoriID = Convert.ToInt32(cmbkategori.SelectedValue);
            return true;
        }

        private static bool FiyatOku(string metin, out decimal deger)
        {
            metin = metin.Trim();
            if (metin.Contains(","))
                return decimal.TryParse(metin, NumberStyles.Number, new CultureInfo("tr-TR"), out deger);

            return decimal.TryParse(metin, NumberStyles.Number, CultureInfo.InvariantCulture, out deger);
        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            string ad;
            decimal fiyat;
            int stok, kategoriID;

            if (!BilgileriAl(out ad, out fiyat, out stok, out kategoriID))
                return;

            try
            {
                RestoranDataSet.UrunlerRow yeni = dataSet.Urunler.NewUrunlerRow();
                yeni.UrunAdi = ad;
                yeni.Fiyat = fiyat;
                yeni.Stok = stok;
                yeni.KategoriID = kategoriID;
                yeni.KategoriAdi = cmbkategori.Text;

                dataSet.Urunler.AddUrunlerRow(yeni);
                urunAdapter.Update(dataSet.Urunler);

                UrunleriYenile();
                MessageBox.Show("Ürün başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Urunler.RejectChanges();
                MessageBox.Show("Ürün eklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunID.Text))
            {
                MessageBox.Show("Önce listeden güncellenecek ürünü seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad;
            decimal fiyat;
            int stok, kategoriID;

            if (!BilgileriAl(out ad, out fiyat, out stok, out kategoriID))
                return;

            try
            {
                int urunID = Convert.ToInt32(txtUrunID.Text);
                RestoranDataSet.UrunlerRow satir = dataSet.Urunler.FindByUrunID(urunID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili ürün bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                satir.UrunAdi = ad;
                satir.Fiyat = fiyat;
                satir.Stok = stok;
                satir.KategoriID = kategoriID;

                urunAdapter.Update(dataSet.Urunler);

                UrunleriYenile();
                MessageBox.Show("Ürün başarıyla güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Urunler.RejectChanges();
                MessageBox.Show("Ürün güncellenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunID.Text))
            {
                MessageBox.Show("Önce listeden silinecek ürünü seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int urunID = Convert.ToInt32(txtUrunID.Text);
                RestoranDataSet.UrunlerRow satir = dataSet.Urunler.FindByUrunID(urunID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili ürün bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult cevap = MessageBox.Show(
                    "'" + satir.UrunAdi + "' ürününü silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (cevap != DialogResult.Yes)
                    return;

                satir.Delete();
                urunAdapter.Update(dataSet.Urunler);

                UrunleriYenile();
                MessageBox.Show("Ürün başarıyla silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Urunler.RejectChanges();
                MessageBox.Show(
                    "Ürün silinemedi. Bu ürün siparişlerde kullanılıyor olabilir.\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btntemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void UrunleriYenile()
        {
            try
            {
                dataSet.Urunler.AcceptChanges();
                dataSet.Urunler.Clear();
                urunAdapter.Fill(dataSet.Urunler);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yenilenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Temizle();
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            using (Form2 kategoriler = new Form2())
            {
                kategoriler.ShowDialog();
            }

            dataSet.Kategoriler.AcceptChanges();
            dataSet.Kategoriler.Clear();
            dataSet.Urunler.AcceptChanges();
            dataSet.Urunler.Clear();

            VerileriYukle();
            GridAyarlari();
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            using (Form3 musteriler = new Form3())
            {
                musteriler.ShowDialog();
            }
        }

        private void btnCalisanlar_Click(object sender, EventArgs e)
        {
            using (Form4 calisanlar = new Form4())
            {
                calisanlar.ShowDialog();
            }
        }

        private void Temizle()
        {
            dgvurunler.ClearSelection();
            dgvurunler.CurrentCell = null;

            txtUrunID.Clear();
            txturunadi.Clear();
            txtfiyat.Clear();
            txtstok.Clear();
            cmbkategori.SelectedIndex = -1;
        }

        private void dgvurunler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
