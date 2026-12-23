using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Models;

// Veritabanındaki Urunler tablosunun bir satırı.
public class Urun
{
    public int Id { get; set; }
    public string StokKodu { get; set; } = "";
    public string Ad { get; set; } = "";

    [Precision(18, 2)]
    public decimal BirimFiyat { get; set; }

    // İki sipariş aynı anda gelirse stoğun yanlış düşmesini önler.
    [ConcurrencyCheck]
    public int StokMiktari { get; set; }
    public int KritikStok { get; set; }
}
