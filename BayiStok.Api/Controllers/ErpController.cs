using System.Globalization;
using System.Text;
using BayiStok.Api.Data;
using BayiStok.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Controllers;

// Siparişleri bir ERP programının içeri alabileceği biçimde dışa aktarır.
[ApiController]
[Route("api/[controller]")]
public class ErpController(BayiStokDbContext db) : ControllerBase
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    // GET api/erp/siparisler : siparişleri JSON olarak verir
    [HttpGet("siparisler")]
    public async Task<ActionResult<List<ErpSiparisSatiri>>> Json()
    {
        return await SatirlariGetir();
    }

    // GET api/erp/siparisler/csv : siparişleri Excel'de açılabilen CSV dosyası olarak indirir
    [HttpGet("siparisler/csv")]
    public async Task<IActionResult> Csv()
    {
        var metin = new StringBuilder();
        metin.Append("SiparisNo;Tarih;BayiKodu;BayiUnvan;StokKodu;UrunAdi;Miktar;BirimFiyat;Tutar\r\n");

        foreach (var s in await SatirlariGetir())
        {
            metin.AppendJoin(';',
                s.SiparisNo,
                s.Tarih.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                Hucre(s.BayiKodu),
                Hucre(s.BayiUnvan),
                Hucre(s.StokKodu),
                Hucre(s.UrunAdi),
                s.Miktar,
                s.BirimFiyat.ToString("0.00", Turkce),
                s.Tutar.ToString("0.00", Turkce));
            metin.Append("\r\n");
        }

        // Baştaki BOM, Excel'in Türkçe karakterleri doğru okumasını sağlar.
        byte[] dosya = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(metin.ToString())];
        return File(dosya, "text/csv", "siparisler.csv");
    }

    private async Task<List<ErpSiparisSatiri>> SatirlariGetir()
    {
        var satirlar = await db.Siparisler.AsNoTracking()
            .SelectMany(s => s.Kalemler, (s, k) => new ErpSiparisSatiri(
                s.Id,
                s.Tarih,
                s.Bayi!.BayiKodu,
                s.Bayi.Unvan,
                k.Urun!.StokKodu,
                k.Urun.Ad,
                k.Miktar,
                k.BirimFiyat))
            .ToListAsync();

        return satirlar.OrderBy(s => s.SiparisNo).ToList();
    }

    // İçinde ; " ya da satır sonu geçen yazılar tırnak içine alınır, yoksa sütunlar kayar.
    private static string Hucre(string deger)
    {
        return deger.IndexOfAny([';', '"', '\r', '\n']) >= 0
            ? $"\"{deger.Replace("\"", "\"\"")}\""
            : deger;
    }
}
