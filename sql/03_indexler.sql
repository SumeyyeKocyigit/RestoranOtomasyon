
USE RestoranOtomasyon;
GO

CREATE NONCLUSTERED INDEX IX_Kategoriler_Aktif_KategoriAdi
    ON Kategoriler (Aktif, KategoriAdi);
CREATE NONCLUSTERED INDEX IX_Kategoriler_Aciklama
    ON Kategoriler (Aciklama);
CREATE NONCLUSTERED INDEX IX_Kategoriler_AktifOlanlar
    ON Kategoriler (KategoriAdi) WHERE Aktif = 1;
GO

CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi
    ON Urunler (UrunAdi);
CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID_Fiyat
    ON Urunler (KategoriID, Fiyat);
CREATE NONCLUSTERED INDEX IX_Urunler_Fiyat
    ON Urunler (Fiyat) INCLUDE (UrunAdi);
CREATE NONCLUSTERED INDEX IX_Urunler_Stok
    ON Urunler (Stok) INCLUDE (UrunAdi);
GO

CREATE NONCLUSTERED INDEX IX_Masalar_Durum_Kapasite
    ON Masalar (Durum, Kapasite);
CREATE NONCLUSTERED INDEX IX_Masalar_Kapasite
    ON Masalar (Kapasite);
CREATE NONCLUSTERED INDEX IX_Masalar_Dolu
    ON Masalar (MasaNo) WHERE Durum = N'Dolu';
GO

CREATE NONCLUSTERED INDEX IX_Musteriler_Telefon
    ON Musteriler (Telefon);
CREATE NONCLUSTERED INDEX IX_Musteriler_Ad_Soyad
    ON Musteriler (Ad, Soyad) INCLUDE (Telefon);
CREATE NONCLUSTERED INDEX IX_Musteriler_Soyad
    ON Musteriler (Soyad);
GO

CREATE NONCLUSTERED INDEX IX_Calisanlar_Gorev_Soyad
    ON Calisanlar (Gorev, Soyad) INCLUDE (Ad);
CREATE NONCLUSTERED INDEX IX_Calisanlar_Soyad_Ad
    ON Calisanlar (Soyad, Ad);
CREATE NONCLUSTERED INDEX IX_Calisanlar_Ad
    ON Calisanlar (Ad);
GO

CREATE NONCLUSTERED INDEX IX_Siparisler_Tarih_Ciro
    ON Siparisler (Tarih) INCLUDE (ToplamTutar, Durum);
CREATE NONCLUSTERED INDEX IX_Siparisler_MusteriID
    ON Siparisler (MusteriID);
CREATE NONCLUSTERED INDEX IX_Siparisler_CalisanID
    ON Siparisler (CalisanID);
CREATE NONCLUSTERED INDEX IX_Siparisler_MasaID_Durum
    ON Siparisler (MasaID, Durum);
CREATE NONCLUSTERED INDEX IX_Siparisler_Durum
    ON Siparisler (Durum);
GO

CREATE NONCLUSTERED INDEX IX_SiparisDetay_SiparisID_UrunID
    ON SiparisDetay (SiparisID, UrunID);
CREATE NONCLUSTERED INDEX IX_SiparisDetay_UrunID
    ON SiparisDetay (UrunID) INCLUDE (Adet, BirimFiyat);
CREATE NONCLUSTERED INDEX IX_SiparisDetay_BirimFiyat
    ON SiparisDetay (BirimFiyat);
CREATE NONCLUSTERED INDEX IX_SiparisDetay_Adet
    ON SiparisDetay (Adet);
GO

CREATE NONCLUSTERED INDEX IX_Odemeler_SiparisID
    ON Odemeler (SiparisID);
CREATE NONCLUSTERED INDEX IX_Odemeler_Tarih_Tur
    ON Odemeler (OdemeTarihi, OdemeTuru) INCLUDE (Tutar);
CREATE NONCLUSTERED INDEX IX_Odemeler_Tutar
    ON Odemeler (Tutar);
CREATE NONCLUSTERED INDEX IX_Odemeler_OdemeTuru
    ON Odemeler (OdemeTuru);
GO

CREATE NONCLUSTERED INDEX IX_UrunLog_UrunID
    ON UrunLog (UrunID);
CREATE NONCLUSTERED INDEX IX_UrunLog_IslemTarihi
    ON UrunLog (IslemTarihi) INCLUDE (Islem);
CREATE NONCLUSTERED INDEX IX_UrunLog_Islem_Tarih
    ON UrunLog (Islem, IslemTarihi);
GO