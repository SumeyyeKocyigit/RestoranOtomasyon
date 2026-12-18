USE RestoranOtomasyon;
GO

CREATE OR ALTER PROCEDURE sp_KategoriCreate
    @KategoriAdi NVARCHAR(50),
    @Aciklama NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Kategoriler (KategoriAdi, Aciklama)
    VALUES (@KategoriAdi, @Aciklama);
END;
GO

CREATE OR ALTER PROCEDURE sp_KategoriRead
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KategoriID, KategoriAdi, Aciklama, Aktif
    FROM Kategoriler
    ORDER BY KategoriAdi;
END;
GO

CREATE OR ALTER PROCEDURE sp_KategoriUpdate
    @KategoriID INT,
    @KategoriAdi NVARCHAR(50),
    @Aciklama NVARCHAR(200) = NULL,
    @Aktif BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Kategoriler
    SET KategoriAdi = @KategoriAdi,
        Aciklama = @Aciklama,
        Aktif = @Aktif
    WHERE KategoriID = @KategoriID;
END;
GO

CREATE OR ALTER PROCEDURE sp_KategoriDelete
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Kategoriler
    WHERE KategoriID = @KategoriID;
END;
GO

CREATE OR ALTER PROCEDURE sp_UrunCreate
    @UrunAdi NVARCHAR(100),
    @Fiyat DECIMAL(10,2),
    @Stok INT,
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Urunler (UrunAdi, Fiyat, Stok, KategoriID)
    VALUES (@UrunAdi, @Fiyat, @Stok, @KategoriID);
END;
GO

CREATE OR ALTER PROCEDURE sp_UrunRead
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UrunID AS 'ÜRÜN ID',
        u.UrunAdi AS 'ÜRÜN ADI',
        u.Fiyat AS 'ÜRÜN FİYATI (TL)',
        u.Stok AS 'STOK',
        k.KategoriAdi AS 'ÜRÜN KATEGORİSİ'
    FROM Urunler AS u
    INNER JOIN Kategoriler AS k ON u.KategoriID = k.KategoriID
    ORDER BY k.KategoriAdi, u.UrunAdi;
END;
GO

CREATE OR ALTER PROCEDURE sp_UrunUpdate
    @UrunID INT,
    @UrunAdi NVARCHAR(100),
    @Fiyat DECIMAL(10,2),
    @Stok INT,
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Urunler
    SET UrunAdi = @UrunAdi,
        Fiyat = @Fiyat,
        Stok = @Stok,
        KategoriID = @KategoriID
    WHERE UrunID = @UrunID;
END;
GO

CREATE OR ALTER PROCEDURE sp_UrunDelete
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Urunler
    WHERE UrunID = @UrunID;
END;
GO

CREATE OR ALTER PROCEDURE sp_MasaCreate
    @MasaNo INT,
    @Kapasite INT,
    @Durum NVARCHAR(10) = N'Boş'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Masalar (MasaNo, Kapasite, Durum)
    VALUES (@MasaNo, @Kapasite, @Durum);
END;
GO

CREATE OR ALTER PROCEDURE sp_MasaRead
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MasaID, MasaNo, Kapasite, Durum
    FROM Masalar
    ORDER BY MasaNo;
END;
GO

CREATE OR ALTER PROCEDURE sp_MasaUpdate
    @MasaID INT,
    @MasaNo INT,
    @Kapasite INT,
    @Durum NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Masalar
    SET MasaNo = @MasaNo,
        Kapasite = @Kapasite,
        Durum = @Durum
    WHERE MasaID = @MasaID;
END;
GO

CREATE OR ALTER PROCEDURE sp_MasaDelete
    @MasaID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Siparisler WHERE MasaID = @MasaID)
    BEGIN
        ;THROW 50011, N'Siparişi bulunan masa silinemez.', 1;
    END;
    DELETE FROM Masalar WHERE MasaID = @MasaID;
END;
GO

