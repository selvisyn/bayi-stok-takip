using System.ComponentModel.DataAnnotations;

namespace BayiStok.Api.Dtos;

// Bayi eklerken ve güncellerken dışarıdan gelen bilgiler.
public class BayiKaydetIstegi
{
    [Required, StringLength(30)]
    public string BayiKodu { get; set; } = "";

    [Required, StringLength(200)]
    public string Unvan { get; set; } = "";

    [StringLength(20)]
    public string? Telefon { get; set; }

    [StringLength(150), EmailAddress]
    public string? Eposta { get; set; }
}