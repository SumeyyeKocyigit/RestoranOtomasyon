using System;
using System.Data;
using System.Data.SqlClient;

namespace Restoran_Otomasyonu
{
    internal static class Veri
    {
        public static string BaglantiMetni
        {
            get { return Properties.Settings.Default.RestoranOtomasyonConnectionString; }
        }

        public static bool BaglantiTest(out string hata)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiMetni))
                {
                    baglanti.Open();
                }
                hata = null;
                return true;
            }
            catch (Exception ex)
            {
                hata = ex.Message;
                return false;
            }
        }

        public static DataTable Tablo(string prosedur, params SqlParameter[] parametreler)
        {
            DataTable tablo = new DataTable(string.IsNullOrWhiteSpace(prosedur) ? "Sonuc" : prosedur);
            using (SqlConnection baglanti = new SqlConnection(BaglantiMetni))
            using (SqlCommand komut = new SqlCommand(prosedur, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                komut.CommandTimeout = 20;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }
                using (SqlDataAdapter adaptor = new SqlDataAdapter(komut))
                {
                    adaptor.Fill(tablo);
                }
            }
            if (string.IsNullOrWhiteSpace(tablo.TableName))
            {
                tablo.TableName = "Sonuc";
            }
            return tablo;
        }

        public static object Deger(string prosedur, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiMetni))
            using (SqlCommand komut = new SqlCommand(prosedur, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                komut.CommandTimeout = 20;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }
                baglanti.Open();
                object sonuc = komut.ExecuteScalar();
                return sonuc == DBNull.Value ? null : sonuc;
            }
        }

        public static int Calistir(string prosedur, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiMetni))
            using (SqlCommand komut = new SqlCommand(prosedur, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                komut.CommandTimeout = 20;
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }
                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }

        public static SqlParameter P(string ad, SqlDbType tip, object deger, int uzunluk = 0)
        {
            SqlParameter parametre = new SqlParameter(ad, tip);
            if (uzunluk > 0) parametre.Size = uzunluk;
            parametre.Value = deger ?? DBNull.Value;
            return parametre;
        }

        public static SqlParameter Int(string ad, object deger)
        {
            return P(ad, SqlDbType.Int, deger);
        }

        public static SqlParameter NVarChar(string ad, int uzunluk, object deger)
        {
            return P(ad, SqlDbType.NVarChar, deger, uzunluk);
        }

        public static SqlParameter Dec(string ad, decimal? deger)
        {
            SqlParameter parametre = new SqlParameter(ad, SqlDbType.Decimal);
            parametre.Precision = 10;
            parametre.Scale = 2;
            parametre.Value = deger.HasValue ? (object)deger.Value : DBNull.Value;
            return parametre;
        }

        public static SqlParameter Bit(string ad, bool deger)
        {
            return P(ad, SqlDbType.Bit, deger);
        }

        public static string KullaniciMesaji(Exception ex)
        {
            SqlException sql = ex as SqlException;
            if (sql == null)
            {
                return ex.Message;
            }

            foreach (SqlError hata in sql.Errors)
            {
                string ozel = OzelMesaj(hata.Number);
                if (ozel != null) return ozel;
            }

            string mesaj = sql.Message ?? string.Empty;
            if (sql.Number == 547 || sql.Number == 2601 || sql.Number == 2627
                || mesaj.IndexOf("CHECK constraint", StringComparison.OrdinalIgnoreCase) >= 0
                || mesaj.IndexOf("REFERENCE constraint", StringComparison.OrdinalIgnoreCase) >= 0
                || mesaj.IndexOf("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (sql.Number == 547 && mesaj.IndexOf("Stok", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Yeterli stok yok. Sipariş adedi mevcut stoktan fazla olamaz.";
                }
                if (mesaj.IndexOf("MasaNo", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Bu masa numarası zaten kayıtlı. Farklı bir masa numarası giriniz.";
                }
                if (mesaj.IndexOf("KategoriAdi", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Bu kategori adı zaten kayıtlı. Farklı bir ad giriniz.";
                }
                if (sql.Number == 547)
                {
                    return "İşlem, ilişkili kayıtlar nedeniyle tamamlanamadı. Kayıt başka bir yerde kullanılıyor olabilir.";
                }
                return "Bu kayıt zaten mevcut (tekrar eden değer).";
            }

            return "Veritabanı hatası: " + mesaj;
        }

        private static string OzelMesaj(int numara)
        {
            switch (numara)
            {
                case 50005:
                    return "Siparişi yalnızca görevi 'Garson' olan çalışan alabilir.";
                case 50006:
                    return "Ödenmiş veya iptal edilmiş siparişin içeriği değiştirilemez.";
                case 50009:
                    return "Ödeme tutarı sipariş toplamına eşit olmalı ve sipariş açık olmalıdır.";
                case 50011:
                    return "Siparişi bulunan masa silinemez.";
                case 50012:
                    return "Siparişi bulunan çalışan silinemez.";
                case 50013:
                    return "Sipariş bulunamadı. Listeyi yenileyip tekrar deneyiniz.";
                case 50014:
                    return "Bu işlem yalnızca açık siparişler için yapılabilir.";
                case 50015:
                    return "Yalnızca açık siparişler silinebilir.";
                case 50016:
                    return "Sipariş detayı bulunamadı. Listeyi yenileyip tekrar deneyiniz.";
                case 50017:
                    return "Ödeme bulunamadı. Listeyi yenileyip tekrar deneyiniz.";
                default:
                    return null;
            }
        }
    }

    internal static class Islemler
    {
        public static int YeniSiparis(int masaID, int calisanID, int? musteriID)
        {
            object sonuc = Veri.Deger("sp_SiparisCreate",
                Veri.Int("@MasaID", masaID),
                Veri.Int("@CalisanID", calisanID),
                Veri.Int("@MusteriID", musteriID));
            return Convert.ToInt32(sonuc);
        }

        public static void SiparisIptal(int siparisID)
        {
            Veri.Calistir("sp_SiparisCancel", Veri.Int("@SiparisID", siparisID));
        }

        public static void SiparisSil(int siparisID)
        {
            Veri.Calistir("sp_SiparisDelete", Veri.Int("@SiparisID", siparisID));
        }

        public static int DetayEkle(int siparisID, int urunID, int adet)
        {
            object sonuc = Veri.Deger("sp_SiparisDetayCreate",
                Veri.Int("@SiparisID", siparisID),
                Veri.Int("@UrunID", urunID),
                Veri.Int("@Adet", adet),
                Veri.Dec("@BirimFiyat", null));
            return Convert.ToInt32(sonuc);
        }

        public static void DetayGuncelle(int detayID, int adet)
        {
            Veri.Calistir("sp_SiparisDetayUpdate",
                Veri.Int("@DetayID", detayID),
                Veri.Int("@Adet", adet),
                Veri.Dec("@BirimFiyat", null));
        }

        public static void DetaySil(int detayID)
        {
            Veri.Calistir("sp_SiparisDetayDelete", Veri.Int("@DetayID", detayID));
        }

        public static int OdemeAl(int siparisID, string odemeTuru)
        {
            object sonuc = Veri.Deger("sp_OdemeCreate",
                Veri.Int("@SiparisID", siparisID),
                Veri.NVarChar("@OdemeTuru", 10, odemeTuru),
                Veri.Dec("@Tutar", null));
            return Convert.ToInt32(sonuc);
        }

        public static void OdemeTuruGuncelle(int odemeID, string yeniTur)
        {
            Veri.Calistir("sp_OdemeUpdate",
                Veri.Int("@OdemeID", odemeID),
                Veri.NVarChar("@OdemeTuru", 10, yeniTur),
                Veri.Dec("@Tutar", null));
        }

        public static void OdemeSil(int odemeID)
        {
            Veri.Calistir("sp_OdemeDelete", Veri.Int("@OdemeID", odemeID));
        }

        public static void MasaEkle(int masaNo, int kapasite)
        {
            Veri.Calistir("sp_MasaCreate",
                Veri.Int("@MasaNo", masaNo),
                Veri.Int("@Kapasite", kapasite),
                Veri.NVarChar("@Durum", 10, "Boş"));
        }

        public static void MasaGuncelle(int masaID, int masaNo, int kapasite, string durum)
        {
            Veri.Calistir("sp_MasaUpdate",
                Veri.Int("@MasaID", masaID),
                Veri.Int("@MasaNo", masaNo),
                Veri.Int("@Kapasite", kapasite),
                Veri.NVarChar("@Durum", 10, durum));
        }

        public static void MasaSil(int masaID)
        {
            Veri.Calistir("sp_MasaDelete", Veri.Int("@MasaID", masaID));
        }
    }
}
