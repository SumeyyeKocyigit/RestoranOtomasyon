using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    public partial class Form2 : Form
    {
        private readonly RestoranDataSet dataSet = new RestoranDataSet();
        private readonly RestoranDataSetTableAdapters.KategorilerTableAdapter kategoriAdapter =
            new RestoranDataSetTableAdapters.KategorilerTableAdapter();

        public Form2()
        {
            InitializeComponent();
            Tema.IkonUygula(this);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            KategorileriYukle();
            GridAyarlari();
        }

        private void KategorileriYukle()
        {
            try
            {
                kategoriAdapter.Fill(dataSet.Kategoriler);
                dgvkategoriler.DataSource = dataSet.Kategoriler;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategoriler yüklenirken hata oluştu:\n" + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GridAyarlari()
        {
            dgvkategoriler.AutoGenerateColumns = true;
            dgvkategoriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvkategoriler.MultiSelect = false;
            dgvkategoriler.ReadOnly = true;
            dgvkategoriler.AllowUserToAddRows = false;
            dgvkategoriler.AllowUserToDeleteRows = false;
            dgvkategoriler.AllowUserToResizeRows = false;
            dgvkategoriler.RowHeadersVisible = false;
            dgvkategoriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvkategoriler.Columns["KategoriID"] != null)
            {
                dgvkategoriler.Columns["KategoriID"].HeaderText = "ID";
                dgvkategoriler.Columns["KategoriID"].FillWeight = 40;
            }
            if (dgvkategoriler.Columns["KategoriAdi"] != null)
                dgvkategoriler.Columns["KategoriAdi"].HeaderText = "Kategori Adı";
            if (dgvkategoriler.Columns["Aciklama"] != null)
                dgvkategoriler.Columns["Aciklama"].HeaderText = "Açıklama";
            if (dgvkategoriler.Columns["Aktif"] != null)
                dgvkategoriler.Columns["Aktif"].HeaderText = "Aktif";
        }

        private void dgvkategoriler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvkategoriler.CurrentRow == null)
                return;

            DataRowView rowView = dgvkategoriler.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
                return;

            RestoranDataSet.KategorilerRow satir = rowView.Row as RestoranDataSet.KategorilerRow;
            if (satir == null)
                return;

            txtKategoriID.Text = satir.KategoriID.ToString();
            txtkategoriadi.Text = satir.KategoriAdi;
            txtaciklama.Text = satir.IsAciklamaNull() ? string.Empty : satir.Aciklama;
            chcaktif.Checked = satir.Aktif;
        }

        private bool BilgileriAl(out string kategoriAdi, out string aciklama, int haricKategoriID = 0)
        {
            kategoriAdi = txtkategoriadi.Text.Trim();
            aciklama = txtaciklama.Text.Trim();

            if (string.IsNullOrWhiteSpace(kategoriAdi))
            {
                MessageBox.Show("Kategori adı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtkategoriadi.Focus();
                return false;
            }

            string arananAd = kategoriAdi;
            bool ayniAdVar = dataSet.Kategoriler.Any(r =>
                r.KategoriID != haricKategoriID &&
                string.Equals(r.KategoriAdi, arananAd, StringComparison.OrdinalIgnoreCase));

            if (ayniAdVar)
            {
                MessageBox.Show(
                    "'" + kategoriAdi + "' adında bir kategori zaten var. Farklı bir ad giriniz.",
                    "Tekrarlanan Kategori",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtkategoriadi.Focus();
                return false;
            }

            if (aciklama.Length == 0)
                aciklama = null;

            return true;
        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            string ad, aciklama;

            if (!BilgileriAl(out ad, out aciklama))
                return;

            try
            {
                RestoranDataSet.KategorilerRow yeni = dataSet.Kategoriler.NewKategorilerRow();
                yeni.KategoriAdi = ad;
                if (aciklama == null)
                    yeni.SetAciklamaNull();
                else
                    yeni.Aciklama = aciklama;
                yeni.Aktif = true;

                dataSet.Kategoriler.AddKategorilerRow(yeni);
                kategoriAdapter.Update(dataSet.Kategoriler);

                KategorileriYenile();

                if (!chcaktif.Checked)
                {
                    RestoranDataSet.KategorilerRow eklenen = dataSet.Kategoriler
                        .Where(r => r.KategoriAdi == ad)
                        .OrderByDescending(r => r.KategoriID)
                        .FirstOrDefault();

                    if (eklenen != null)
                    {
                        eklenen.Aktif = false;
                        kategoriAdapter.Update(dataSet.Kategoriler);
                    }
                }

                Temizle();
                MessageBox.Show("Kategori başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Kategoriler.RejectChanges();
                MessageBox.Show("Kategori eklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriID.Text))
            {
                MessageBox.Show("Önce listeden güncellenecek kategoriyi seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kategoriID = Convert.ToInt32(txtKategoriID.Text);
            string ad, aciklama;

            if (!BilgileriAl(out ad, out aciklama, kategoriID))
                return;

            try
            {
                RestoranDataSet.KategorilerRow satir = dataSet.Kategoriler.FindByKategoriID(kategoriID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili kategori bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                satir.KategoriAdi = ad;
                if (aciklama == null)
                    satir.SetAciklamaNull();
                else
                    satir.Aciklama = aciklama;
                satir.Aktif = chcaktif.Checked;

                kategoriAdapter.Update(dataSet.Kategoriler);

                KategorileriYenile();
                MessageBox.Show("Kategori başarıyla güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Kategoriler.RejectChanges();
                MessageBox.Show("Kategori güncellenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriID.Text))
            {
                MessageBox.Show("Önce listeden silinecek kategoriyi seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int kategoriID = Convert.ToInt32(txtKategoriID.Text);
                RestoranDataSet.KategorilerRow satir = dataSet.Kategoriler.FindByKategoriID(kategoriID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili kategori bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult cevap = MessageBox.Show(
                    "'" + satir.KategoriAdi + "' kategorisini silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (cevap != DialogResult.Yes)
                    return;

                satir.Delete();
                kategoriAdapter.Update(dataSet.Kategoriler);

                KategorileriYenile();
                MessageBox.Show("Kategori başarıyla silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Kategoriler.RejectChanges();
                MessageBox.Show(
                    "Kategori silinemedi. Bu kategoriye bağlı ürünler olabilir.\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btntemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void KategorileriYenile()
        {
            try
            {
                dataSet.Kategoriler.AcceptChanges();
                dataSet.Kategoriler.Clear();
                kategoriAdapter.Fill(dataSet.Kategoriler);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yenilenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Temizle();
        }

        private void Temizle()
        {
            dgvkategoriler.ClearSelection();
            dgvkategoriler.CurrentCell = null;

            txtKategoriID.Clear();
            txtkategoriadi.Clear();
            txtaciklama.Clear();
            chcaktif.Checked = true;
        }

        private void dgvkategoriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
