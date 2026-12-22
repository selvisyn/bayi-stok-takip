using BayiStok.Api.Data;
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
}