# Portakal - Nar Hali Otomasyonu

Veritabanı Yönetim Sistemleri dersi final projesi için hazırladığım bir hal otomasyonu. Antalya'daki bir portakal ve nar halinin üretici, ürün, müşteri, stok ve satış kayıtlarını tutmak için yapıyorum.

Şu ana kadar projenin hem veritabanı hem de arayüz kısmını tamamladım: 6 tablo, örnek veriler, ekleme/listeleme/güncelleme/silme için 27 stored procedure, 10 rapor prosedürü, otomatik hesaplamalar için 3 trigger, 4 index, 10 özel rapor sorgusu ve 7 WinForms ekranı hazır.

Veritabanı: **SQL Server Express** (`.\SQLEXPRESS`) - Veritabanı adı: **Hal_Otomasyonu**

## Dosyalar

```
.
├── README.md
├── .gitignore
├── ER_Diyagrami.png          # Tabloların ilişkilerini gösteren diyagram
├── otomasyon/
│   ├── PortakalNarHaliOtomasyonu.csproj
│   ├── Program.cs
│   ├── Data/Veritabani.cs
│   ├── FrmAnaMenu.cs + FrmAnaMenu.Designer.cs
│   ├── FrmUrunler.cs + FrmUrunler.Designer.cs
│   ├── FrmUreticiler.cs + FrmUreticiler.Designer.cs
│   ├── FrmMusteriler.cs + FrmMusteriler.Designer.cs
│   ├── FrmStok.cs + FrmStok.Designer.cs
│   ├── FrmSatis.cs + FrmSatis.Designer.cs
│   ├── FrmRaporlar.cs + FrmRaporlar.Designer.cs
│   └── FrmUrunler.resx
└── veritabani/
    ├── 01_Tablolar.sql          # Veritabanı ve 6 tablo
    ├── 02_Veriler.sql           # Örnek veriler (INSERT cümleleri)
    ├── 03_Prosedurler.sql       # CRUD stored procedure'leri (27 adet)
    ├── 04_Triggerlar.sql        # Trigger'lar (stok, satış toplamı, müşteri bakiyesi)
    ├── 05_Indexler.sql          # Index'ler (4 adet)
    ├── 06_Raporlar.sql          # 10 özel rapor sorgusu
    └── 07_RaporProsedurleri.sql # Rapor sorgularının stored procedure hali (10 adet)
```

## Tablolar

| Tablo | Ne tutuyor? | Önemli alanlar |
|---|---|---|
| `Ureticiler_table` | Hale ürün getiren üreticiler | `Uretici_id` (PK), `Tc_VergiNo` (tekil) |
| `Urunler_table` | Portakal ve nar çeşitleri, fiyatı, stoğu | `Urun_id` (PK) |
| `Musteriler_table` | Halden ürün alan müşteriler ve bakiyeleri | `Musteri_id` (PK) |
| `Stok_Hareketleri_table` | Giriş, çıkış, fire ve iade hareketleri | `Hareket_id` (PK), `Urun_id` (FK), `Uretici_id` (FK), `Satis_Detay_id` (FK) |
| `Satisler_table` | Satış fişleri (müşteri, toplam tutar, ödeme durumu) | `Satis_id` (PK), `Musteri_id` (FK) |
| `Satis_Detaylari_table` | Satış fişindeki ürün kalemleri | `Detay_id` (PK), `Satis_id` (FK), `Urun_id` (FK) |

Tablolar arasındaki ilişkiler:

- Bir üretici birden fazla stok hareketi yapabilir.
- Bir ürün birden fazla stok hareketinde ve satış detayında geçebilir.
- Bir müşterinin birden fazla satış fişi olabilir.
- Bir satış fişinde birden fazla ürün kalemi olabilir.
- Satıştan çıkan `CIKIS` hareketi, `Satis_Detay_id` alanıyla ilgili satış detayına bağlıdır.

Kısıtlar:

- `Tc_VergiNo` benzersizdir.
- Aynı ürün aynı kategori ve kalite sınıfıyla iki kez eklenemez.
- Fiyat, miktar, toplam tutar ve bakiye negatif olamaz (CHECK kısıtlarıyla).
- Stok miktarı da negatif olamaz; bu kontrol `TRG_StokGuncelle` trigger'ıyla yapılır.
- `Hareket_tipi` sadece şu değerlerden biri olabilir:
  - `GIRIS`
  - `CIKIS`
  - `FIRE`
  - `IADE`
