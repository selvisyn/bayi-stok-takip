namespace BayiStok.Api.Models;

// Veritabanındaki Bayiler tablosunun bir satırı.
public class Bayi
{
    public int Id { get; set; }
    public string BayiKodu { get; set; } = "";

    public string Unvan { get; set; } = "";

    public string? Telefon { get; set; }
    public string? Eposta { get; set; }
}