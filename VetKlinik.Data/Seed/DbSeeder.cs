using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;

namespace VetKlinik.Data.Seed;

public static class DbSeeder
{
    public const string AdminEmail = "b241210094@sakarya.edu.tr";
    public const string AdminSifre = "sau";

    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in new[] { Roller.Admin, Roller.Veteriner, Roller.Uye })
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));

        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        if (await userManager.FindByEmailAsync(AdminEmail) is null)
        {
            var admin = new AppUser { UserName = AdminEmail, Email = AdminEmail, AdSoyad = "Admin", EmailConfirmed = true };
            await userManager.CreateAsync(admin, AdminSifre);
            await userManager.AddToRoleAsync(admin, Roller.Admin);
        }

        await TestKullanicisiAsync(userManager, "veteriner@vetklinik.com", "vet123", "Test Veteriner", Roller.Veteriner);
        await TestKullanicisiAsync(userManager, "uye@vetklinik.com", "uye123", "Test Hayvan Sahibi", Roller.Uye);

        var vetUser = await userManager.FindByEmailAsync("veteriner@vetklinik.com");
        if (vetUser is not null && !await db.Veterinerler.AnyAsync(v => v.UserId == vetUser.Id))
        {
            db.Veterinerler.Add(new Veteriner
            {
                AdSoyad = vetUser.AdSoyad,
                Uzmanlik = "Genel Muayene",
                MesaiBaslangic = new TimeOnly(9, 0),
                MesaiBitis = new TimeOnly(17, 0),
                UserId = vetUser.Id
            });
            await db.SaveChangesAsync();
        }
    }

    private static async Task TestKullanicisiAsync(UserManager<AppUser> userManager, string email, string sifre, string adSoyad, string rol)
    {
        if (await userManager.FindByEmailAsync(email) is not null) return;

        var user = new AppUser { UserName = email, Email = email, AdSoyad = adSoyad, EmailConfirmed = true };
        await userManager.CreateAsync(user, sifre);
        await userManager.AddToRoleAsync(user, rol);
    }
}
