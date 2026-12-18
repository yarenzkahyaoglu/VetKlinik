using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Entities;

namespace VetKlinik.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Hizmet>().Property(h => h.Ucret).HasPrecision(10, 2);
        builder.Entity<EvcilHayvan>().Property(e => e.Kilo).HasPrecision(5, 2);
        builder.Entity<Randevu>().Property(r => r.Kilo).HasPrecision(5, 2);
        builder.Entity<EvcilHayvan>().HasIndex(e => e.KunyeKodu).IsUnique();

        builder.Entity<EvcilHayvan>()
            .HasOne(e => e.Sahip)
            .WithMany(u => u.EvcilHayvanlar)
            .HasForeignKey(e => e.SahipId);

        builder.Entity<Veteriner>()
            .HasOne(v => v.User)
            .WithOne()
            .HasForeignKey<Veteriner>(v => v.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Veteriner>()
            .HasMany(v => v.Hizmetler)
            .WithMany(h => h.Veterinerler)
            .UsingEntity(j => j.ToTable("VeterinerHizmetleri"));

        builder.Entity<Randevu>()
            .HasOne(r => r.Veteriner)
            .WithMany(v => v.Randevular)
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Randevu>()
            .HasOne(r => r.Hizmet)
            .WithMany(h => h.Randevular)
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