- `Odeme_Durumu` sadece şu değerlerden biri olabilir:
  - `Beklemede`
  - `Kısmi Ödendi`
  - `Ödendi`
  - `İptal`

Tablolarda toplam **8 CHECK kısıtı** vardır: ürün ve satış detayındaki `Birim_Fiyat >= 0`, satış detayındaki `MiktarKg > 0`, stok hareketindeki `Miktar_kg > 0`, `Hareket_tipi` değerleri, `Bakiye >= 0`, `Toplam_Tutar >= 0` ve `Odeme_Durumu` değerleri.

## ER Diyagramı

SSMS'te `Database Diagrams` ile çizdiğim, tabloların birbirine nasıl bağlandığını gösteren diyagram:

![ER Diyagramı](ER_Diyagrami.png)

## Eklenen Örnek Veriler

- 3 üretici, 5 ürün, 3 müşteri
- 3 satış fişi ve 6 satış detayı
- 12 stok hareketi (5 giriş, 1 fire, 6 çıkış)

Ürünler:

| Ürün | Fiyat | Stok |
|---|---:|---:|
| Finike Portakalı | 25,00 | 750 kg |
| Washington Portakalı | 22,50 | 780 kg |
| Kan Portakalı | 18,00 | 500 kg |
| Hicaz Narı | 35,00 | 620 kg |
| Silifke Aşısı Nar | 28,00 | 680 kg |

Müşteriler: Antalya Hal Toptancılık (7.250,00), Kaya Manav (0,00), Ege Meyve Ltd. Şti. (14.300,00).

Satışlar: 7.250,00 (Beklemede), 5.500,00 (Ödendi), 14.300,00 (Beklemede).

Stok hareketlerinde girişlerde üretici yazılıdır; satış çıkışlarında ve firede üretici boş (`NULL`) bırakılmıştır.

## Stored Procedure'ler

Ödevde istenen kural: **CRUD işlemlerinin tamamı stored procedure kullanılarak yapılacak.** C# ekranları doğrudan `INSERT`, `SELECT`, `UPDATE`, `DELETE` yazmıyor; sadece bu prosedürleri çağırıyor.

CRUD'ın açılımı:

- **C**reate → Ekle
- **R**ead → Listele / Ara
- **U**pdate → Güncelle
- **D**elete → Sil

`veritabani/03_Prosedurler.sql` dosyasında 6 tablo için toplam **27 prosedür** var: her tablo için Ekle, Listele, Güncelle, Sil (6 × 4 = 24) ve Ürün, Üretici, Müşteri için birer arama prosedürü (3). Bunlara ek olarak `07_RaporProsedurleri.sql` dosyasında 10 rapor prosedürü daha vardır; veritabanında toplam **37 stored procedure** bulunur.

### Stored Procedure nedir, ne işe yarar?

Stored procedure (saklı yordam), veritabanında bir isim altında kayıtlı olarak duran ve çağrıldığında çalışan SQL kodlarıdır. Bir işlemi (ekleme, listeleme, güncelleme, silme, hesaplama vb.) tek bir isim altında toplar. Uygulama sadece prosedürün adını çağırır; asıl SQL işlemleri veritabanının içinde çalışır.

Genel olarak kullanım amaçları:

- **Tekrar kullanılabilirlik:** Aynı işlem farklı yerlerden sadece prosedür adı çağrılarak yapılır; aynı SQL kodu tekrar tekrar yazılmaz.
- **Kolay bakım:** Kod veritabanında tek bir yerde durur. Değişiklik gerekirse prosedür güncellenir; uygulamadaki kodları değiştirmek gerekmez.
- **Güvenlik:** Uygulama doğrudan tablolarla uğraşmaz, prosedürü çağırır. Prosedürün içindeki SQL dışarıdan görünmez ve doğrudan değiştirilemez. Parametre kullanımı SQL injection riskini azaltır.
- **Performans:** Prosedürler veritabanı tarafından derlenip saklanır; sık kullanılan işlemler daha hızlı çalışır ve uygulama ile veritabanı arasında daha az veri gidip gelir.
- **Merkezi kural kontrolü:** "Miktar 0'dan büyük olmalı", "kayıt yoksa hata ver" gibi kurallar tek bir yerde, veritabanında kontrol edilir.

Genel CRUD karşılıkları:

