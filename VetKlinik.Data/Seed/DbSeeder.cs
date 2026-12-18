using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Core.Enums;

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

        await OrnekVeriAsync(db, userManager);
    }

    private static async Task TestKullanicisiAsync(UserManager<AppUser> userManager, string email, string sifre, string adSoyad, string rol)
    {
        if (await userManager.FindByEmailAsync(email) is not null) return;

        var user = new AppUser { UserName = email, Email = email, AdSoyad = adSoyad, EmailConfirmed = true };
        await userManager.CreateAsync(user, sifre);
        await userManager.AddToRoleAsync(user, rol);
    }

    private const string OrnekSifre = "123";

    private static async Task OrnekVeriAsync(AppDbContext db, UserManager<AppUser> userManager)
    {
        if (await userManager.FindByEmailAsync("zeynep.arslan@vetklinik.com") is not null) return;

        var yeniHizmetler = new List<Hizmet>
        {
            new() { Ad = "Aşı", SureDakika = 30, Ucret = 200 },
            new() { Ad = "Tıraş", SureDakika = 30, Ucret = 500 },
            new() { Ad = "Genel Muayene", SureDakika = 30, Ucret = 450 },
            new() { Ad = "Diş Taşı Temizliği", SureDakika = 60, Ucret = 1200 },
            new() { Ad = "Kısırlaştırma", SureDakika = 90, Ucret = 3000 },
            new() { Ad = "Ultrason", SureDakika = 30, Ucret = 800 },
            new() { Ad = "Kan Tahlili", SureDakika = 20, Ucret = 600 },
            new() { Ad = "Mikroçip Takma", SureDakika = 15, Ucret = 350 },
            new() { Ad = "Tırnak Kesimi", SureDakika = 15, Ucret = 150 }
        };
        foreach (var hizmet in yeniHizmetler)
            if (!await db.Hizmetler.AnyAsync(h => h.Ad == hizmet.Ad))
                db.Hizmetler.Add(hizmet);
        await db.SaveChangesAsync();

        var hizmetler = await db.Hizmetler.ToListAsync();
        List<Hizmet> Sec(params string[] adlar) => hizmetler.Where(h => adlar.Contains(h.Ad)).ToList();

        var veterinerler = new List<Veteriner>
        {
            await VeterinerEkleAsync(db, userManager, "zeynep.arslan@vetklinik.com", "Dr. Zeynep Arslan", "Dahiliye", 9, 17,
                Sec("Genel Muayene", "Aşı", "Kan Tahlili", "Ultrason", "Mikroçip Takma")),
            await VeterinerEkleAsync(db, userManager, "can.yilmaz@vetklinik.com", "Dr. Can Yılmaz", "Cerrahi", 10, 18,
                Sec("Genel Muayene", "Kısırlaştırma", "Diş Taşı Temizliği", "Ultrason")),
            await VeterinerEkleAsync(db, userManager, "elif.demir@vetklinik.com", "Dr. Elif Demir", "Dermatoloji", 8, 16,
                Sec("Genel Muayene", "Aşı", "Tıraş", "Tırnak Kesimi", "Kan Tahlili")),
            await VeterinerEkleAsync(db, userManager, "burak.sahin@vetklinik.com", "Dr. Burak Şahin", "Egzotik Hayvanlar", 12, 20,
                Sec("Genel Muayene", "Mikroçip Takma", "Tırnak Kesimi", "Kan Tahlili"))
        };
        await db.SaveChangesAsync();

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var hayvanlar = new List<EvcilHayvan>();

        var ayse = await UyeEkleAsync(userManager, "ayse.kaya@gmail.com", "Ayşe Kaya");
        hayvanlar.Add(HayvanOlustur(ayse, "Pamuk", "Kedi", "Van Kedisi", bugun.AddYears(-3), 4.2m));
        hayvanlar.Add(HayvanOlustur(ayse, "Zeytin", "Köpek", "Golden Retriever", bugun.AddYears(-5), 31.5m));

        var mert = await UyeEkleAsync(userManager, "mert.ozturk@gmail.com", "Mert Öztürk");
        hayvanlar.Add(HayvanOlustur(mert, "Karabaş", "Köpek", "Kangal", bugun.AddYears(-4), 48m));
        hayvanlar.Add(HayvanOlustur(mert, "Limon", "Kuş", "Muhabbet Kuşu", bugun.AddYears(-1), 0.4m));

        var selin = await UyeEkleAsync(userManager, "selin.aydin@gmail.com", "Selin Aydın");
        hayvanlar.Add(HayvanOlustur(selin, "Tarçın", "Kedi", "British Shorthair", bugun.AddYears(-2), 5.1m));
        hayvanlar.Add(HayvanOlustur(selin, "Fıstık", "Tavşan", "Hollanda Lop", bugun.AddMonths(-18), 1.8m));

        var emre = await UyeEkleAsync(userManager, "emre.celik@gmail.com", "Emre Çelik");
        hayvanlar.Add(HayvanOlustur(emre, "Max", "Köpek", "Alman Kurdu", bugun.AddYears(-6), 36m));

        var deniz = await UyeEkleAsync(userManager, "deniz.koc@gmail.com", "Deniz Koç");
        hayvanlar.Add(HayvanOlustur(deniz, "Duman", "Kedi", "Tekir", bugun.AddYears(-7), 4.8m));
        hayvanlar.Add(HayvanOlustur(deniz, "Bal", "Köpek", "Pomeranian", bugun.AddYears(-2), 2.9m));
        hayvanlar.Add(HayvanOlustur(deniz, "Kaplan", "Sürüngen", "Leopar Gecko", bugun.AddYears(-3), 0.1m));

        var gizem = await UyeEkleAsync(userManager, "gizem.yildiz@gmail.com", "Gizem Yıldız");
        hayvanlar.Add(HayvanOlustur(gizem, "Mia", "Kedi", "Scottish Fold", bugun.AddMonths(-10), 3.2m));
        hayvanlar.Add(HayvanOlustur(gizem, "Çakıl", "Köpek", "Beagle", bugun.AddYears(-3), 12.4m));

        var oguz = await UyeEkleAsync(userManager, "oguz.aksoy@gmail.com", "Oğuz Aksoy");
        hayvanlar.Add(HayvanOlustur(oguz, "Boncuk", "Kedi", "Ankara Kedisi", bugun.AddYears(-1), 3.6m));

        var yaren = await UyeEkleAsync(userManager, "yaren@gmail.com", "Yaren Naz");
        hayvanlar.Add(HayvanOlustur(yaren, "Pamuk", "Kedi", "Tekir", bugun.AddMonths(-6), 3m));
        hayvanlar.Add(HayvanOlustur(yaren, "Leo", "Köpek", "Golden Retriever", bugun.AddYears(-1), 6m));

        hayvanlar[0].KunyeKodu = Guid.NewGuid().ToString("N");
        hayvanlar[0].KunyeIletisim = "0532 111 22 33";
        hayvanlar[0].KunyeNotu = "Çok ürkektir, lütfen yavaşça yaklaşın.";
        hayvanlar[2].KunyeKodu = Guid.NewGuid().ToString("N");
        hayvanlar[2].KunyeIletisim = "0544 222 33 44";
        hayvanlar[2].KunyeNotu = "Arkadaş canlısıdır, ödülle kolayca yanınıza gelir.";

        db.EvcilHayvanlar.AddRange(hayvanlar);
        await db.SaveChangesAsync();

        foreach (var hayvan in hayvanlar)
        {
            var asilar = hayvan.Tur switch
            {
                "Köpek" => new[] { "Karma Aşı (DHPPi)", "Kuduz", "Lyme" },
                "Kedi" => new[] { "Karma Aşı (FVRCP)", "Kuduz", "Lösemi (FeLV)" },
                "Tavşan" => new[] { "Myxomatosis", "RHD" },
                _ => new[] { "Genel Kontrol" }
            };
            for (int i = 0; i < asilar.Length; i++)
            {
                var yapildigi = bugun.AddDays(-30 - i * 60 - hayvan.Ad.Length * 7);
                DateOnly? sonraki = i switch
                {
                    0 => bugun.AddDays(hayvan.Ad.Length * 3 - 6),
                    1 => yapildigi.AddYears(1),
                    _ => null
                };
                db.AsiKayitlari.Add(new AsiKaydi
                {
                    AsiAdi = asilar[i],
                    YapildigiTarih = yapildigi,
                    SonrakiDozTarihi = sonraki,
                    EvcilHayvanId = hayvan.Id
                });
            }
        }
        await db.SaveChangesAsync();

        var notlar = new[]
        {
            "Genel durumu iyi, iştahı yerinde. Bir sonraki kontrol 6 ay sonra.",
            "Kulakta hafif enfeksiyon görüldü, 7 gün damla önerildi.",
            "Diş taşları temizlendi. Kuru mama ile beslenmesi önerildi.",
            "Kan değerleri normal sınırlarda.",
            "Deride kuruluk var, omega-3 takviyesi önerildi.",
            "Kilo biraz fazla, mama miktarı azaltılmalı ve yürüyüş artırılmalı.",
            "Aşısı yapıldı, 24 saat dinlenmesi önerildi.",
            "Tırnakları kesildi, patiler sağlıklı.",
            "Ultrasonda bir sorun görülmedi.",
            "Hafif ishal şikayeti var, 3 gün diyet mama önerildi."
        };

        var rastgele = new Random(2024);
        var saatler = new[] { 1, 3, 5 };
        var simdi = DateTime.Now;

        for (int gun = -75; gun <= 14; gun++)
        {
            var tarih = bugun.AddDays(gun);
            if (tarih.DayOfWeek == DayOfWeek.Sunday) continue;

            var oGunGelenHayvanlar = new List<int>();
            foreach (var veteriner in veterinerler)
            {
                var kisaHizmetler = veteriner.Hizmetler.Where(h => h.SureDakika <= 120).ToList();
                foreach (var saat in saatler)
                {
                    if (rastgele.Next(100) >= 35) continue;

                    var baslangic = tarih.ToDateTime(veteriner.MesaiBaslangic).AddHours(saat);
                    var hayvan = hayvanlar[rastgele.Next(hayvanlar.Count)];
                    if (oGunGelenHayvanlar.Contains(hayvan.Id)) continue;
                    oGunGelenHayvanlar.Add(hayvan.Id);
                    var randevu = new Randevu
                    {
                        Tarih = baslangic,
                        EvcilHayvanId = hayvan.Id,
                        VeterinerId = veteriner.Id,
                        HizmetId = kisaHizmetler[rastgele.Next(kisaHizmetler.Count)].Id
                    };

                    var zar = rastgele.Next(100);
                    if (baslangic < simdi)
                    {
                        if (zar < 75)
                        {
                            randevu.Durum = RandevuDurumu.Tamamlandi;
                            randevu.MuayeneNotu = notlar[rastgele.Next(notlar.Length)];
                            randevu.Kilo = Math.Round(hayvan.Kilo * (1 + gun / 1000m), 1);
                            if (rastgele.Next(100) < 70)
                                randevu.Puan = rastgele.Next(3, 6);
                        }
                        else if (zar < 90)
                            randevu.Durum = RandevuDurumu.IptalEdildi;
                        else
                            randevu.Durum = RandevuDurumu.Reddedildi;
                    }
                    else
                    {
                        if (zar < 50)
                            randevu.Durum = RandevuDurumu.Bekliyor;
                        else if (zar < 92)
                            randevu.Durum = RandevuDurumu.Onaylandi;
                        else
                            randevu.Durum = RandevuDurumu.IptalEdildi;
                        randevu.AsistanlaAlindi = rastgele.Next(100) < 15;
                    }

                    db.Randevular.Add(randevu);
                }
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task<Veteriner> VeterinerEkleAsync(AppDbContext db, UserManager<AppUser> userManager,
        string email, string adSoyad, string uzmanlik, int baslangicSaati, int bitisSaati, List<Hizmet> hizmetler)
    {
        var user = new AppUser { UserName = email, Email = email, AdSoyad = adSoyad, EmailConfirmed = true };
        await userManager.CreateAsync(user, OrnekSifre);
        await userManager.AddToRoleAsync(user, Roller.Veteriner);

        var veteriner = new Veteriner
        {
            AdSoyad = adSoyad,
            Uzmanlik = uzmanlik,
            MesaiBaslangic = new TimeOnly(baslangicSaati, 0),
            MesaiBitis = new TimeOnly(bitisSaati, 0),
            UserId = user.Id,
            Hizmetler = hizmetler
        };
        db.Veterinerler.Add(veteriner);
        return veteriner;
    }

    private static async Task<AppUser> UyeEkleAsync(UserManager<AppUser> userManager, string email, string adSoyad)
    {
        var user = new AppUser { UserName = email, Email = email, AdSoyad = adSoyad, EmailConfirmed = true };
        await userManager.CreateAsync(user, OrnekSifre);
        await userManager.AddToRoleAsync(user, Roller.Uye);
        return user;
    }

    private static EvcilHayvan HayvanOlustur(AppUser sahip, string ad, string tur, string irk, DateOnly dogumTarihi, decimal kilo) =>
        new() { Ad = ad, Tur = tur, Irk = irk, DogumTarihi = dogumTarihi, Kilo = kilo, SahipId = sahip.Id };
}
