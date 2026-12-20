USE Hal_Otomasyonu;
GO

DECLARE @kisitAdi NVARCHAR(200);

SELECT @kisitAdi = name
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID('Urunler_table')
  AND definition LIKE N'%Stok_kg%';

IF @kisitAdi IS NOT NULL
    EXEC(N'ALTER TABLE Urunler_table DROP CONSTRAINT [' + @kisitAdi + N']');
GO

IF COLUMNPROPERTY(OBJECT_ID('Satis_Detaylari_table'), 'Ara_Toplam', 'IsComputed') = 0
BEGIN
    ALTER TABLE Satis_Detaylari_table DROP COLUMN Ara_Toplam;
    ALTER TABLE Satis_Detaylari_table ADD Ara_Toplam AS (MiktarKg * Birim_Fiyat);
END
GO

CREATE OR ALTER TRIGGER TRG_StokGuncelle
ON Stok_Hareketleri_table
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
    SET u.Stok_kg = u.Stok_kg - x.Fark
    FROM Urunler_table u
    INNER JOIN (
        SELECT Urun_id,
               SUM(CASE WHEN Hareket_tipi IN ('GIRIS', 'IADE') THEN Miktar_kg ELSE -Miktar_kg END) AS Fark
        FROM deleted
        GROUP BY Urun_id
    ) x ON u.Urun_id = x.Urun_id;

    UPDATE u
    SET u.Stok_kg = u.Stok_kg + x.Fark
    FROM Urunler_table u
    INNER JOIN (
        SELECT Urun_id,
               SUM(CASE WHEN Hareket_tipi IN ('GIRIS', 'IADE') THEN Miktar_kg ELSE -Miktar_kg END) AS Fark
        FROM inserted
        GROUP BY Urun_id
    ) x ON u.Urun_id = x.Urun_id;

    IF EXISTS (
        SELECT 1
        FROM Urunler_table u
        WHERE u.Stok_kg < 0
          AND u.Urun_id IN (SELECT Urun_id FROM inserted UNION SELECT Urun_id FROM deleted)
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'Stok yetersiz. Bu işlem stoğu eksiye düşürüyor.', 16, 1);
        RETURN;
    END
END
GO

CREATE OR ALTER TRIGGER TRG_SatisToplam
ON Satis_Detaylari_table
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE s
    SET s.Toplam_Tutar = ISNULL((
            SELECT SUM(d.MiktarKg * d.Birim_Fiyat)
            FROM Satis_Detaylari_table d
            WHERE d.Satis_id = s.Satis_id
        ), 0)
    FROM Satisler_table s
    WHERE s.Satis_id IN (
        SELECT Satis_id FROM inserted
        UNION
        SELECT Satis_id FROM deleted
    );
END
GO

CREATE OR ALTER TRIGGER TRG_MusteriBakiye
ON Satisler_table
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE m
    SET m.Bakiye = m.Bakiye - x.Fark
    FROM Musteriler_table m
    INNER JOIN (
        SELECT Musteri_id,
               SUM(CASE WHEN Odeme_Durumu IN (N'Ödendi', N'İptal') THEN 0 ELSE Toplam_Tutar END) AS Fark
        FROM deleted
        GROUP BY Musteri_id
    ) x ON m.Musteri_id = x.Musteri_id;

    UPDATE m
    SET m.Bakiye = m.Bakiye + x.Fark
    FROM Musteriler_table m
    INNER JOIN (
        SELECT Musteri_id,
               SUM(CASE WHEN Odeme_Durumu IN (N'Ödendi', N'İptal') THEN 0 ELSE Toplam_Tutar END) AS Fark
        FROM inserted
        GROUP BY Musteri_id
    ) x ON m.Musteri_id = x.Musteri_id;
END
GO
