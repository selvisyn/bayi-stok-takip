namespace BayiStok.Api.Models;

// Veritabanındaki Siparisler tablosunun bir satırı: hangi bayi, ne zaman sipariş verdi.
public class Siparis
{
    public int Id { get; set; }

    public int BayiId { get; set; }
    public Bayi? Bayi { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;
    public string Durum { get; set; } = "Yeni";

    // Bir siparişte birden fazla ürün olabilir.
    public List<SiparisKalemi> Kalemler { get; set; } = [];
}
