-- Portakal - Nar Hali Otomasyonu
-- 02 - Örnek veriler

USE Hal_Otomasyonu;
GO

SET NOCOUNT ON;

-- Veriler zaten ekliyse tekrar ekleme
IF EXISTS (SELECT * FROM Urunler_table)
BEGIN
    PRINT 'Örnek veriler zaten yüklü.';
    RETURN;
END

-- 1) Üreticiler
INSERT INTO Ureticiler_table (Ad_Soyad, Telefon, Bolge, Tc_VergiNo)
VALUES
    (N'Mehmet Yılmaz', N'0532 111 22 33', N'Finike / Antalya', N'12345678901'),
    (N'Ayşe Kaya',      N'0533 444 55 66', N'Silifke / Mersin', N'23456789012'),
    (N'Hasan Demir',    N'0534 777 88 99', N'Kozan / Adana',    N'34567890123');

-- 2) Ürünler
INSERT INTO Urunler_table (Urun_Adi, Kategori, Kalite_Sinifi, Birim_Fiyat, Stok_kg)
VALUES
    (N'Finike Portakalı',    N'Portakal', N'1.Kalite', 25.00, 750),
    (N'Washington Portakalı', N'Portakal', N'1.Kalite', 22.50, 780),
    (N'Kan Portakalı',        N'Portakal', N'2.Kalite', 18.00, 500),
    (N'Hicaz Narı',           N'Nar',      N'1.Kalite', 35.00, 620),
    (N'Silifke Aşısı Nar',    N'Nar',      N'2.Kalite', 28.00, 680);

-- 3) Müşteriler
INSERT INTO Musteriler_table (FirmaVeyaAd, Telefon, Adres, Bakiye)
VALUES
    (N'Antalya Hal Toptancılık', N'0242 222 33 44', N'Antalya Toptancılar Sitesi', 7250.00),
    (N'Kaya Manav',              N'0555 123 45 67', N'Konyaaltı / Antalya',        0.00),
    (N'Ege Meyve Ltd. Şti.',     N'0232 555 66 77', N'Bornova / İzmir',            14300.00);

-- 4) Satış fişleri
INSERT INTO Satisler_table (Musteri_id, Toplam_Tutar, Odeme_Durumu)
VALUES
    (1, 7250.00,  N'Beklemede'),
    (2, 5500.00,  N'Ödendi'),
    (3, 14300.00, N'Beklemede');

-- 5) Satış detayları (fişlerdeki ürün kalemleri)
INSERT INTO Satis_Detaylari_table (Satis_id, Urun_id, MiktarKg, Birim_Fiyat, Ara_Toplam)
VALUES
    (1, 1, 150, 25.00, 3750.00),
    (1, 4, 100, 35.00, 3500.00),
    (2, 4, 80,  35.00, 2800.00),
    (2, 2, 120, 22.50, 2700.00),
    (3, 4, 200, 35.50, 7100.00),
    (3, 1, 300, 24.00, 7200.00);

-- 6) Stok hareketleri
-- GIRIS ve IADE: stoğa giren ürünler (üretici belli)
-- CIKIS: satıştan çıkan ürünler (üretici yazılmaz, satış detayına bağlanır)
-- FIRE: bozulan ürünler (üretici yazılmaz)
INSERT INTO Stok_Hareketleri_table
    (Urun_id, Uretici_id, Hareket_tipi, Miktar_kg, Kasa_Adedi, Aciklama, Satis_Detay_id)
VALUES
    (1, 1,    'GIRIS', 1200, 60,   N'Finike bahçe teslimi',       NULL),
    (2, 1,    'GIRIS', 900,  45,   N'Washington hasadı',          NULL),
    (3, 3,    'GIRIS', 500,  28,   N'Kan portakalı',              NULL),
    (4, 2,    'GIRIS', 1000, 50,   N'Hicaz narı',                 NULL),
    (5, 2,    'GIRIS', 700,  40,   N'Silifke aşısı nar',          NULL),
    (5, NULL, 'FIRE',  20,   NULL, N'Taşıma sırasında ezilme',    NULL),
    (1, NULL, 'CIKIS', 150,  NULL, N'Satış',                      1),
    (4, NULL, 'CIKIS', 100,  NULL, N'Satış',                      2),
    (4, NULL, 'CIKIS', 80,   NULL, N'Satış',                      3),
    (2, NULL, 'CIKIS', 120,  NULL, N'Satış',                      4),
    (4, NULL, 'CIKIS', 200,  NULL, N'Satış',                      5),
    (1, NULL, 'CIKIS', 300,  NULL, N'Satış',                      6);

-- Eklenen verileri göster
SELECT Urun_Adi, Kategori, Kalite_Sinifi, Birim_Fiyat, Stok_kg FROM Urunler_table;
SELECT FirmaVeyaAd, Bakiye FROM Musteriler_table;
SELECT Satis_id, Toplam_Tutar, Odeme_Durumu FROM Satisler_table;

PRINT '02 - Örnek veriler eklendi.';
GO
