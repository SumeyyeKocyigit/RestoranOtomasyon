CREATE DATABASE RestoranOtomasyon;
GO

USE RestoranOtomasyon;
GO

CREATE TABLE Kategoriler (
    KategoriID   INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAdi  NVARCHAR(50) NOT NULL UNIQUE,
    Aciklama     NVARCHAR(200) NULL,
    Aktif        BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Urunler (
    UrunID       INT IDENTITY(1,1) PRIMARY KEY,
    UrunAdi      NVARCHAR(100) NOT NULL,
    Fiyat        DECIMAL(10,2) NOT NULL CHECK (Fiyat > 0),
    Stok         INT NOT NULL DEFAULT 0 CHECK (Stok >= 0),
    KategoriID   INT NOT NULL,
    CONSTRAINT FK_Urunler_Kategoriler
        FOREIGN KEY (KategoriID) REFERENCES Kategoriler(KategoriID)
);
GO

CREATE TABLE Masalar (
    MasaID     INT IDENTITY(1,1) PRIMARY KEY,
    MasaNo     INT NOT NULL UNIQUE,
    Kapasite   INT NOT NULL CHECK (Kapasite > 0),
    Durum      NVARCHAR(10) NOT NULL DEFAULT N'Boş'
               CHECK (Durum IN (N'Boş', N'Dolu'))
);
GO

CREATE TABLE Musteriler (
    MusteriID  INT IDENTITY(1,1) PRIMARY KEY,
    Ad         NVARCHAR(50) NOT NULL,
    Soyad      NVARCHAR(50) NOT NULL,
    Telefon    NVARCHAR(15) NULL
);
GO

CREATE TABLE Calisanlar (
    CalisanID  INT IDENTITY(1,1) PRIMARY KEY,
    Ad         NVARCHAR(50) NOT NULL,
    Soyad      NVARCHAR(50) NOT NULL,
    Gorev      NVARCHAR(20) NOT NULL
               CHECK (Gorev IN (N'Garson', N'Kasiyer', N'Şef', N'Müdür'))
);
GO

CREATE TABLE Siparisler (
    SiparisID    INT IDENTITY(1,1) PRIMARY KEY,
    MasaID       INT NOT NULL,
    MusteriID    INT NULL,
    CalisanID    INT NOT NULL,
    Tarih        DATETIME NOT NULL DEFAULT GETDATE(),
    ToplamTutar  DECIMAL(10,2) NOT NULL DEFAULT 0,
    Durum        NVARCHAR(15) NOT NULL DEFAULT N'Açık'
                 CHECK (Durum IN (N'Açık', N'Ödendi', N'İptal')),
    CONSTRAINT FK_Siparisler_Masalar
        FOREIGN KEY (MasaID) REFERENCES Masalar(MasaID),
    CONSTRAINT FK_Siparisler_Musteriler
        FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID),
    CONSTRAINT FK_Siparisler_Calisanlar
        FOREIGN KEY (CalisanID) REFERENCES Calisanlar(CalisanID)
);
GO

CREATE TABLE SiparisDetay (
    DetayID     INT IDENTITY(1,1) PRIMARY KEY,
    SiparisID   INT NOT NULL,
    UrunID      INT NOT NULL,
    Adet        INT NOT NULL CHECK (Adet > 0),
    BirimFiyat  DECIMAL(10,2) NOT NULL CHECK (BirimFiyat > 0),
    CONSTRAINT FK_SiparisDetay_Siparisler
        FOREIGN KEY (SiparisID) REFERENCES Siparisler(SiparisID),
    CONSTRAINT FK_SiparisDetay_Urunler
        FOREIGN KEY (UrunID) REFERENCES Urunler(UrunID)
);
GO

CREATE TABLE Odemeler (
    OdemeID      INT IDENTITY(1,1) PRIMARY KEY,
    SiparisID    INT NOT NULL,
    OdemeTuru    NVARCHAR(10) NOT NULL
                 CHECK (OdemeTuru IN (N'Nakit', N'Kart')),
    Tutar        DECIMAL(10,2) NOT NULL CHECK (Tutar > 0),
    OdemeTarihi  DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Odemeler_Siparisler
        FOREIGN KEY (SiparisID) REFERENCES Siparisler(SiparisID)
);
GO

USE RestoranOtomasyon
GO
CREATE TABLE UrunLog (
LogID INT IDENTITY (1,1) PRIMARY KEY,
UrunID INT NOT NULL,
UrunAdi NVARCHAR(100) NOT NULL,
Islem NVARCHAR(20) NOT NULL,
EskiFiyat DECIMAL(10,2) NOT NULL,
YeniFiyat DECIMAL(10,2) NOT NULL,
IslemTarihi DATETIME NOT NULL DEFAULT GETDATE ()
);
GO