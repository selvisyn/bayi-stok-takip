using BayiStok.Api.Data;
using BayiStok.Api.Dtos;
using BayiStok.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BayilerController(BayiStokDbContext db) : ControllerBase
{
    // GET api/bayiler : bütün bayileri listeler
    [HttpGet]
    public async Task<ActionResult<List<Bayi>>> Listele()
    {
        return await db.Bayiler.AsNoTracking().OrderBy(b => b.Unvan).ToListAsync();
    }

    // GET api/bayiler/1 : tek bir bayiyi getirir
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Bayi>> Getir(int id)
    {
        var bayi = await db.Bayiler.FindAsync(id);
        return bayi is null ? NotFound() : bayi;
    }

    // POST api/bayiler : yeni bayi ekler
    [HttpPost]
    public async Task<ActionResult<Bayi>> Ekle(BayiKaydetIstegi istek)
    {
        if (await db.Bayiler.AnyAsync(b => b.BayiKodu == istek.BayiKodu))
            return Conflict("Bu bayi kodu başka bir bayide kullanılıyor.");

        var bayi = new Bayi
        {
            BayiKodu = istek.BayiKodu,
            Unvan = istek.Unvan,
            Telefon = istek.Telefon,
            Eposta = istek.Eposta
        };

        db.Bayiler.Add(bayi);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Getir), new { id = bayi.Id }, bayi);
    }

    // PUT api/bayiler/1 : bayi bilgilerini günceller
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, BayiKaydetIstegi istek)
    {
        var bayi = await db.Bayiler.FindAsync(id);
        if (bayi is null)
            return NotFound();

        if (await db.Bayiler.AnyAsync(b => b.BayiKodu == istek.BayiKodu && b.Id != id))
            return Conflict("Bu bayi kodu başka bir bayide kullanılıyor.");

        bayi.BayiKodu = istek.BayiKodu;
        bayi.Unvan = istek.Unvan;
        bayi.Telefon = istek.Telefon;
        bayi.Eposta = istek.Eposta;
        await db.SaveChangesAsync();

        return NoContent();
    }
}