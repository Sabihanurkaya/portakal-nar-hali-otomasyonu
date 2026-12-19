USE Hal_Otomasyonu;
GO

CREATE OR ALTER PROCEDURE dbo.usp_MusteriAra
    @Arama NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Musteri_id, FirmaVeyaAd, Telefon, Adres, Bakiye
      FROM dbo.Musteriler_table
     WHERE FirmaVeyaAd LIKE N'%' + @Arama + N'%'
        OR Telefon LIKE N'%' + @Arama + N'%'
     ORDER BY FirmaVeyaAd;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_MusteriEkle
    @FirmaVeyaAd NVARCHAR(150),
    @Telefon      NVARCHAR(20),
    @Adres        NVARCHAR(250) = NULL,
    @YeniMusteri_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Musteriler_table (FirmaVeyaAd, Telefon, Adres)
    VALUES (@FirmaVeyaAd, @Telefon, @Adres);

    SET @YeniMusteri_id = CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_MusteriGuncelle
    @Musteri_id   INT,
    @FirmaVeyaAd  NVARCHAR(150),
    @Telefon      NVARCHAR(20),
    @Adres        NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Musteriler_table
       SET FirmaVeyaAd = @FirmaVeyaAd,
           Telefon = @Telefon,
           Adres = @Adres
     WHERE Musteri_id = @Musteri_id;

    IF @@ROWCOUNT = 0
        THROW 50003, N'Müşteri bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_MusteriListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Musteri_id, FirmaVeyaAd, Telefon, Adres, Bakiye
      FROM dbo.Musteriler_table
     ORDER BY FirmaVeyaAd;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_MusteriSil
    @Musteri_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Musteriler_table WHERE Musteri_id = @Musteri_id;

    IF @@ROWCOUNT = 0
        THROW 50003, N'Müşteri bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisDetayEkle
    @Satis_id    INT,
    @Urun_id     INT,
    @MiktarKg    DECIMAL(12,2),
    @Birim_Fiyat DECIMAL(10,2) = NULL,
    @YeniDetay_id INT          OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @MiktarKg <= 0
        THROW 50030, N'Miktar 0''dan büyük olmalı.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Satisler_table WHERE Satis_id = @Satis_id)
        THROW 50022, N'Satış bulunamadı.', 1;

    IF @Birim_Fiyat IS NULL
        SELECT @Birim_Fiyat = Birim_Fiyat
          FROM dbo.Urunler_table
         WHERE Urun_id = @Urun_id;

    IF @Birim_Fiyat IS NULL
        THROW 50001, N'Ürün bulunamadı.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Satis_Detaylari_table (Satis_id, Urun_id, MiktarKg, Birim_Fiyat)
        VALUES (@Satis_id, @Urun_id, @MiktarKg, @Birim_Fiyat);

        SET @YeniDetay_id = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.Stok_Hareketleri_table
            (Urun_id, Uretici_id, Hareket_tipi, Miktar_kg, Satis_Detay_id, Aciklama)
        VALUES
            (@Urun_id, NULL, N'CIKIS', @MiktarKg, @YeniDetay_id,
             N'Satış fişi #' + CAST(@Satis_id AS NVARCHAR(20)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisDetayGuncelle
    @Detay_id    INT,
    @MiktarKg    DECIMAL(12,2),
    @Birim_Fiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @MiktarKg <= 0
        THROW 50030, N'Miktar 0''dan büyük olmalı.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Satis_Detaylari_table
           SET MiktarKg    = @MiktarKg,
               Birim_Fiyat = @Birim_Fiyat
         WHERE Detay_id = @Detay_id;

        IF @@ROWCOUNT = 0
            THROW 50031, N'Satış kalemi bulunamadı.', 1;

        UPDATE dbo.Stok_Hareketleri_table
           SET Miktar_kg = @MiktarKg
         WHERE Satis_Detay_id = @Detay_id
           AND Hareket_tipi = N'CIKIS';

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisDetayListele
    @Satis_id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.Detay_id,
           d.Satis_id,
           d.Urun_id,
           u.Urun_Adi,
           u.Kategori,
           d.MiktarKg,
           d.Birim_Fiyat,
           d.Ara_Toplam
      FROM dbo.Satis_Detaylari_table d
      JOIN dbo.Urunler_table u ON u.Urun_id = d.Urun_id
     WHERE d.Satis_id = @Satis_id
     ORDER BY d.Detay_id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisDetaySil
    @Detay_id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.Stok_Hareketleri_table WHERE Satis_Detay_id = @Detay_id;

        DELETE FROM dbo.Satis_Detaylari_table WHERE Detay_id = @Detay_id;
        IF @@ROWCOUNT = 0
            THROW 50031, N'Satış kalemi bulunamadı.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisEkle
    @Musteri_id    INT,
    @Odeme_Durumu  NVARCHAR(30) = N'Beklemede',
    @Satis_Tarihi  DATETIME     = NULL,
    @YeniSatis_id  INT          OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler_table WHERE Musteri_id = @Musteri_id)
        THROW 50020, N'Müşteri bulunamadı.', 1;

    IF @Odeme_Durumu NOT IN (N'Beklemede', N'Kısmi Ödendi', N'Ödendi', N'İptal')
        THROW 50021, N'Geçersiz ödeme durumu. Beklemede, Kısmi Ödendi, Ödendi veya İptal olmalı.', 1;

    INSERT INTO dbo.Satisler_table (Musteri_id, Satis_Tarihi, Odeme_Durumu)
    VALUES (@Musteri_id, ISNULL(@Satis_Tarihi, GETDATE()), @Odeme_Durumu);

    SET @YeniSatis_id = CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisGuncelle
    @Satis_id     INT,
    @Musteri_id   INT,
    @Odeme_Durumu NVARCHAR(30),
    @Satis_Tarihi DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Odeme_Durumu NOT IN (N'Beklemede', N'Kısmi Ödendi', N'Ödendi', N'İptal')
        THROW 50021, N'Geçersiz ödeme durumu. Beklemede, Kısmi Ödendi, Ödendi veya İptal olmalı.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler_table WHERE Musteri_id = @Musteri_id)
        THROW 50020, N'Müşteri bulunamadı.', 1;

    UPDATE dbo.Satisler_table
       SET Musteri_id   = @Musteri_id,
           Odeme_Durumu = @Odeme_Durumu,
           Satis_Tarihi = ISNULL(@Satis_Tarihi, Satis_Tarihi)
     WHERE Satis_id = @Satis_id;

    IF @@ROWCOUNT = 0
        THROW 50022, N'Satış bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisListele
    @Baslangic  DATETIME = NULL,
    @Bitis      DATETIME = NULL,
    @Musteri_id INT      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.Satis_id,
           s.Satis_Tarihi,
           m.FirmaVeyaAd AS Musteri,
           s.Toplam_Tutar,
           s.Odeme_Durumu,
           (SELECT COUNT(*) FROM dbo.Satis_Detaylari_table d WHERE d.Satis_id = s.Satis_id) AS KalemSayisi
      FROM dbo.Satisler_table s
      JOIN dbo.Musteriler_table m ON m.Musteri_id = s.Musteri_id
     WHERE (@Baslangic  IS NULL OR s.Satis_Tarihi >= @Baslangic)
       AND (@Bitis      IS NULL OR s.Satis_Tarihi <  DATEADD(DAY, 1, @Bitis))
       AND (@Musteri_id IS NULL OR s.Musteri_id = @Musteri_id)
     ORDER BY s.Satis_Tarihi DESC, s.Satis_id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisSil
    @Satis_id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE h
          FROM dbo.Stok_Hareketleri_table h
          JOIN dbo.Satis_Detaylari_table d ON d.Detay_id = h.Satis_Detay_id
         WHERE d.Satis_id = @Satis_id;

        DELETE FROM dbo.Satis_Detaylari_table WHERE Satis_id = @Satis_id;

        DELETE FROM dbo.Satisler_table WHERE Satis_id = @Satis_id;
        IF @@ROWCOUNT = 0
            THROW 50022, N'Satış bulunamadı.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_StokHareketEkle
    @Urun_id      INT,
    @Hareket_tipi NVARCHAR(10),
    @Miktar_kg    DECIMAL(12,2),
    @Uretici_id   INT           = NULL,
    @Kasa_Adedi   INT           = NULL,
    @Aciklama     NVARCHAR(250) = NULL,
    @Islem_Tarihi DATETIME      = NULL,
    @YeniHareket_id INT         OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Hareket_tipi NOT IN (N'GIRIS', N'CIKIS', N'FIRE', N'IADE')
        THROW 50010, N'Geçersiz hareket tipi. GIRIS, CIKIS, FIRE veya IADE olmalı.', 1;

    IF @Miktar_kg <= 0
        THROW 50011, N'Miktar 0''dan büyük olmalı.', 1;

    IF @Hareket_tipi = N'GIRIS' AND @Uretici_id IS NULL
        THROW 50012, N'Giriş hareketi için üretici seçilmelidir.', 1;

    IF @Uretici_id IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Ureticiler_table WHERE Uretici_id = @Uretici_id)
        THROW 50013, N'Üretici bulunamadı.', 1;

    INSERT INTO dbo.Stok_Hareketleri_table
        (Urun_id, Uretici_id, Hareket_tipi, Miktar_kg, Kasa_Adedi, Islem_Tarihi, Aciklama)
    VALUES
        (@Urun_id, @Uretici_id, @Hareket_tipi, @Miktar_kg, @Kasa_Adedi,
         ISNULL(@Islem_Tarihi, GETDATE()), @Aciklama);

    SET @YeniHareket_id = CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_StokHareketGuncelle
    @Hareket_id   INT,
    @Urun_id      INT,
    @Hareket_tipi NVARCHAR(10),
    @Miktar_kg    DECIMAL(12,2),
    @Uretici_id   INT           = NULL,
    @Kasa_Adedi   INT           = NULL,
    @Aciklama     NVARCHAR(250) = NULL,
    @Islem_Tarihi DATETIME      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Hareket_tipi NOT IN (N'GIRIS', N'CIKIS', N'FIRE', N'IADE')
        THROW 50010, N'Geçersiz hareket tipi. GIRIS, CIKIS, FIRE veya IADE olmalı.', 1;

    IF @Miktar_kg <= 0
        THROW 50011, N'Miktar 0''dan büyük olmalı.', 1;

    IF @Hareket_tipi = N'GIRIS' AND @Uretici_id IS NULL
        THROW 50012, N'Giriş hareketi için üretici seçilmelidir.', 1;

    UPDATE dbo.Stok_Hareketleri_table
       SET Urun_id      = @Urun_id,
           Uretici_id   = @Uretici_id,
           Hareket_tipi = @Hareket_tipi,
           Miktar_kg    = @Miktar_kg,
           Kasa_Adedi   = @Kasa_Adedi,
           Aciklama     = @Aciklama,
           Islem_Tarihi = ISNULL(@Islem_Tarihi, Islem_Tarihi)
     WHERE Hareket_id = @Hareket_id;

    IF @@ROWCOUNT = 0
        THROW 50014, N'Stok hareketi bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_StokHareketListele
    @Baslangic DATETIME = NULL,
    @Bitis     DATETIME = NULL,
    @Urun_id   INT      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT h.Hareket_id,
           h.Islem_Tarihi,
           u.Urun_Adi,
           h.Hareket_tipi,
           h.Miktar_kg,
           h.Kasa_Adedi,
           ure.Ad_Soyad AS Uretici,
           h.Aciklama,
           h.Satis_Detay_id
      FROM dbo.Stok_Hareketleri_table h
      JOIN dbo.Urunler_table u        ON u.Urun_id = h.Urun_id
      LEFT JOIN dbo.Ureticiler_table ure ON ure.Uretici_id = h.Uretici_id
     WHERE (@Baslangic IS NULL OR h.Islem_Tarihi >= @Baslangic)
       AND (@Bitis     IS NULL OR h.Islem_Tarihi <  DATEADD(DAY, 1, @Bitis))
       AND (@Urun_id   IS NULL OR h.Urun_id = @Urun_id)
     ORDER BY h.Islem_Tarihi DESC, h.Hareket_id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_StokHareketSil
    @Hareket_id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Stok_Hareketleri_table WHERE Satis_Detay_id IS NOT NULL AND Hareket_id = @Hareket_id)
        THROW 50015, N'Satışa bağlı stok hareketi buradan silinemez; satış kalemini silin.', 1;

    DELETE FROM dbo.Stok_Hareketleri_table WHERE Hareket_id = @Hareket_id;

    IF @@ROWCOUNT = 0
        THROW 50014, N'Stok hareketi bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UreticiAra
    @Arama NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Uretici_id, Ad_Soyad, Telefon, Bolge, Tc_VergiNo
      FROM dbo.Ureticiler_table
     WHERE Ad_Soyad LIKE N'%' + @Arama + N'%'
        OR Bolge LIKE N'%' + @Arama + N'%'
        OR Tc_VergiNo LIKE N'%' + @Arama + N'%'
     ORDER BY Ad_Soyad;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UreticiEkle
    @Ad_Soyad    NVARCHAR(150),
    @Telefon     NVARCHAR(20),
    @Bolge       NVARCHAR(100),
    @Tc_VergiNo  NVARCHAR(20),
    @YeniUretici_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Ureticiler_table (Ad_Soyad, Telefon, Bolge, Tc_VergiNo)
    VALUES (@Ad_Soyad, @Telefon, @Bolge, @Tc_VergiNo);

    SET @YeniUretici_id = CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UreticiGuncelle
    @Uretici_id INT,
    @Ad_Soyad   NVARCHAR(150),
    @Telefon    NVARCHAR(20),
    @Bolge      NVARCHAR(100),
    @Tc_VergiNo NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Ureticiler_table
       SET Ad_Soyad = @Ad_Soyad,
           Telefon = @Telefon,
           Bolge = @Bolge,
           Tc_VergiNo = @Tc_VergiNo
     WHERE Uretici_id = @Uretici_id;

    IF @@ROWCOUNT = 0
        THROW 50002, N'Üretici bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UreticiListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Uretici_id, Ad_Soyad, Telefon, Bolge, Tc_VergiNo
      FROM dbo.Ureticiler_table
     ORDER BY Ad_Soyad;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UreticiSil
    @Uretici_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Ureticiler_table WHERE Uretici_id = @Uretici_id;

    IF @@ROWCOUNT = 0
        THROW 50002, N'Üretici bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UrunAra
    @Arama NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Urun_id, Urun_Adi, Kategori, Kalite_Sinifi, Birim_Fiyat, Stok_kg
      FROM dbo.Urunler_table
     WHERE Urun_Adi LIKE N'%' + @Arama + N'%'
        OR Kategori LIKE N'%' + @Arama + N'%'
        OR Kalite_Sinifi LIKE N'%' + @Arama + N'%'
     ORDER BY Urun_Adi;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UrunEkle
    @Urun_Adi     NVARCHAR(100),
    @Kategori     NVARCHAR(50),
    @Birim_Fiyat  DECIMAL(10,2),
    @Kalite_Sinifi NVARCHAR(30)  = N'1.Kalite',
    @Stok_kg      DECIMAL(12,2)  = 0,
    @YeniUrun_id  INT            OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Urunler_table (Urun_Adi, Kategori, Kalite_Sinifi, Birim_Fiyat, Stok_kg)
    VALUES (@Urun_Adi, @Kategori, @Kalite_Sinifi, @Birim_Fiyat, @Stok_kg);

    SET @YeniUrun_id = CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UrunGuncelle
    @Urun_id       INT,
    @Urun_Adi      NVARCHAR(100),
    @Kategori      NVARCHAR(50),
    @Kalite_Sinifi NVARCHAR(30),
    @Birim_Fiyat   DECIMAL(10,2),
    @Stok_kg       DECIMAL(12,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Urunler_table
       SET Urun_Adi     = @Urun_Adi,
           Kategori     = @Kategori,
           Kalite_Sinifi = @Kalite_Sinifi,
           Birim_Fiyat  = @Birim_Fiyat,
           Stok_kg      = COALESCE(@Stok_kg, Stok_kg)
     WHERE Urun_id = @Urun_id;

    IF @@ROWCOUNT = 0
        THROW 50001, N'Ürün bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UrunListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Urun_id, Urun_Adi, Kategori, Kalite_Sinifi, Birim_Fiyat, Stok_kg
      FROM dbo.Urunler_table
     ORDER BY Kategori, Urun_Adi;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_UrunSil
    @Urun_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Urunler_table WHERE Urun_id = @Urun_id;

    IF @@ROWCOUNT = 0
        THROW 50001, N'Ürün bulunamadı.', 1;
END
GO
