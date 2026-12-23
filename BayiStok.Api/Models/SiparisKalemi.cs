using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Models;

// Siparişin bir satırı: hangi üründen kaç adet.
public class SiparisKalemi
{
    public int Id { get; set; }
    public int SiparisId { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public int Miktar { get; set; }

    // Sipariş anındaki fiyat. Ürünün fiyatı sonradan değişse de eski sipariş değişmez.
    [Precision(18, 2)]
    public decimal BirimFiyat { get; set; }
}
