using System.ComponentModel.DataAnnotations;

namespace BayiStok.Api.Dtos;

// Ürün eklerken ve güncellerken dışarıdan gelen bilgiler.
// Stok miktarı bilerek burada yok: stok yalnızca stok hareketleriyle değişecek.
public class UrunKaydetIstegi
{
    [Required, StringLength(30)]
    public string StokKodu { get; set; } = "";

    [Required, StringLength(150)]
    public string Ad { get; set; } = "";

    [Range(0.0, 999999999.0)]
    public decimal BirimFiyat { get; set; }

    [Range(0, int.MaxValue)]
    public int KritikStok { get; set; }
}
