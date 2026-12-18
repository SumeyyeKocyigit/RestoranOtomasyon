USE RestoranOtomasyon;
GO

CREATE OR ALTER TRIGGER trg_Urunler_Log
ON Urunler
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO UrunLog (UrunID, UrunAdi, Islem, EskiFiyat, YeniFiyat)
    SELECT i.UrunID, i.UrunAdi, N'Fiyat Değişti', d.Fiyat, i.Fiyat
    FROM inserted i
    INNER JOIN deleted d ON i.UrunID = d.UrunID
    WHERE i.Fiyat <> d.Fiyat
    UNION ALL
    SELECT d.UrunID, d.UrunAdi, N'Silindi', d.Fiyat, 0
    FROM deleted d
    WHERE NOT EXISTS (SELECT 1 FROM inserted i WHERE i.UrunID = d.UrunID);
END;
GO

CREATE OR ALTER TRIGGER trg_Siparisler_Takip
ON Siparisler
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE m
    SET m.Durum = N'Dolu'
    FROM Masalar m
    INNER JOIN inserted i ON m.MasaID = i.MasaID
    WHERE i.Durum = N'Açık';
    UPDATE u
    SET u.Stok = u.Stok + x.Adet
    FROM Urunler u
    INNER JOIN (
        SELECT sd.UrunID, SUM(sd.Adet) AS Adet
        FROM SiparisDetay sd
        INNER JOIN inserted i ON sd.SiparisID = i.SiparisID
        INNER JOIN deleted d ON i.SiparisID = d.SiparisID
        WHERE i.Durum = N'İptal' AND d.Durum <> N'İptal'
        GROUP BY sd.UrunID
    ) x ON u.UrunID = x.UrunID;
    UPDATE m
    SET m.Durum = N'Boş'
    FROM Masalar m
    WHERE m.MasaID IN (
        SELECT i.MasaID
        FROM inserted i
        INNER JOIN deleted d ON i.SiparisID = d.SiparisID
        WHERE i.Durum = N'İptal' AND d.Durum <> N'İptal'
    )
    AND NOT EXISTS (
        SELECT 1 FROM Siparisler s
        WHERE s.MasaID = m.MasaID AND s.Durum = N'Açık'
    );
END;
GO

CREATE OR ALTER TRIGGER trg_SiparisDetay_StokToplam
ON SiparisDetay
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN Siparisler s ON i.SiparisID = s.SiparisID
        WHERE s.Durum <> N'Açık'
    )
    BEGIN
        ROLLBACK TRANSACTION;
        ;THROW 50006, N'Ödenmiş veya iptal edilmiş siparişe ürün eklenemez.', 1;
    END;
    UPDATE u
    SET u.Stok = u.Stok + x.Fark
    FROM Urunler u
    INNER JOIN (
        SELECT UrunID, SUM(Fark) AS Fark
        FROM (
            SELECT UrunID, Adet AS Fark FROM deleted
            UNION ALL
            SELECT UrunID, -Adet AS Fark FROM inserted
        ) f
        GROUP BY UrunID
    ) x ON u.UrunID = x.UrunID;
    UPDATE s
    SET s.ToplamTutar = ISNULL((
        SELECT SUM(sd.Adet * sd.BirimFiyat)
        FROM SiparisDetay sd
        WHERE sd.SiparisID = s.SiparisID
    ), 0)
    FROM Siparisler s
    WHERE s.SiparisID IN (
        SELECT SiparisID FROM inserted
        UNION
        SELECT SiparisID FROM deleted
    );
END;
GO

CREATE OR ALTER TRIGGER trg_Odemeler_Kapat
ON Odemeler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN Siparisler s ON i.SiparisID = s.SiparisID
        WHERE s.Durum <> N'Açık' OR i.Tutar <> s.ToplamTutar
    )
    BEGIN
        ROLLBACK TRANSACTION;
        ;THROW 50009, N'Ödeme tutarı sipariş toplamına eşit olmalı ve sipariş açık olmalıdır.', 1;
    END;
    UPDATE s
    SET s.Durum = N'Ödendi'
    FROM Siparisler s
    INNER JOIN inserted i ON s.SiparisID = i.SiparisID;
    UPDATE m
    SET m.Durum = N'Boş'
    FROM Masalar m
    WHERE m.MasaID IN (
        SELECT s.MasaID
        FROM Siparisler s
        INNER JOIN inserted i ON s.SiparisID = i.SiparisID
    )
    AND NOT EXISTS (
        SELECT 1 FROM Siparisler s2
        WHERE s2.MasaID = m.MasaID AND s2.Durum = N'Açık'
    );
END;
GO