namespace BayiStok.Api.Dtos;

// ERP'ye aktarılan bir satır. Siparişteki her ürün ayrı bir satır olur.
public record ErpSiparisSatiri(
    int SiparisNo,
    DateTime Tarih,
    string BayiKodu,
    string BayiUnvan,
    string StokKodu,
    string UrunAdi,
    int Miktar,
    decimal BirimFiyat)
{
    public decimal Tutar => Miktar * BirimFiyat;
}