CREATE OR ALTER PROCEDURE sp_MusteriCreate
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Musteriler (Ad, Soyad, Telefon)
    VALUES (@Ad, @Soyad, @Telefon);
END;
GO

CREATE OR ALTER PROCEDURE sp_MusteriRead
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriID, Ad, Soyad, Telefon
    FROM Musteriler
    ORDER BY Ad, Soyad;
END;
GO

CREATE OR ALTER PROCEDURE sp_MusteriUpdate
    @MusteriID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Musteriler
    SET Ad = @Ad,
        Soyad = @Soyad,
        Telefon = @Telefon
    WHERE MusteriID = @MusteriID;
END;
GO

CREATE OR ALTER PROCEDURE sp_MusteriDelete
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Siparisler
        SET MusteriID = NULL
        WHERE MusteriID = @MusteriID;

        DELETE FROM Musteriler
        WHERE MusteriID = @MusteriID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE sp_CalisanCreate
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Gorev NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Calisanlar (Ad, Soyad, Gorev)
    VALUES (@Ad, @Soyad, @Gorev);
END;
GO

CREATE OR ALTER PROCEDURE sp_CalisanRead
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CalisanID, Ad, Soyad, Gorev
    FROM Calisanlar
    ORDER BY Ad, Soyad;
END;
GO

CREATE OR ALTER PROCEDURE sp_CalisanUpdate
    @CalisanID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Gorev NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Calisanlar
    SET Ad = @Ad,
        Soyad = @Soyad,
        Gorev = @Gorev
    WHERE CalisanID = @CalisanID;
END;
GO

