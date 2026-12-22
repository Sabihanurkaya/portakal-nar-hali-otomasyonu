USE Hal_Otomasyonu;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_KategoriStok
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Kategori,
           COUNT(*) AS UrunSayisi,
           SUM(Stok_kg) AS ToplamKg,
           SUM(Stok_kg * Birim_Fiyat) AS StokDegeri
    FROM Urunler_table
    GROUP BY Kategori;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_UrunSatis
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.Urun_Adi,
           COUNT(*) AS SatisAdedi,
           SUM(d.MiktarKg) AS ToplamKg,
           SUM(d.MiktarKg * d.Birim_Fiyat) AS ToplamTutar
    FROM Urunler_table u
    JOIN Satis_Detaylari_table d ON d.Urun_id = u.Urun_id
    JOIN Satisler_table s ON s.Satis_id = d.Satis_id
    WHERE s.Odeme_Durumu <> N'İptal'
    GROUP BY u.Urun_Adi;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_OdemeDurumu
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Odeme_Durumu,
           COUNT(*) AS FisSayisi,
           SUM(Toplam_Tutar) AS ToplamTutar
    FROM Satisler_table
    GROUP BY Odeme_Durumu;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_KategoriSatis
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.Kategori,
           SUM(d.MiktarKg) AS ToplamKg,
           SUM(d.MiktarKg * d.Birim_Fiyat) AS ToplamTutar
    FROM Satis_Detaylari_table d
    JOIN Urunler_table u ON u.Urun_id = d.Urun_id
    JOIN Satisler_table s ON s.Satis_id = d.Satis_id
    WHERE s.Odeme_Durumu <> N'İptal'
    GROUP BY u.Kategori;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_BolgeGiris
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ure.Bolge,
           SUM(h.Miktar_kg) AS ToplamKg,
           SUM(h.Kasa_Adedi) AS ToplamKasa
    FROM Stok_Hareketleri_table h
    JOIN Ureticiler_table ure ON ure.Uretici_id = h.Uretici_id
    WHERE h.Hareket_tipi = 'GIRIS'
    GROUP BY ure.Bolge;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_UrunHareket
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.Urun_Adi,
           h.Hareket_tipi,
           SUM(h.Miktar_kg) AS ToplamKg
    FROM Stok_Hareketleri_table h
    JOIN Urunler_table u ON u.Urun_id = h.Urun_id
    GROUP BY u.Urun_Adi, h.Hareket_tipi;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_MusteriOzet
AS
BEGIN
    SET NOCOUNT ON;

    SELECT m.FirmaVeyaAd,
           COUNT(*) AS FisSayisi,
           SUM(s.Toplam_Tutar) AS ToplamTutar
    FROM Musteriler_table m
    JOIN Satisler_table s ON s.Musteri_id = m.Musteri_id
    WHERE s.Odeme_Durumu <> N'İptal'
    GROUP BY m.FirmaVeyaAd;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_SatilmayanUrunler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.Urun_Adi
    FROM Urunler_table u
    LEFT JOIN Satis_Detaylari_table d ON d.Urun_id = u.Urun_id
    WHERE d.Detay_id IS NULL;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_SonAlisveris
AS
BEGIN
    SET NOCOUNT ON;

    SELECT m.FirmaVeyaAd,
           MAX(s.Satis_Tarihi) AS SonAlisveris,
           SUM(s.Toplam_Tutar) AS ToplamTutar
    FROM Musteriler_table m
    JOIN Satisler_table s ON s.Musteri_id = m.Musteri_id
    WHERE s.Odeme_Durumu <> N'İptal'
    GROUP BY m.FirmaVeyaAd;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Rapor_AralikSatis
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.Urun_Adi,
           SUM(d.MiktarKg) AS ToplamKg,
           SUM(d.MiktarKg * d.Birim_Fiyat) AS ToplamTutar
    FROM Satis_Detaylari_table d
    JOIN Satisler_table s ON s.Satis_id = d.Satis_id
    JOIN Urunler_table u ON u.Urun_id = d.Urun_id
    WHERE s.Odeme_Durumu <> N'İptal'
      AND s.Satis_Tarihi >= '2026-12-01'
    GROUP BY u.Urun_Adi;
END
GO
