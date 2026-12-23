# Bayi Stok ve Sipariş Takip Sistemi

Bayilerine ürün satan bir dağıtım firması için stok ve sipariş takip uygulaması. Amaç, bayi siparişlerini kaydetmek, sipariş verildikçe stoğu otomatik düşürmek ve siparişleri ERP sistemine aktarılabilecek biçimde sunmak.

> **Durum: İlk sürüm tamamlandı.** Ürün, bayi ve sipariş API'leri çalışıyor; sipariş verilince stok otomatik düşüyor. Siparişler ERP için CSV/JSON olarak dışa aktarılabiliyor ve WPF masaüstü ekranından sipariş girilebiliyor.

![Masaüstü ekranı: solda ürünler ve stoklar, sağda dört ürünlü bir sipariş sepeti](gorseller/masaustu-ekrani.png)

## Teknolojiler

- C# / .NET 10
- ASP.NET Core Web API
- SQL Server (LocalDB)
- Entity Framework Core
- WPF

## Yol haritası

- [x] Veritabanı tasarımı ve örnek kayıtlar
- [x] ASP.NET Core Web API projesinin oluşturulması
- [x] Entity Framework Core ile veritabanı bağlantısı
- [x] Ürün işlemleri (ekleme, listeleme, güncelleme)
- [x] Bayi işlemleri (ekleme, listeleme, güncelleme)
- [x] Sipariş oluşturma ve stoğun otomatik düşmesi
- [x] Depo personeli için WPF masaüstü ekranı (ürün listesi ve sipariş girişi)
- [x] Ekran görüntüsü
- [x] Siparişlerin ERP için CSV/JSON olarak dışa aktarılması
- [x] Stok girişi ve düşük stok raporu

## Veritabanı

```mermaid
erDiagram
    Bayiler ||--o{ Siparisler : verir
    Siparisler ||--o{ SiparisKalemleri : icerir
    Urunler ||--o{ SiparisKalemleri : "yer alir"
    Urunler ||--o{ StokHareketleri : "hareket gorur"
    Siparisler |o--o{ StokHareketleri : olusturur
```

| Tablo | İçerik |
|---|---|
| `Urunler` | Ürün bilgisi, fiyat, güncel stok ve kritik stok seviyesi |
| `Bayiler` | Ürün satılan firmalar |
| `Siparisler` | Siparişi veren bayi, tarih ve durum |
| `SiparisKalemleri` | Siparişteki ürünler, miktar ve sipariş anındaki fiyat |
| `StokHareketleri` | Stoğa giren (+) ve stoktan çıkan (-) her hareket |

Örnek kayıtlardaki firma ve ürünler uydurmadır.

## Çalıştırma

Gerekenler: Visual Studio 2026 (ASP.NET ve web geliştirme ile .NET masaüstü geliştirme paketleri) ve SQL Server LocalDB.

1. Depoyu klonlayın.
2. [`01-veritabani.sql`](veritaban%C4%B1/01-veritabani.sql) dosyasını `(localdb)\MSSQLLocalDB` sunucusunda bir kez çalıştırın.
3. `BayiStok.Api.slnx` dosyasını Visual Studio ile açıp **https** profiliyle başlatın. Tarayıcıda ürün listesi açılır.
4. Masaüstü ekranı için API çalışırken `BayiStok.Masaustu` projesini de başlatın. Ekran veritabanına doğrudan bağlanmaz, API'yi kullanır.

## API

| İstek | Açıklama |
|---|---|
| `GET /api/urunler` | Ürünleri listeler |
| `GET /api/urunler/{id}` | Tek ürünü getirir |
| `POST /api/urunler` | Ürün ekler (stok 0 ile başlar) |
| `PUT /api/urunler/{id}` | Ürün bilgilerini günceller, stoğu değiştirmez |
| `POST /api/urunler/{id}/stok-girisi` | Depoya gelen malı stoğa ekler |
| `GET /api/urunler/dusuk-stok` | Kritik seviyeye inen ürünleri listeler |
| `GET /api/bayiler` | Bayileri listeler |
| `GET /api/bayiler/{id}` | Tek bayiyi getirir |
| `POST /api/bayiler` | Bayi ekler |
| `PUT /api/bayiler/{id}` | Bayi bilgilerini günceller |
| `GET /api/siparisler` | Siparişleri listeler |
| `GET /api/siparisler/{id}` | Tek siparişi getirir |
| `POST /api/siparisler` | Sipariş oluşturur, stoğu düşürür; stok yetersizse reddeder |
| `GET /api/erp/siparisler` | Siparişleri ERP için JSON olarak verir |
| `GET /api/erp/siparisler/csv` | Siparişleri CSV dosyası olarak indirir |

ERP aktarımı örnek amaçlıdır; belirli bir ERP ürününe doğrudan bağlanmaz.

## Geliştiren

Selvinaz Sayın · [GitHub](https://github.com/selvisyn) · [LinkedIn](https://www.linkedin.com/in/selvinaz-sayin)