CREATE OR ALTER PROCEDURE sp_CalisanDelete
    @CalisanID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Siparisler WHERE CalisanID = @CalisanID)
    BEGIN
        ;THROW 50012, N'Siparişi bulunan çalışan silinemez.', 1;
    END;
    DELETE FROM Calisanlar WHERE CalisanID = @CalisanID;
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisCreate
    @MasaID INT,
    @CalisanID INT,
    @MusteriID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Siparisler (MasaID, MusteriID, CalisanID)
    VALUES (@MasaID, @MusteriID, @CalisanID);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS SiparisID;
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisRead
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.SiparisID,
           s.MasaID,
           m.MasaNo,
           s.MusteriID,
           ISNULL(mu.Ad + N' ' + mu.Soyad, N'-') AS MusteriAdSoyad,
           s.CalisanID,
           c.Ad + N' ' + c.Soyad AS CalisanAdSoyad,
           s.Tarih,
           s.ToplamTutar,
           s.Durum
    FROM Siparisler s
    INNER JOIN Masalar m ON s.MasaID = m.MasaID
    INNER JOIN Calisanlar c ON s.CalisanID = c.CalisanID
    LEFT JOIN Musteriler mu ON s.MusteriID = mu.MusteriID
    ORDER BY s.Tarih DESC, s.SiparisID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisUpdate
    @SiparisID INT,
    @MasaID INT,
    @CalisanID INT,
    @MusteriID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EskiMasaID INT, @Durum NVARCHAR(15);
    SELECT @EskiMasaID = MasaID, @Durum = Durum
    FROM Siparisler
    WHERE SiparisID = @SiparisID;

    IF @EskiMasaID IS NULL
    BEGIN
        ;THROW 50013, N'Sipariş bulunamadı.', 1;
    END;

    IF @Durum <> N'Açık'
    BEGIN
        ;THROW 50014, N'Sadece açık siparişler güncellenebilir.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM Calisanlar WHERE CalisanID = @CalisanID AND Gorev = N'Garson')
    BEGIN
        ;THROW 50005, N'Siparişi sadece görevi garson olan çalışan alabilir.', 1;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Siparisler
        SET MasaID = @MasaID,
            CalisanID = @CalisanID,
            MusteriID = @MusteriID
        WHERE SiparisID = @SiparisID;

        UPDATE Masalar
        SET Durum = N'Dolu'
        WHERE MasaID = @MasaID;

        IF @EskiMasaID <> @MasaID
        BEGIN
            UPDATE Masalar
            SET Durum = N'Boş'
            WHERE MasaID = @EskiMasaID
              AND NOT EXISTS (
                  SELECT 1
                  FROM Siparisler s
                  WHERE s.MasaID = Masalar.MasaID
                    AND s.Durum = N'Açık'
              );
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisCancel
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Siparisler WHERE SiparisID = @SiparisID)
    BEGIN
        ;THROW 50013, N'Sipariş bulunamadı.', 1;
    END;

    IF EXISTS (SELECT 1 FROM Siparisler WHERE SiparisID = @SiparisID AND Durum <> N'Açık')
    BEGIN
        ;THROW 50014, N'Sadece açık sipariş iptal edilebilir.', 1;
    END;

    UPDATE Siparisler
    SET Durum = N'İptal'
    WHERE SiparisID = @SiparisID;
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisDelete
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MasaID INT, @Durum NVARCHAR(15);
    SELECT @MasaID = MasaID, @Durum = Durum
    FROM Siparisler
    WHERE SiparisID = @SiparisID;

    IF @MasaID IS NULL
    BEGIN
        ;THROW 50013, N'Sipariş bulunamadı.', 1;
    END;

    IF @Durum <> N'Açık'
    BEGIN
        ;THROW 50015, N'Sadece açık siparişler silinebilir.', 1;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM SiparisDetay WHERE SiparisID = @SiparisID;
        DELETE FROM Siparisler WHERE SiparisID = @SiparisID;

        UPDATE Masalar
        SET Durum = N'Boş'
        WHERE MasaID = @MasaID
          AND NOT EXISTS (
              SELECT 1
              FROM Siparisler s
              WHERE s.MasaID = Masalar.MasaID
                AND s.Durum = N'Açık'
          );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisDetayCreate
    @SiparisID INT,
    @UrunID INT,
    @Adet INT,
    @BirimFiyat DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Fiyat DECIMAL(10,2);
    IF @BirimFiyat IS NULL
    BEGIN
        SELECT @Fiyat = Fiyat FROM Urunler WHERE UrunID = @UrunID;
    END
    ELSE
    BEGIN
        SET @Fiyat = @BirimFiyat;
    END;

    INSERT INTO SiparisDetay (SiparisID, UrunID, Adet, BirimFiyat)
    VALUES (@SiparisID, @UrunID, @Adet, @Fiyat);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS DetayID;
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisDetayRead
    @SiparisID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sd.DetayID,
           sd.SiparisID,
           sd.UrunID,
           u.UrunAdi,
           sd.Adet,
           sd.BirimFiyat,
           sd.Adet * sd.BirimFiyat AS SatirTutar
    FROM SiparisDetay sd
    INNER JOIN Urunler u ON sd.UrunID = u.UrunID
    WHERE @SiparisID IS NULL OR sd.SiparisID = @SiparisID
    ORDER BY sd.DetayID;
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisDetayUpdate
    @DetayID INT,
    @Adet INT,
    @BirimFiyat DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SiparisDetay WHERE DetayID = @DetayID)
    BEGIN
        ;THROW 50016, N'Sipariş detayı bulunamadı.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM SiparisDetay sd
        INNER JOIN Siparisler s ON sd.SiparisID = s.SiparisID
        WHERE sd.DetayID = @DetayID
          AND s.Durum <> N'Açık'
    )
    BEGIN
        ;THROW 50006, N'Ödenmiş veya iptal edilmiş siparişin detayı güncellenemez.', 1;
    END;

    UPDATE SiparisDetay
    SET Adet = @Adet,
        BirimFiyat = ISNULL(@BirimFiyat, BirimFiyat)
    WHERE DetayID = @DetayID;
END;
GO

