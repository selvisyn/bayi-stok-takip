using BayiStok.Api.Data;
using BayiStok.Api.Dtos;
using BayiStok.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SiparislerController(BayiStokDbContext db) : ControllerBase
{
    // GET api/siparisler : siparişleri en yeniden eskiye listeler
    [HttpGet]
    public async Task<ActionResult<List<SiparisDetay>>> Listele()
    {
        return await Detaylandir(db.Siparisler.AsNoTracking().OrderByDescending(s => s.Id)).ToListAsync();
    }

    // GET api/siparisler/1 : tek bir siparişi getirir
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SiparisDetay>> Getir(int id)
    {
        var siparis = await Detaylandir(db.Siparisler.AsNoTracking().Where(s => s.Id == id)).FirstOrDefaultAsync();
        return siparis is null ? NotFound() : siparis;
    }

    // POST api/siparisler : sipariş oluşturur ve stoğu düşürür
    [HttpPost]
    public async Task<ActionResult<SiparisDetay>> Olustur(SiparisOlusturIstegi istek)
    {
        // 1. Bayi var mı?
        var bayi = await db.Bayiler.FindAsync(istek.BayiId);
        if (bayi is null)
            return BadRequest("Bayi bulunamadı.");

        // 2. Aynı ürün iki kez yazıldıysa miktarları birleştir.
        var istenenler = istek.Kalemler
            .GroupBy(k => k.UrunId)
            .Select(g => new { UrunId = g.Key, Miktar = g.Sum(k => k.Miktar) })
            .ToList();

        var urunIdleri = istenenler.Select(i => i.UrunId).ToList();
        var urunler = await db.Urunler.Where(u => urunIdleri.Contains(u.Id)).ToListAsync();

        var siparis = new Siparis { Bayi = bayi };

        // 3. Her ürün için stoğu kontrol et, düş ve hareketini yaz.
        foreach (var istenen in istenenler)
        {
            var urun = urunler.FirstOrDefault(u => u.Id == istenen.UrunId);
            if (urun is null)
                return BadRequest($"{istenen.UrunId} numaralı ürün bulunamadı.");

            if (urun.StokMiktari < istenen.Miktar)
                return Conflict($"{urun.Ad} için stok yetersiz. Stokta {urun.StokMiktari} adet var, {istenen.Miktar} adet istendi.");

            urun.StokMiktari -= istenen.Miktar;

            siparis.Kalemler.Add(new SiparisKalemi
            {
                Urun = urun,
                Miktar = istenen.Miktar,
                BirimFiyat = urun.BirimFiyat
            });

            db.StokHareketleri.Add(new StokHareketi
            {
                Urun = urun,
                Siparis = siparis,
                Miktar = -istenen.Miktar,
                Aciklama = "Sipariş çıkışı"
            });
        }

        db.Siparisler.Add(siparis);

        // 4. Hepsini tek seferde kaydet: ya tamamı kaydolur ya hiçbiri.
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Stok aynı anda başka bir işlemle değişti. Lütfen yeniden deneyin.");
        }

        var detay = await Detaylandir(db.Siparisler.AsNoTracking().Where(s => s.Id == siparis.Id)).FirstAsync();
        return CreatedAtAction(nameof(Getir), new { id = siparis.Id }, detay);
    }

    private static IQueryable<SiparisDetay> Detaylandir(IQueryable<Siparis> siparisler)
    {
        return siparisler.Select(s => new SiparisDetay(
            s.Id,
            s.Bayi!.Unvan,
            s.Tarih,
            s.Durum,
            s.Kalemler.Select(k => new SiparisKalemDetay(k.Urun!.Ad, k.Miktar, k.BirimFiyat)).ToList()));
    }
}