- **Ekle prosedürleri:** Tabloya yeni kayıt ekler (`INSERT`).
- **Listele prosedürleri:** Tablodaki kayıtları getirir (`SELECT`).
- **Ara prosedürleri:** Belirli bir kelimeye veya değere göre kayıt arar (`SELECT` + `LIKE`).
- **Güncelle prosedürleri:** Mevcut kaydın bilgilerini değiştirir (`UPDATE`).
- **Sil prosedürleri:** Kaydı tablodan kaldırır (`DELETE`).

Stored procedure'ler bankacılık, e-ticaret, stok, muhasebe ve rezervasyon gibi sistemlerde yaygın olarak kullanılır. Uygulamalar bu prosedürleri SQL'de `EXEC prosedur_adi` ile, C# gibi bir programlama dilinde ise `CommandType.StoredProcedure` ile çağırır.

Kısaca: **Stored procedure'ler, uygulama ile veritabanı arasındaki işlemleri tek bir isim altında toplayan, tekrar kullanılabilir ve güvenli SQL parçalarıdır.**

### Prosedür listesi

| Tablo | Ekle | Listele | Ara | Güncelle | Sil |
|---|---|---|---|---|---|
| Ürünler | `usp_UrunEkle` | `usp_UrunListele` | `usp_UrunAra` | `usp_UrunGuncelle` | `usp_UrunSil` |
| Üreticiler | `usp_UreticiEkle` | `usp_UreticiListele` | `usp_UreticiAra` | `usp_UreticiGuncelle` | `usp_UreticiSil` |
| Müşteriler | `usp_MusteriEkle` | `usp_MusteriListele` | `usp_MusteriAra` | `usp_MusteriGuncelle` | `usp_MusteriSil` |
| Satışlar | `usp_SatisEkle` | `usp_SatisListele` | – | `usp_SatisGuncelle` | `usp_SatisSil` |
| Satış Detayları | `usp_SatisDetayEkle` | `usp_SatisDetayListele` | – | `usp_SatisDetayGuncelle` | `usp_SatisDetaySil` |
| Stok Hareketleri | `usp_StokHareketEkle` | `usp_StokHareketListele` | – | `usp_StokHareketGuncelle` | `usp_StokHareketSil` |

Ek notlar:

- `usp_SatisListele` isteğe bağlı olarak `@Baslangic`, `@Bitis` ve `@Musteri_id` alabilir; boş bırakılırsa tüm satışları getirir.
- `usp_StokHareketListele` isteğe bağlı olarak `@Baslangic`, `@Bitis` ve `@Urun_id` alabilir.
- `usp_SatisDetayListele` hangi satışın kalemleri isteniyorsa `@Satis_id` parametresiyle çağrılır.
- `usp_UrunAra`, `usp_UreticiAra` ve `usp_MusteriAra` tek bir `@Arama` metni alır; ilgili alanlarda `LIKE` ile arama yapar.

### Rapor prosedürleri

`veritabani/07_RaporProsedurleri.sql` dosyasında, 10 özel rapor sorgusunun stored procedure hali olan 10 `usp_Rapor_...` prosedürü vardır. WinForms'taki Raporlar ekranı raporları bu prosedürleri çağırarak gösterir.

| Prosedür | Rapor |
|---|---|
| `usp_Rapor_KategoriStok` | Kategori Stok Özeti |
| `usp_Rapor_UrunSatis` | Ürün Satışları |
| `usp_Rapor_OdemeDurumu` | Ödeme Durumu |
| `usp_Rapor_KategoriSatis` | Kategori Satışları |
| `usp_Rapor_BolgeGiris` | Bölge Girişleri |
| `usp_Rapor_UrunHareket` | Ürün Hareket Toplamları |
| `usp_Rapor_MusteriOzet` | Müşteri Özeti |
| `usp_Rapor_SatilmayanUrunler` | Hiç Satılmayan Ürünler |
| `usp_Rapor_SonAlisveris` | Son Alışveriş Tarihleri |
| `usp_Rapor_AralikSatis` | 1 Aralık 2026 Sonrası Satışlar |

### Kodda geçen temel ifadeler

