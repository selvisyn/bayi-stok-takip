# Bayi Stok ve Sipariş Takip Sistemi

Bayilerine ürün satan bir dağıtım firması için stok ve sipariş takip uygulaması. Amaç, bayi siparişlerini kaydetmek, sipariş verildikçe stoğu otomatik düşürmek ve siparişleri ERP sistemine aktarılabilecek biçimde sunmak.

> **Durum: Geliştirme aşamasında.** Veritabanı ve API projesinin iskeleti hazır. Ürün, bayi ve sipariş işlemleri henüz eklenmedi.

## Teknolojiler

- C# / .NET 10
- ASP.NET Core Web API
- SQL Server (LocalDB)
- Entity Framework Core (planlanıyor)
- WPF (planlanıyor)

## Yol haritası

- [x] Veritabanı tasarımı ve örnek kayıtlar
- [x] ASP.NET Core Web API projesinin oluşturulması
- [ ] Entity Framework Core ile veritabanı bağlantısı
- [ ] Ürün ve bayi işlemleri (ekleme, listeleme, güncelleme)
- [ ] Sipariş oluşturma ve stoğun otomatik düşmesi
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
3. `BayiStok.Api.slnx` dosyasını Visual Studio ile açıp **https** profiliyle başlatın.

## Geliştiren

Selvinaz Sayın · [GitHub](https://github.com/selvisyn) · [LinkedIn](https://www.linkedin.com/in/selvinaz-sayin)
