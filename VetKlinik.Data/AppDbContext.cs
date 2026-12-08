using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Entities;

namespace VetKlinik.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Klinik> Klinikler => Set<Klinik>();
    public DbSet<CalismaSaati> CalismaSaatleri => Set<CalismaSaati>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<UzmanlikAlani> UzmanlikAlanlari => Set<UzmanlikAlani>();
    public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
    public DbSet<VeterinerHizmet> VeterinerHizmetleri => Set<VeterinerHizmet>();
    public DbSet<Musaitlik> Musaitlikler => Set<Musaitlik>();
    public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Randevu> Randevular => Set<Randevu>();
    public DbSet<MuayeneNotu> MuayeneNotlari => Set<MuayeneNotu>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<VeterinerHizmet>().HasKey(x => new { x.VeterinerId, x.HizmetId });

        b.Entity<Hizmet>().Property(x => x.Ucret).HasPrecision(10, 2);
        b.Entity<Randevu>().Property(x => x.Ucret).HasPrecision(10, 2);
        b.Entity<EvcilHayvan>().Property(x => x.Kilo).HasPrecision(6, 2);

        b.Entity<Randevu>().Ignore(x => x.Bitis);
        b.Entity<Randevu>().HasIndex(x => new { x.VeterinerId, x.Baslangic });
        b.Entity<Randevu>().HasOne(x => x.MuayeneNotu).WithOne(x => x.Randevu)
            .HasForeignKey<MuayeneNotu>(x => x.RandevuId);

        b.Entity<Randevu>().HasOne(x => x.Hizmet).WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<Randevu>().HasOne(x => x.Veteriner).WithMany(v => v.Randevular)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<EvcilHayvan>().HasOne(x => x.Sahip).WithMany(u => u.EvcilHayvanlar)
            .HasForeignKey(x => x.SahipId);
    }
}
