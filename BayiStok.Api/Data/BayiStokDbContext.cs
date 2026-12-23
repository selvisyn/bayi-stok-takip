using BayiStok.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BayiStok.Api.Data;

// Kod ile veritabanı arasındaki köprü. Her DbSet bir tabloya karşılık gelir.
public class BayiStokDbContext(DbContextOptions<BayiStokDbContext> options) : DbContext(options)
{
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Bayi> Bayiler => Set<Bayi>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();
    public DbSet<StokHareketi> StokHareketleri => Set<StokHareketi>();
}