CREATE OR ALTER PROCEDURE sp_SiparisDetayDelete
    @DetayID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SiparisDetay WHERE DetayID = @DetayID)
    BEGIN
        ;THROW 50016, N'Sipariş detayı bulunamadı.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM SiparisDetay sd
        INNER JOIN Siparisler s ON sd.SiparisID = s.SiparisID
        WHERE sd.DetayID = @DetayID
          AND s.Durum <> N'Açık'
    )
    BEGIN
        ;THROW 50006, N'Ödenmiş veya iptal edilmiş siparişin detayı silinemez.', 1;
    END;

    DELETE FROM SiparisDetay WHERE DetayID = @DetayID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdemeCreate
    @SiparisID INT,
    @OdemeTuru NVARCHAR(10),
    @Tutar DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Tutar IS NULL
    BEGIN
        SELECT @Tutar = ToplamTutar FROM Siparisler WHERE SiparisID = @SiparisID;
    END;

    INSERT INTO Odemeler (SiparisID, OdemeTuru, Tutar)
    VALUES (@SiparisID, @OdemeTuru, @Tutar);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS OdemeID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdemeRead
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.OdemeID,
           o.SiparisID,
           m.MasaNo,
           o.OdemeTuru,
           o.Tutar,
           o.OdemeTarihi
    FROM Odemeler o
    INNER JOIN Siparisler s ON o.SiparisID = s.SiparisID
    INNER JOIN Masalar m ON s.MasaID = m.MasaID
    ORDER BY o.OdemeTarihi DESC, o.OdemeID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdemeUpdate
    @OdemeID INT,
    @OdemeTuru NVARCHAR(10),
    @Tutar DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SiparisID INT, @MevcutTutar DECIMAL(10,2);
    SELECT @SiparisID = SiparisID, @MevcutTutar = Tutar
    FROM Odemeler
    WHERE OdemeID = @OdemeID;

    IF @SiparisID IS NULL
    BEGIN
        ;THROW 50017, N'Ödeme bulunamadı.', 1;
    END;

    IF @Tutar IS NULL
    BEGIN
        SET @Tutar = @MevcutTutar;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM Siparisler
        WHERE SiparisID = @SiparisID
          AND ToplamTutar = @Tutar
    )
    BEGIN
        ;THROW 50009, N'Ödeme tutarı sipariş toplamına eşit olmalıdır.', 1;
    END;

    UPDATE Odemeler
    SET OdemeTuru = @OdemeTuru,
        Tutar = @Tutar
    WHERE OdemeID = @OdemeID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdemeDelete
    @OdemeID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SiparisID INT, @MasaID INT;
    SELECT @SiparisID = SiparisID
    FROM Odemeler
    WHERE OdemeID = @OdemeID;

    IF @SiparisID IS NULL
    BEGIN
        ;THROW 50017, N'Ödeme bulunamadı.', 1;
    END;

    SELECT @MasaID = MasaID
    FROM Siparisler
    WHERE SiparisID = @SiparisID;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM Odemeler WHERE OdemeID = @OdemeID;

        IF NOT EXISTS (SELECT 1 FROM Odemeler WHERE SiparisID = @SiparisID)
        BEGIN
            UPDATE Siparisler
            SET Durum = N'Açık'
            WHERE SiparisID = @SiparisID
              AND Durum = N'Ödendi';

            UPDATE Masalar
            SET Durum = N'Dolu'
            WHERE MasaID = @MasaID
              AND EXISTS (
                  SELECT 1
                  FROM Siparisler s
                  WHERE s.MasaID = @MasaID
                    AND s.Durum = N'Açık'
              );
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE sp_UrunLogRead
    @UrunID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT LogID,
           UrunID,
           UrunAdi,
           Islem,
           EskiFiyat,
           YeniFiyat,
           IslemTarihi
    FROM UrunLog
    WHERE @UrunID IS NULL OR UrunID = @UrunID
    ORDER BY IslemTarihi DESC, LogID DESC;
END;
GO
