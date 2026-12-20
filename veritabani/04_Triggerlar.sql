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
    SET u.Stok_kg = u.Stok_kg - CASE WHEN d.Hareket_tipi IN ('GIRIS', 'IADE')
                                     THEN d.Miktar_kg ELSE -d.Miktar_kg END
    FROM Urunler_table u
    INNER JOIN deleted d ON u.Urun_id = d.Urun_id;

    UPDATE u
    SET u.Stok_kg = u.Stok_kg + CASE WHEN i.Hareket_tipi IN ('GIRIS', 'IADE')
                                     THEN i.Miktar_kg ELSE -i.Miktar_kg END
    FROM Urunler_table u
    INNER JOIN inserted i ON u.Urun_id = i.Urun_id;

    IF EXISTS (
        SELECT 1
        FROM Urunler_table u
        WHERE u.Stok_kg < 0
          AND (u.Urun_id IN (SELECT Urun_id FROM inserted)
               OR u.Urun_id IN (SELECT Urun_id FROM deleted))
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
    WHERE s.Satis_id IN (SELECT Satis_id FROM inserted)
       OR s.Satis_id IN (SELECT Satis_id FROM deleted);
END
GO

CREATE OR ALTER TRIGGER TRG_MusteriBakiye
ON Satisler_table
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE m
    SET m.Bakiye = m.Bakiye - CASE WHEN d.Odeme_Durumu IN (N'Ödendi', N'İptal')
                                   THEN 0 ELSE d.Toplam_Tutar END
    FROM Musteriler_table m
    INNER JOIN deleted d ON m.Musteri_id = d.Musteri_id;

    UPDATE m
    SET m.Bakiye = m.Bakiye + CASE WHEN i.Odeme_Durumu IN (N'Ödendi', N'İptal')
                                   THEN 0 ELSE i.Toplam_Tutar END
    FROM Musteriler_table m
    INNER JOIN inserted i ON m.Musteri_id = i.Musteri_id;
END
GO
