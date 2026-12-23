using System.ComponentModel.DataAnnotations;

namespace BayiStok.Api.Dtos;

// Depoya yeni mal geldiğinde gönderilen bilgiler.
public class StokGirisiIstegi
{
    [Range(1, 100000)]
    public int Miktar { get; set; }

    [StringLength(250)]
    public string? Aciklama { get; set; }
}