| İfade | Ne işe yarar? |
|---|---|
| `CREATE OR ALTER PROCEDURE` | Prosedürü oluşturur; aynı isimde varsa günceller. |
| `@parametre` | Prosedüre dışarıdan verilen değer (C# tarafında `Parameters.AddWithValue` ile gönderilir). |
| `OUTPUT` | Prosedürün dışarıya değer geri vermesini sağlar. `Ekle` prosedürlerinde yeni kaydın id'sini almak için kullanılır. |
| `SCOPE_IDENTITY()` | Aynı işlem içinde en son eklenen kaydın `IDENTITY` değerini (id'sini) verir. |
| `SET NOCOUNT ON` | "X satır etkilendi" mesajlarını kapatır; işlemi durdurmaz. |
| `@@ROWCOUNT` | Son işlemden kaç satır etkilendiğini söyler. Güncelleme/silmede `0` ise kayıt bulunamamış demektir. |
| `THROW` | Anlamlı bir hata mesajı fırlatır (örn. "Ürün bulunamadı."). |
| `BEGIN TRY / END TRY` ve `BEGIN CATCH / END CATCH` | Hata olursa yakalanıp işlemin geri alınmasını sağlar. |
| `BEGIN TRANSACTION / COMMIT / ROLLBACK` | Birden fazla tabloya yazan işlemlerde ya hepsinin olmasını ya da hiçbirinin olmamasını sağlar. |

### Prosedürlerin önemli davranışları

- `usp_SatisDetayEkle` satış kalemini eklerken otomatik olarak `CIKIS` tipinde bir stok hareketi de ekler ve bunu `Satis_Detay_id` ile kaleme bağlar.
- `usp_SatisDetayGuncelle` kalem miktarı değişince bağlı `CIKIS` hareketinin miktarını da günceller.
- `usp_SatisDetaySil` önce kaleme bağlı stok hareketini, sonra satış kalemini siler.
- `usp_SatisSil` satışa bağlı stok hareketlerini ve kalemleri, en son da satış fişini siler.
- `usp_StokHareketSil` satışa bağlı bir stok hareketinin doğrudan silinmesini engeller; böyle bir hareket için satış kaleminin silinmesi gerekir.
- `usp_UrunGuncelle` içinde `@Stok_kg` boş (`NULL`) verilirse ürünün stoğuna dokunulmaz.
- Ekleme prosedürlerinin hepsi yeni kaydın id'sini `OUTPUT` parametresiyle geri verir.
- Hatalı veya bulunamayan kayıt durumlarında `THROW` ile Türkçe hata mesajı döner (örn. "Müşteri bulunamadı.", "Miktar 0'dan büyük olmalı.").

> **Not:** Stok düşmesi, ara toplam, fiş toplam tutarı ve müşteri bakiyesi gibi otomatik hesaplamalar prosedürlerin içinde yapılmıyor; aşağıdaki Trigger'lar bölümündeki tetikleyicilerle otomatik yapılıyor. C# WinForms ekranları da bu prosedürleri `CommandType.StoredProcedure` ile çağırıyor; C# içinde doğrudan SQL yazılmıyor.

## Trigger'lar

Trigger (tetikleyici), bir tabloda ekleme, güncelleme veya silme yapıldığında kendiliğinden çalışan SQL kodudur. Yani "bu tabloya bir şey eklenince şunu da otomatik yap" demek için kullanılır. Bu projede 3 trigger var:

| Trigger | Hangi tabloda? | Ne zaman çalışır? | Ne yapar? |
|---|---|---|---|
| `TRG_StokGuncelle` | `Stok_Hareketleri_table` | Hareket eklenince, güncellenince, silinince | `GIRIS` ve `IADE` stoğu artırır; `CIKIS` ve `FIRE` stoğu azaltır. Stok sıfırın altına düşecekse işlemi geri alır ve "Stok yetersiz..." hatası verir. |
| `TRG_SatisToplam` | `Satis_Detaylari_table` | Satış detayı eklenince, güncellenince, silinince | İlgili satış fişinin `Toplam_Tutar` değerini kalemlerden yeniden hesaplar. |
| `TRG_MusteriBakiye` | `Satisler_table` | Satış fişi eklenince, güncellenince, silinince | Müşterinin `Bakiye` değerini günceller. `Ödendi` veya `İptal` olmayan fişlerin toplamını bakiyeye ekler. |

### Trigger'lar nasıl çalışır?

- Trigger içinde iki sanal tablo vardır: `inserted` ve `deleted`.
  - `INSERT` işleminde yeni satırlar `inserted` içindedir, `deleted` boştur.
  - `DELETE` işleminde silinen satırlar `deleted` içindedir, `inserted` boştur.
  - `UPDATE` işleminde eski satırlar `deleted`, yeni satırlar `inserted` içindedir.
- `TRG_StokGuncelle` önce eski hareketlerin stoğa etkisini geri alır (`deleted`), sonra yeni hareketlerin etkisini uygular (`inserted`). Böylece ekleme, güncelleme ve silmede stok doğru kalır.
- `TRG_SatisToplam` etkilenen satış fişini bulur ve `MiktarKg * Birim_Fiyat` toplamını `Toplam_Tutar` alanına yazar.
- `TRG_MusteriBakiye` de eski fişlerin bakiyeye etkisini geri alır, yeni fişlerinkini ekler.
- `Ara_Toplam` canlı veritabanında hesaplanan (computed) kolondur; SQL Server bu kolonu `MiktarKg * Birim_Fiyat` olarak kendisi hesaplar. Bu yüzden trigger'da ayrıca güncellenmez.

## Index'ler

Index (dizin), kitabın sonundaki dizin gibi düşünülebilir: tablodaki verileri değiştirmez, arama ve sıralamayı hızlandırır. `veritabani/05_Indexler.sql` dosyasında 4 farklı tabloda birer nonclustered index var:

| Index | Tablo | Anahtar kolonlar | INCLUDE kolonlar | Ne için kullanılır? |
|---|---|---|---|---|
| `IX_Urunler_Kategori_UrunAdi` | `Urunler_table` | `Kategori, Urun_Adi` | `Kalite_Sinifi, Birim_Fiyat, Stok_kg` | Ürünleri kategori ve ürün adına göre sıralayıp listelerken |
| `IX_Satisler_table_Musteri_Tarih` | `Satisler_table` | `Musteri_id, Satis_Tarihi` | `Toplam_Tutar, Odeme_Durumu` | Satışları müşteri ve tarih aralığına göre listelerken |
| `IX_SatisDetaylari_Satis` | `Satis_Detaylari_table` | `Satis_id` | `Urun_id, MiktarKg, Birim_Fiyat, Ara_Toplam` | Bir satışın kalemlerini listelerken ve satış–detay birleştirmelerinde |
| `IX_StokHareketleri_Urun_Tarih` | `Stok_Hareketleri_table` | `Urun_id, Islem_Tarihi` | `Hareket_tipi, Miktar_kg` | Stok hareketlerini ürün ve tarih aralığına göre listelerken |

Kodda kullanılan yapı:

```sql
CREATE NONCLUSTERED INDEX IX_Urunler_Kategori_UrunAdi
ON Urunler_table (Kategori, Urun_Adi)
INCLUDE (Kalite_Sinifi, Birim_Fiyat, Stok_kg);
```

- **NONCLUSTERED:** Tablodaki satırların fiziksel sırasını değiştirmeyen ayrı bir index listesi oluşturur.
- **ON Tablo (kolonlar):** Arama ve sıralamada kullanılan anahtar kolonlardır.
- **INCLUDE (kolonlar):** Sorguda istenen ek kolonlardır; tabloya geri gidilmeden index içinden okunabilir.

Dört index de `CREATE NONCLUSTERED INDEX ... ON ... INCLUDE (...)` yapısındadır ve her biri farklı bir tablodadır. Bu index'ler `usp_UrunListele`, `usp_SatisListele`, `usp_SatisDetayListele` ve `usp_StokHareketListele` prosedürlerinin kullandığı filtre ve sıralamaları destekler. Primary key'ler ve unique kısıtları (`Tc_VergiNo`, ürün adı–kategori–kalite) için SQL Server'ın otomatik oluşturduğu index'ler bu 4 index'e dahil değildir.

## Özel Sorgular

Raporlama için 10 özel sorgu hazırladım; kodları `veritabani/06_Raporlar.sql` dosyasında. Aynı sorguların stored procedure hali `veritabani/07_RaporProsedurleri.sql` dosyasında ve WinForms'taki Raporlar ekranı bu prosedürleri kullanıyor.

| # | Zorluk | Soru | Kullanılan tablolar |
|---|---|---|---|
| 1 | Orta | Kategorilere göre ürün sayısı, toplam stok kg ve stok değeri nedir? | `Urunler_table` |
| 2 | Zor | Her ürün kaç kez satıldı, toplam kaç kg ve kaç TL? (İptal hariç.) | `Urunler_table`, `Satis_Detaylari_table`, `Satisler_table` |
| 3 | Orta | Ödeme durumuna göre fiş sayısı ve toplam tutar nedir? | `Satisler_table` |
| 4 | Zor | Kategorilere göre toplam satılan kg ve tutar nedir? (İptal hariç.) | `Urunler_table`, `Satis_Detaylari_table`, `Satisler_table` |
| 5 | Orta | Bölgelere göre toplam giriş kg ve kasa sayısı nedir? | `Stok_Hareketleri_table`, `Ureticiler_table` |
| 6 | Zor | Her ürünün hareket tipine göre toplam kg miktarı nedir? | `Stok_Hareketleri_table`, `Urunler_table` |
| 7 | Orta | Müşterilerin fiş sayısı ve toplam alışveriş tutarı nedir? (İptal hariç.) | `Musteriler_table`, `Satisler_table` |
| 8 | Zor | Hiç satılmamış ürünler hangileri? | `Urunler_table`, `Satis_Detaylari_table` |
| 9 | Orta | Her müşterinin son alışveriş tarihi ve toplam tutarı nedir? (İptal hariç.) | `Musteriler_table`, `Satisler_table` |
| 10 | Zor | 1 Aralık 2026'dan itibaren yapılan satışlarda hangi üründen kaç kg satıldı, tutarı ne? (İptal hariç.) | `Satis_Detaylari_table`, `Satisler_table`, `Urunler_table` |

## WinForms Arayüzü

C# WinForms ile 7 ekran hazırladım. Ekranlardaki tüm ekleme, listeleme, arama, güncelleme, silme ve raporlama işlemleri stored procedure'ler çağrılarak yapılır; C# içinde doğrudan SQL (`SELECT`, `INSERT`, `UPDATE`, `DELETE`) yazılmaz. Veritabanı bağlantısı `Microsoft.Data.SqlClient` ile `.\SQLEXPRESS` üzerindeki `Hal_Otomasyonu` veritabanına kurulur.

| Ekran | Görevi |
|---|---|
| `FrmAnaMenu` | Ana menü; diğer ekranları açar ve veritabanı bağlantı durumunu gösterir |
| `FrmUrunler` | Ürün ekleme, listeleme, arama, güncelleme ve silme |
| `FrmUreticiler` | Üretici ekleme, listeleme, arama, güncelleme ve silme |
| `FrmMusteriler` | Müşteri ekleme, listeleme, arama, güncelleme ve silme |
| `FrmSatis` | Satış fişleri ve satış kalemleri (detayları) üzerinde işlemler |
| `FrmStok` | Stok hareketlerini listeleme, ekleme, güncelleme ve silme |
| `FrmRaporlar` | 10 raporu `usp_Rapor_...` prosedürleriyle görüntüleme |

Tablolarda ortak bir tema kullanılıyor: nar kırmızısı başlık satırı, portakal turuncusu seçili satır, açık şeftali tonunda dönüşümlü satırlar.

### Çalıştırma

1. SQL Server Express servisi çalışıyor ve `Hal_Otomasyonu` veritabanı kurulu olmalı.
2. Visual Studio'da `otomasyon/PortakalNarHaliOtomasyonu.csproj` dosyasını açıp **F5** ile çalıştırabilirsin.
3. Terminalden çalıştırmak için:

```powershell
dotnet run --project otomasyon/PortakalNarHaliOtomasyonu.csproj
```

Bağlantı bilgisi `otomasyon/Data/Veritabani.cs` içindedir; varsayılan olarak `.\SQLEXPRESS` üzerindeki `Hal_Otomasyonu` veritabanına Windows kimlik doğrulamasıyla bağlanır. `bin/` ve `obj/` klasörleri `.gitignore` sayesinde depoya eklenmez.

## Durum

- [x] Veritabanı ve 6 tablo
- [x] Tablolar arasındaki foreign key ilişkileri
- [x] Kısıtlar (8 CHECK kısıtı, unique kısıtları)
- [x] ER diyagramı (`ER_Diyagrami.png`)
- [x] Örnek veriler
- [x] Stored procedure'ler (Ekle, Listele, Ara, Güncelle, Sil) – 27 prosedür
- [x] Rapor prosedürleri – 10 prosedür (`07_RaporProsedurleri.sql`)
- [x] Trigger'lar (stok, satış toplamı, müşteri bakiyesi) – 3 trigger
- [x] Index'ler – 4 nonclustered index
- [x] Özel sorgular (10 rapor sorusu) – `06_Raporlar.sql`
- [x] WinForms arayüzü – 7 ekran