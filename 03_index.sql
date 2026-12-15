USE RestoranOtomasyon;
GO

CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID
    ON Urunler (KategoriID)
    INCLUDE (UrunAdi, Fiyat, Stok);

CREATE NONCLUSTERED INDEX IX_Urunler_Fiyat
    ON Urunler (Fiyat)
    INCLUDE (UrunAdi);
GO

CREATE NONCLUSTERED INDEX IX_Siparisler_MasaID_Durum
    ON Siparisler (MasaID, Durum)
    INCLUDE (MusteriID, CalisanID, Tarih, ToplamTutar);

CREATE NONCLUSTERED INDEX IX_Siparisler_MusteriID
    ON Siparisler (MusteriID)
    INCLUDE (Tarih, ToplamTutar);

CREATE NONCLUSTERED INDEX IX_Siparisler_Tarih
    ON Siparisler (Tarih)
    INCLUDE (ToplamTutar, Durum);
GO

CREATE NONCLUSTERED INDEX IX_SiparisDetay_SiparisID
    ON SiparisDetay (SiparisID)
    INCLUDE (UrunID, Adet, BirimFiyat);

CREATE NONCLUSTERED INDEX IX_SiparisDetay_UrunID
    ON SiparisDetay (UrunID)
    INCLUDE (Adet, BirimFiyat);
GO

CREATE NONCLUSTERED INDEX IX_Odemeler_SiparisID
    ON Odemeler (SiparisID)
    INCLUDE (OdemeTuru, Tutar, OdemeTarihi);

CREATE NONCLUSTERED INDEX IX_Odemeler_OdemeTarihi
    ON Odemeler (OdemeTarihi)
    INCLUDE (Tutar, OdemeTuru);
GO