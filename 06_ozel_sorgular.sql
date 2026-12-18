USE RestoranOtomasyon;
GO

CREATE OR ALTER PROCEDURE sp_EnPahaliUrun
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1)
        u.UrunID,
        u.UrunAdi,
        k.KategoriAdi,
        u.Fiyat,
        u.Stok
    FROM Urunler u
    INNER JOIN Kategoriler k ON u.KategoriID = k.KategoriID
    ORDER BY u.Fiyat DESC, u.UrunAdi ASC;
END;
GO

CREATE OR ALTER PROCEDURE sp_EnCokUrunSatinAlanMusteri
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1)
        mu.MusteriID,
        mu.Ad,
        mu.Soyad,
        mu.Telefon,
        SUM(sd.Adet) AS ToplamUrunAdedi,
        SUM(sd.Adet * sd.BirimFiyat) AS ToplamTutar,
        COUNT(DISTINCT s.SiparisID) AS SiparisSayisi
    FROM Musteriler mu
    INNER JOIN Siparisler s ON mu.MusteriID = s.MusteriID
    INNER JOIN SiparisDetay sd ON s.SiparisID = sd.SiparisID
    WHERE s.Durum = N'Ödendi'
    GROUP BY mu.MusteriID, mu.Ad, mu.Soyad, mu.Telefon
    ORDER BY SUM(sd.Adet) DESC,
             SUM(sd.Adet * sd.BirimFiyat) DESC,
             mu.MusteriID ASC;
END;
GO

CREATE OR ALTER PROCEDURE sp_EnCokHarcayanMusteri
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1)
        mu.MusteriID,
        mu.Ad,
        mu.Soyad,
        mu.Telefon,
        SUM(sd.Adet * sd.BirimFiyat) AS ToplamTutar,
        SUM(sd.Adet) AS ToplamUrunAdedi,
        COUNT(DISTINCT s.SiparisID) AS SiparisSayisi
    FROM Musteriler mu
    INNER JOIN Siparisler s ON mu.MusteriID = s.MusteriID
    INNER JOIN SiparisDetay sd ON s.SiparisID = sd.SiparisID
    WHERE s.Durum = N'Ödendi'
    GROUP BY mu.MusteriID, mu.Ad, mu.Soyad, mu.Telefon
    ORDER BY SUM(sd.Adet * sd.BirimFiyat) DESC,
             SUM(sd.Adet) DESC,
             mu.MusteriID ASC;
END;
GO

CREATE OR ALTER PROCEDURE sp_EnCokSatanUrun
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        u.UrunID,
        u.UrunAdi,
        k.KategoriAdi,
        SUM(sd.Adet) AS ToplamSatilanAdet,
        SUM(sd.Adet * sd.BirimFiyat) AS ToplamCiro,
        COUNT(DISTINCT sd.SiparisID) AS SiparisSayisi
    FROM SiparisDetay sd
    INNER JOIN Siparisler s ON sd.SiparisID = s.SiparisID
    INNER JOIN Urunler u ON sd.UrunID = u.UrunID
    INNER JOIN Kategoriler k ON u.KategoriID = k.KategoriID
    WHERE s.Durum = N'Ödendi'
    GROUP BY u.UrunID, u.UrunAdi, k.KategoriAdi
    ORDER BY SUM(sd.Adet) DESC,
             SUM(sd.Adet * sd.BirimFiyat) DESC,
             u.UrunID ASC;
END;
GO
