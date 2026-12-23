# Bayi Stok ve Sipariş Takip Sistemi

Bayilerine ürün satan bir dağıtım firması için stok ve sipariş takip uygulaması. Amaç, bayi siparişlerini kaydetmek, sipariş verildikçe stoğu otomatik düşürmek ve siparişleri ERP sistemine aktarılabilecek biçimde sunmak.

> **Durum: Geliştirme aşamasında.** Ürün, bayi ve sipariş API'leri hazır; sipariş verilince stok otomatik düşüyor. Masaüstü ekranı ve ERP aktarımı sırada.

## Teknolojiler

- C# / .NET 10
- ASP.NET Core Web API
- SQL Server (LocalDB)
- Entity Framework Core
- WPF (planlanıyor)

## Yol haritası

- [x] Veritabanı tasarımı ve örnek kayıtlar
- [x] ASP.NET Core Web API projesinin oluşturulması
- [x] Entity Framework Core ile veritabanı bağlantısı
- [x] Ürün işlemleri (ekleme, listeleme, güncelleme)
- [x] Bayi işlemleri (ekleme, listeleme, güncelleme)
- [x] Sipariş oluşturma ve stoğun otomatik düşmesi
- [ ] Depo personeli için WPF masaüstü ekranı
- [ ] Siparişlerin ERP için CSV/JSON olarak dışa aktarılması
- [ ] Düşük stok raporu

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

Gerekenler: Visual Studio 2026 (ASP.NET ve web geliştirme paketi) ve SQL Server LocalDB.

1. Depoyu klonlayın.
2. [`01-veritabani.sql`](veritaban%C4%B1/01-veritabani.sql) dosyasını `(localdb)\MSSQLLocalDB` sunucusunda bir kez çalıştırın.
3. `BayiStok.Api.slnx` dosyasını Visual Studio ile açıp **https** profiliyle başlatın. Tarayıcıda ürün listesi açılır.

## API

| İstek | Açıklama |
|---|---|
| `GET /api/urunler` | Ürünleri listeler |
| `GET /api/urunler/{id}` | Tek ürünü getirir |
| `POST /api/urunler` | Ürün ekler (stok 0 ile başlar) |
| `PUT /api/urunler/{id}` | Ürün bilgilerini günceller, stoğu değiştirmez |
| `GET /api/bayiler` | Bayileri listeler |
| `GET /api/bayiler/{id}` | Tek bayiyi getirir |
| `POST /api/bayiler` | Bayi ekler |
| `PUT /api/bayiler/{id}` | Bayi bilgilerini günceller |
| `GET /api/siparisler` | Siparişleri listeler |
| `GET /api/siparisler/{id}` | Tek siparişi getirir |
| `POST /api/siparisler` | Sipariş oluşturur, stoğu düşürür; stok yetersizse reddeder |

## Geliştiren

Selvinaz Sayın · [GitHub](https://github.com/selvisyn) · [LinkedIn](https://www.linkedin.com/in/selvinaz-sayin)
