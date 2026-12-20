using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Restoran_Otomasyonu
{
    public partial class Form4 : Form
    {
        private readonly RestoranDataSet dataSet = new RestoranDataSet();
        private readonly RestoranDataSetTableAdapters.CalisanlarTableAdapter calisanAdapter =
            new RestoranDataSetTableAdapters.CalisanlarTableAdapter();

        public Form4()
        {
            InitializeComponent();
            Tema.IkonUygula(this);
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            CalisanlariYukle();
            GridAyarlari();
        }

        private void CalisanlariYukle()
        {
            try
            {
                calisanAdapter.Fill(dataSet.Calisanlar);
                dgvcalisanlar.DataSource = dataSet.Calisanlar;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Çalışanlar yüklenirken hata oluştu:\n" + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GridAyarlari()
        {
            dgvcalisanlar.AutoGenerateColumns = true;
            dgvcalisanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvcalisanlar.MultiSelect = false;
            dgvcalisanlar.ReadOnly = true;
            dgvcalisanlar.AllowUserToAddRows = false;
            dgvcalisanlar.AllowUserToDeleteRows = false;
            dgvcalisanlar.AllowUserToResizeRows = false;
            dgvcalisanlar.RowHeadersVisible = false;
            dgvcalisanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvcalisanlar.Columns["CalisanID"] != null)
            {
                dgvcalisanlar.Columns["CalisanID"].HeaderText = "ID";
                dgvcalisanlar.Columns["CalisanID"].FillWeight = 40;
            }
            if (dgvcalisanlar.Columns["Ad"] != null)
                dgvcalisanlar.Columns["Ad"].HeaderText = "Ad";
            if (dgvcalisanlar.Columns["Soyad"] != null)
                dgvcalisanlar.Columns["Soyad"].HeaderText = "Soyad";
            if (dgvcalisanlar.Columns["Gorev"] != null)
                dgvcalisanlar.Columns["Gorev"].HeaderText = "Görev";
        }

        private void dgvcalisanlar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvcalisanlar.CurrentRow == null)
                return;

            DataRowView rowView = dgvcalisanlar.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
                return;

            RestoranDataSet.CalisanlarRow satir = rowView.Row as RestoranDataSet.CalisanlarRow;
            if (satir == null)
                return;

            txtCalisanID.Text = satir.CalisanID.ToString();
            txtad.Text = satir.Ad;
            txtsoyad.Text = satir.Soyad;
            txtgorev.Text = satir.Gorev;
        }

        private bool BilgileriAl(out string ad, out string soyad, out string gorev)
        {
            ad = txtad.Text.Trim();
            soyad = txtsoyad.Text.Trim();
            gorev = txtgorev.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Çalışan adı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtad.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(soyad))
            {
                MessageBox.Show("Çalışan soyadı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsoyad.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(gorev))
            {
                MessageBox.Show("Çalışan görevi boş olamaz. Örnek: Şef, Müdür, Kasiyer, Garson.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtgorev.Focus();
                return false;
            }

            return true;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string ad, soyad, gorev;

            if (!BilgileriAl(out ad, out soyad, out gorev))
                return;

            try
            {
                RestoranDataSet.CalisanlarRow yeni = dataSet.Calisanlar.NewCalisanlarRow();
                yeni.Ad = ad;
                yeni.Soyad = soyad;
                yeni.Gorev = gorev;

                dataSet.Calisanlar.AddCalisanlarRow(yeni);
                calisanAdapter.Update(dataSet.Calisanlar);

                CalisanlariYenile();
                MessageBox.Show("Çalışan başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Calisanlar.RejectChanges();
                MessageBox.Show("Çalışan eklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCalisanID.Text))
            {
                MessageBox.Show("Önce listeden güncellenecek çalışanı seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad, soyad, gorev;

            if (!BilgileriAl(out ad, out soyad, out gorev))
                return;

            try
            {
                int calisanID = Convert.ToInt32(txtCalisanID.Text);
                RestoranDataSet.CalisanlarRow satir = dataSet.Calisanlar.FindByCalisanID(calisanID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili çalışan bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                satir.Ad = ad;
                satir.Soyad = soyad;
                satir.Gorev = gorev;

                calisanAdapter.Update(dataSet.Calisanlar);

                CalisanlariYenile();
                MessageBox.Show("Çalışan başarıyla güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                dataSet.Calisanlar.RejectChanges();
                MessageBox.Show("Çalışan güncellenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCalisanID.Text))
            {
                MessageBox.Show("Önce listeden silinecek çalışanı seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int calisanID = Convert.ToInt32(txtCalisanID.Text);
                RestoranDataSet.CalisanlarRow satir = dataSet.Calisanlar.FindByCalisanID(calisanID);

                if (satir == null)
                {
                    MessageBox.Show("Seçili çalışan bulunamadı. Listeyi yenileyip tekrar deneyiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult cevap = MessageBox.Show(
                    "'" + satir.Ad + " " + satir.Soyad + "' adlı çalışanı silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (cevap != DialogResult.Yes)
                    return;

                satir.Delete();
                calisanAdapter.Update(dataSet.Calisanlar);

                CalisanlariYenile();
                MessageBox.Show("Çalışan başarıyla silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) when (ex.Number == 50012)
            {
                dataSet.Calisanlar.RejectChanges();
                CalisanlariYenile();
                MessageBox.Show(
                    "Bu çalışanın siparişi bulunduğu için silinemez.\n\n" +
                    "Silebilmek için önce bu çalışana ait siparişlerin silinmesi veya başka bir çalışana aktarılması gerekir.",
                    "Silinemez",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                dataSet.Calisanlar.RejectChanges();
                MessageBox.Show("Çalışan silinirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btntemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void CalisanlariYenile()
        {
            try
            {
                dataSet.Calisanlar.AcceptChanges();
                dataSet.Calisanlar.Clear();
                calisanAdapter.Fill(dataSet.Calisanlar);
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
            dgvcalisanlar.ClearSelection();
            dgvcalisanlar.CurrentCell = null;

            txtCalisanID.Clear();
            txtad.Clear();
            txtsoyad.Clear();
            txtgorev.Clear();
        }
    }
}
