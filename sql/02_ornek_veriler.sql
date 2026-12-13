USE RestoranOtomasyon;
GO

INSERT INTO Kategoriler (KategoriAdi) VALUES
(N'Çorbalar'),
(N'Ana Yemekler'),
(N'Izgaralar'),
(N'Tatlılar'),
(N'İçecekler');
GO

INSERT INTO Urunler (UrunAdi, Fiyat, Stok, KategoriID) VALUES
(N'Mercimek Çorbası', 80.00, 50, 1),
(N'Ezogelin Çorbası', 85.00, 40, 1),
(N'Kuru Fasulye', 150.00, 30, 2),
(N'Etli Güveç', 220.00, 25, 2),
(N'Adana Kebap', 280.00, 30, 3),
(N'Kuzu Pirzola', 450.00, 20, 3),
(N'Tavuk Şiş', 200.00, 35, 3),
(N'Künefe', 130.00, 40, 4),
(N'Sütlaç', 90.00, 30, 4),
(N'Ayran', 25.00, 100, 5),
(N'Kola', 40.00, 100, 5),
(N'Çay', 15.00, 200, 5);
GO

INSERT INTO Masalar (MasaNo, Kapasite) VALUES
(1, 2), (2, 2), (3, 4), (4, 4),
(5, 4), (6, 6), (7, 6), (8, 8);
GO

INSERT INTO Musteriler (Ad, Soyad, Telefon) VALUES
(N'Ahmet', N'Yılmaz', N'05321112233'),
(N'Ayşe', N'Demir', N'05332223344'),
(N'Mehmet', N'Kaya', N'05343334455'),
(N'Fatma', N'Çelik', N'05354445566'),
(N'Ali', N'Şahin', N'05365556677');
GO

INSERT INTO Calisanlar (Ad, Soyad, Gorev) VALUES
(N'Şerife', N'Turhan', N'Şef'),
(N'Sümeyye', N'Koçyiğit', N'Müdür'),
(N'Sümeyra', N'Koçyiğit', N'Kasiyer'),
(N'Hasan', N'Öztürk', N'Garson'),
(N'Zeynep', N'Arslan', N'Garson');
GO

INSERT INTO Siparisler (MasaID, MusteriID, CalisanID, Tarih, ToplamTutar, Durum) VALUES
(1, 1, 4, '20261120 12:30', 770.00, N'Ödendi'),
(3, 2, 5, '20261121 19:15', 1240.00, N'Ödendi'),
(6, 3, 4, '20261122 20:00', 2040.00, N'Ödendi'),
(2, NULL, 5, '20261123 13:10', 180.00, N'Ödendi'),
(4, 1, 4, '20261124 18:45', 565.00, N'Ödendi');
GO

INSERT INTO SiparisDetay (SiparisID, UrunID, Adet, BirimFiyat) VALUES
(1, 1, 2, 80.00),
(1, 5, 2, 280.00),
(1, 10, 2, 25.00),
(2, 4, 1, 220.00),
(2, 6, 2, 450.00),
(2, 11, 3, 40.00),
(3, 5, 4, 280.00),
(3, 7, 2, 200.00),
(3, 8, 4, 130.00),
(4, 3, 1, 150.00),
(4, 12, 2, 15.00),
(5, 6, 1, 450.00),
(5, 9, 1, 90.00),
(5, 10, 1, 25.00);
GO

INSERT INTO Odemeler (SiparisID, OdemeTuru, Tutar, OdemeTarihi) VALUES
(1, N'Nakit', 770.00, '20261120 13:30'),
(2, N'Kart', 1240.00, '20261121 20:15'),
(3, N'Kart', 2040.00, '20261122 21:00'),
(4, N'Nakit', 180.00, '20261123 14:00'),
(5, N'Nakit', 565.00, '20261124 19:30');
GO