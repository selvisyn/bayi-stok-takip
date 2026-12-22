using BayiStok.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Data;

// Kod ile veritabanı arasındaki köprü. Her DbSet bir tabloya karşılık gelir.
public class BayiStokDbContext(DbContextOptions<BayiStokDbContext> options) : DbContext(options)
{
    public DbSet<Urun> Urunler => Set<Urun>();
}
