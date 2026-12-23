using BayiStok.Api.Data;
using BayiStok.Api.Dtos;
using BayiStok.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrunlerController(BayiStokDbContext db) : ControllerBase
{
    // GET api/urunler : bütün ürünleri listeler
    [HttpGet]
    public async Task<ActionResult<List<Urun>>> Listele()
    {
        return await db.Urunler.AsNoTracking().OrderBy(u => u.Ad).ToListAsync();
    }

    // GET api/urunler/3 : tek bir ürünü getirir
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Urun>> Getir(int id)
    {
        var urun = await db.Urunler.FindAsync(id);
        return urun is null ? NotFound() : urun;
    }

    // POST api/urunler : yeni ürün ekler, stoğu 0 olarak başlar
    [HttpPost]
    public async Task<ActionResult<Urun>> Ekle(UrunKaydetIstegi istek)
    {
        if (await db.Urunler.AnyAsync(u => u.StokKodu == istek.StokKodu))
            return Conflict("Bu stok kodu başka bir üründe kullanılıyor.");

        var urun = new Urun
        {
            StokKodu = istek.StokKodu,
            Ad = istek.Ad,
            BirimFiyat = istek.BirimFiyat,
            KritikStok = istek.KritikStok
        };

        db.Urunler.Add(urun);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Getir), new { id = urun.Id }, urun);
    }

    // PUT api/urunler/3 : ürün bilgilerini günceller, stoğa dokunmaz
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, UrunKaydetIstegi istek)
    {
        var urun = await db.Urunler.FindAsync(id);
        if (urun is null)
            return NotFound();

        if (await db.Urunler.AnyAsync(u => u.StokKodu == istek.StokKodu && u.Id != id))
            return Conflict("Bu stok kodu başka bir üründe kullanılıyor.");

        urun.StokKodu = istek.StokKodu;
        urun.Ad = istek.Ad;
        urun.BirimFiyat = istek.BirimFiyat;
        urun.KritikStok = istek.KritikStok;
        await db.SaveChangesAsync();

        return NoContent();
    }

    // GET api/urunler/dusuk-stok : stoğu kritik seviyeye inen ürünleri listeler
    [HttpGet("dusuk-stok")]
    public async Task<ActionResult<List<Urun>>> DusukStok()
    {
        return await db.Urunler.AsNoTracking()
            .Where(u => u.StokMiktari <= u.KritikStok)
            .OrderBy(u => u.StokMiktari)
            .ToListAsync();
    }

    // POST api/urunler/3/stok-girisi : depoya gelen malı stoğa ekler ve hareketini yazar
    [HttpPost("{id:int}/stok-girisi")]
    public async Task<ActionResult<Urun>> StokGirisi(int id, StokGirisiIstegi istek)
    {
        var urun = await db.Urunler.FindAsync(id);
        if (urun is null)
            return NotFound();

        urun.StokMiktari += istek.Miktar;

        db.StokHareketleri.Add(new StokHareketi
        {
            Urun = urun,
            Miktar = istek.Miktar,
            Aciklama = istek.Aciklama ?? "Stok girişi"
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Stok aynı anda başka bir işlemle değişti. Lütfen yeniden deneyin.");
        }

        return urun;
    }
}
