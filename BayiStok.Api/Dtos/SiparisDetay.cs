namespace BayiStok.Api.Dtos;

// Siparişin dışarıya gösterilen hâli.
public record SiparisDetay(int Id, string Bayi, DateTime Tarih, string Durum, List<SiparisKalemDetay> Kalemler)
{
    public decimal Toplam => Kalemler.Sum(k => k.Tutar);
}

public record SiparisKalemDetay(string Urun, int Miktar, decimal BirimFiyat)
{
    public decimal Tutar => Miktar * BirimFiyat;
}
