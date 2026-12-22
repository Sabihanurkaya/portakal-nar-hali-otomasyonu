USE Hal_Otomasyonu;
GO

CREATE NONCLUSTERED INDEX IX_Urunler_Kategori_UrunAdi
ON Urunler_table (Kategori, Urun_Adi)
INCLUDE (Kalite_Sinifi, Birim_Fiyat, Stok_kg);
GO

CREATE NONCLUSTERED INDEX IX_Satisler_table_Musteri_Tarih
ON Satisler_table (Musteri_id, Satis_Tarihi)
INCLUDE (Toplam_Tutar, Odeme_Durumu);
GO

CREATE NONCLUSTERED INDEX IX_SatisDetaylari_Satis
ON Satis_Detaylari_table (Satis_id)
INCLUDE (Urun_id, MiktarKg, Birim_Fiyat, Ara_Toplam);
GO

CREATE NONCLUSTERED INDEX IX_StokHareketleri_Urun_Tarih
ON Stok_Hareketleri_table (Urun_id, Islem_Tarihi)
INCLUDE (Hareket_tipi, Miktar_kg);
GO
