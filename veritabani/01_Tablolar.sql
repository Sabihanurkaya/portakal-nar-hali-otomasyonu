-- Portakal - Nar Hali Otomasyonu
-- 01 - Veritabanı ve tablolar

IF DB_ID('Hal_Otomasyonu') IS NULL
    CREATE DATABASE Hal_Otomasyonu;
GO

USE Hal_Otomasyonu;
GO

-- Üreticiler (hale ürün getiren kişiler)
IF OBJECT_ID('Ureticiler_table') IS NULL
CREATE TABLE Ureticiler_table (
    Uretici_id INT IDENTITY(1,1) PRIMARY KEY,
    Ad_Soyad NVARCHAR(150) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Bolge NVARCHAR(100) NOT NULL,
    Tc_VergiNo NVARCHAR(20) NOT NULL UNIQUE
);
GO

-- Ürünler (portakal ve nar çeşitleri)
IF OBJECT_ID('Urunler_table') IS NULL
CREATE TABLE Urunler_table (
    Urun_id INT IDENTITY(1,1) PRIMARY KEY,
    Urun_Adi NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NOT NULL,
    Kalite_Sinifi NVARCHAR(30) NOT NULL DEFAULT '1.Kalite',
    Birim_Fiyat DECIMAL(10,2) NOT NULL CHECK (Birim_Fiyat >= 0),
    Stok_kg DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (Stok_kg >= 0),
    UNIQUE (Urun_Adi, Kategori, Kalite_Sinifi)
);
GO

-- Müşteriler (halden ürün alanlar)
IF OBJECT_ID('Musteriler_table') IS NULL
CREATE TABLE Musteriler_table (
    Musteri_id INT IDENTITY(1,1) PRIMARY KEY,
    FirmaVeyaAd NVARCHAR(150) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Adres NVARCHAR(250) NULL,
    Bakiye DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (Bakiye >= 0)
);
GO

-- Satış fişleri
IF OBJECT_ID('Satisler_table') IS NULL
CREATE TABLE Satisler_table (
    Satis_id INT IDENTITY(1,1) PRIMARY KEY,
    Musteri_id INT NOT NULL FOREIGN KEY REFERENCES Musteriler_table(Musteri_id),
    Satis_Tarihi DATETIME NOT NULL DEFAULT GETDATE(),
    Toplam_Tutar DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (Toplam_Tutar >= 0),
    Odeme_Durumu NVARCHAR(30) NOT NULL DEFAULT N'Beklemede'
        CHECK (Odeme_Durumu IN (N'Beklemede', N'Kısmi Ödendi', N'Ödendi', N'İptal'))
);
GO

-- Satış detayları (fişteki ürün kalemleri)
IF OBJECT_ID('Satis_Detaylari_table') IS NULL
CREATE TABLE Satis_Detaylari_table (
    Detay_id INT IDENTITY(1,1) PRIMARY KEY,
    Satis_id INT NOT NULL FOREIGN KEY REFERENCES Satisler_table(Satis_id),
    Urun_id INT NOT NULL FOREIGN KEY REFERENCES Urunler_table(Urun_id),
    MiktarKg DECIMAL(12,2) NOT NULL CHECK (MiktarKg > 0),
    Birim_Fiyat DECIMAL(10,2) NOT NULL CHECK (Birim_Fiyat >= 0),
    Ara_Toplam DECIMAL(23,4) NULL
);
GO

-- Stok hareketleri (giriş, çıkış, fire, iade)
IF OBJECT_ID('Stok_Hareketleri_table') IS NULL
CREATE TABLE Stok_Hareketleri_table (
    Hareket_id INT IDENTITY(1,1) PRIMARY KEY,
    Urun_id INT NOT NULL FOREIGN KEY REFERENCES Urunler_table(Urun_id),
    Uretici_id INT NULL FOREIGN KEY REFERENCES Ureticiler_table(Uretici_id),
    Hareket_tipi NVARCHAR(10) NOT NULL
        CHECK (Hareket_tipi IN ('GIRIS', 'CIKIS', 'FIRE', 'IADE')),
    Miktar_kg DECIMAL(12,2) NOT NULL CHECK (Miktar_kg > 0),
    Kasa_Adedi INT NULL,
    Islem_Tarihi DATETIME NOT NULL DEFAULT GETDATE(),
    Aciklama NVARCHAR(250) NULL,
    Satis_Detay_id INT NULL FOREIGN KEY REFERENCES Satis_Detaylari_table(Detay_id)
);
GO

PRINT '01 - Tablolar hazır.';
GO
