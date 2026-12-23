namespace BayiStok.Masaustu;

// API'den gelen ürün
public record Urun(int Id, string StokKodu, string Ad, decimal BirimFiyat, int StokMiktari, int KritikStok)
{
    public bool StokDusuk => StokMiktari <= KritikStok;
}

// API'den gelen bayi
public record Bayi(int Id, string BayiKodu, string Unvan);

// Ekrandaki sepetin bir satırı
public record SepetSatiri(int UrunId, string Urun, int Miktar, decimal BirimFiyat)
{
    public decimal Tutar => Miktar * BirimFiyat;
}

// Sipariş verilince API'nin döndürdüğü bilginin ekranda kullanılan kısmı
public record SiparisSonucu(int Id, decimal Toplam);
