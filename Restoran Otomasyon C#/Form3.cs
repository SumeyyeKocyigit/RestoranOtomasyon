using System;
using System.Data;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    public partial class Form3 : Form
    {
        private readonly RestoranDataSet dataSet = new RestoranDataSet();
        private readonly RestoranDataSetTableAdapters.MusterilerTableAdapter musteriAdapter =
            new RestoranDataSetTableAdapters.MusterilerTableAdapter();

        public Form3()
        {
            InitializeComponent();
            Tema.IkonUygula(this);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
            GridAyarlari();
        }

        private void MusterileriYukle()
        {
            try
            {
                musteriAdapter.Fill(dataSet.Musteriler);
                dgvmusteriler.DataSource = dataSet.Musteriler;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Müşteriler yüklenirken hata oluştu:\n" + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GridAyarlari()
        {
            dgvmusteriler.AutoGenerateColumns = true;
            dgvmusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvmusteriler.MultiSelect = false;
            dgvmusteriler.ReadOnly = true;
            dgvmusteriler.AllowUserToAddRows = false;
            dgvmusteriler.AllowUserToDeleteRows = false;
            dgvmusteriler.AllowUserToResizeRows = false;
            dgvmusteriler.RowHeadersVisible = false;
            dgvmusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvmusteriler.Columns["MusteriID"] != null)
            {
                dgvmusteriler.Columns["MusteriID"].HeaderText = "ID";
                dgvmusteriler.Columns["MusteriID"].FillWeight = 40;
            }
            if (dgvmusteriler.Columns["Ad"] != null)
                dgvmusteriler.Columns["Ad"].HeaderText = "Ad";
            if (dgvmusteriler.Columns["Soyad"] != null)
                dgvmusteriler.Columns["Soyad"].HeaderText = "Soyad";
            if (dgvmusteriler.Columns["Telefon"] != null)
                dgvmusteriler.Columns["Telefon"].HeaderText = "Telefon";
        }

        private void dgvmusteriler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvmusteriler.CurrentRow == null)
                return;

            DataRowView rowView = dgvmusteriler.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
                return;

            RestoranDataSet.MusterilerRow satir = rowView.Row as RestoranDataSet.MusterilerRow;
            if (satir == null)
                return;

            txtMusteriID.Text = satir.MusteriID.ToString();
            txtad.Text = satir.Ad;
            txtsoyad.Text = satir.Soyad;
            txttelefon.Text = satir.IsTelefonNull() ? string.Empty : satir.Telefon;
        }

        private bool BilgileriAl(out string ad, out string soyad, out string telefon)
        {
            ad = txtad.Text.Trim();
            soyad = txtsoyad.Text.Trim();
            telefon = txttelefon.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Müşteri adı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtad.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(soyad))
            {
                MessageBox.Show("Müşteri soyadı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsoyad.Focus();
                return false;
            }

            if (telefon.Length == 0)
                telefon = null;

            return true;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string ad, soyad, telefon;

            if (!BilgileriAl(out ad, out soyad, out telefon))
                return;

            try
            {
                RestoranDataSet.MusterilerRow yeni = dataSet.Musteriler.NewMusterilerRow();
                yeni.Ad = ad;
                yeni.Soyad = soyad;
                if (telefon == null)
                    yeni.SetTelefonNull();
                else
                    yeni.Telefon = telefon;

                dataSet.Musteriler.AddMusterilerRow(yeni);
                musteriAdapter.Update(dataSet.Musteriler);

                MusterileriYenile();
                MessageBox.Show("Müşteri başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Musteriler.RejectChanges();
                MessageBox.Show("Müşteri eklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriID.Text))
            {
                MessageBox.Show("Önce listeden güncellenecek müşteriyi seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad, soyad, telefon;

            if (!BilgileriAl(out ad, out soyad, out telefon))
                return;

            try
            {
                int musteriID = Convert.ToInt32(txtMusteriID.Text);
                RestoranDataSet.MusterilerRow satir = dataSet.Musteriler.FindByMusteriID(musteriID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili müşteri bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                satir.Ad = ad;
                satir.Soyad = soyad;
                if (telefon == null)
                    satir.SetTelefonNull();
                else
                    satir.Telefon = telefon;

                musteriAdapter.Update(dataSet.Musteriler);

                MusterileriYenile();
                MessageBox.Show("Müşteri başarıyla güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Musteriler.RejectChanges();
                MessageBox.Show("Müşteri güncellenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriID.Text))
            {
                MessageBox.Show("Önce listeden silinecek müşteriyi seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int musteriID = Convert.ToInt32(txtMusteriID.Text);
                RestoranDataSet.MusterilerRow satir = dataSet.Musteriler.FindByMusteriID(musteriID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili müşteri bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult cevap = MessageBox.Show(
                    "'" + satir.Ad + " " + satir.Soyad + "' adlı müşteriyi silmek istediğinize emin misiniz?\n\n" +
                    "Bu müşteriye ait siparişlerin müşteri bilgisi boş bırakılacak, siparişler silinmeyecektir.",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (cevap != DialogResult.Yes)
                    return;

                satir.Delete();
                musteriAdapter.Update(dataSet.Musteriler);

                MusterileriYenile();
                MessageBox.Show("Müşteri başarıyla silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Musteriler.RejectChanges();
                MessageBox.Show("Müşteri silinirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void MusterileriYenile()
        {
            try
            {
                dataSet.Musteriler.AcceptChanges();
                dataSet.Musteriler.Clear();
                musteriAdapter.Fill(dataSet.Musteriler);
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
            dgvmusteriler.ClearSelection();
            dgvmusteriler.CurrentCell = null;

            txtMusteriID.Clear();
            txtad.Clear();
            txtsoyad.Clear();
            txttelefon.Clear();
        }

        private void dgvmusteriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
