namespace BayiStok.Api.Models;

// Stoğa giren (+) ya da stoktan çıkan (-) bir hareketin kaydı.
public class StokHareketi
{
    public int Id { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    // Hareket bir siparişten geldiyse dolu, elle girildiyse boş olur.
    public int? SiparisId { get; set; }
    public Siparis? Siparis { get; set; }

    public int Miktar { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public string? Aciklama { get; set; }
}
