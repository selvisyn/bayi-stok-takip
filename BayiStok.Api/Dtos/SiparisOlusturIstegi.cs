using System.ComponentModel.DataAnnotations;

namespace BayiStok.Api.Dtos;

// Sipariş verirken dışarıdan gelen bilgiler. Fiyat burada yok: fiyatı istek sahibi değil, ürün kaydı belirler.
public class SiparisOlusturIstegi
{
    public int BayiId { get; set; }

    [Required, MinLength(1)]
    public List<SiparisKalemIstegi> Kalemler { get; set; } = [];
}

public class SiparisKalemIstegi
{
    public int UrunId { get; set; }

    [Range(1, 100000)]
    public int Miktar { get; set; }
}
