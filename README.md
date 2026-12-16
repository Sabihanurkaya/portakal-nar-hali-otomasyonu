# Portakal - Nar Hali Otomasyonu

Veritabanı Yönetim Sistemleri dersi final projesi için hazırladığım bir hal otomasyonu. Antalya'daki bir portakal ve nar halinin üretici, ürün, müşteri, stok ve satış kayıtlarını tutmak için yapıyorum.

Bu adımda sadece veritabanı tablolarını oluşturdum ve örnek verileri ekledim.

Veritabanı: **SQL Server Express** (`.\SQLEXPRESS`) - Veritabanı adı: **Hal_Otomasyonu**

## Dosyalar

```
.
├── README.md
├── .gitignore
├── ER_Diyagrami.png          # Tabloların ilişkilerini gösteren diyagram
└── veritabani/
    ├── 01_Tablolar.sql       # Veritabanı ve 6 tablo
    └── 02_Veriler.sql        # Örnek veriler (INSERT cümleleri)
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
- Fiyat, miktar, stok, toplam tutar ve bakiye negatif olamaz.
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

## Şimdilik Durum

- [x] Veritabanı ve 6 tablo
- [x] Tablolar arasındaki foreign key ilişkileri
- [x] Kısıtlar
- [x] ER diyagramı (`ER_Diyagrami.png`)
- [x] Örnek veriler

Sonraki adımlarda otomasyonun diğer kısımlarını ve ekranları ekleyeceğim.