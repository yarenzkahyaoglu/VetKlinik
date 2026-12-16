using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Core.Enums;
using VetKlinik.Data;
using VetKlinik.Web.Models;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class DashboardController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var bugun = DateTime.Today;
        var yarin = bugun.AddDays(1);
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
        var sonrakiAyBasi = ayBasi.AddMonths(1);

        var buAyinUcretleri = await db.Randevular
            .Where(r => r.Tarih >= ayBasi && r.Tarih < sonrakiAyBasi
                        && (r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi))
            .Select(r => r.Hizmet!.Ucret)
            .ToListAsync();

        var model = new AdminOzetViewModel
        {
            UyeSayisi = (await userManager.GetUsersInRoleAsync(Roller.Uye)).Count,
            VeterinerSayisi = await db.Veterinerler.CountAsync(),
            EvcilHayvanSayisi = await db.EvcilHayvanlar.CountAsync(),
            BugunkuRandevuSayisi = await db.Randevular.CountAsync(r => r.Tarih >= bugun && r.Tarih < yarin
                && r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi),
            BekleyenRandevuSayisi = await db.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Bekliyor),
            BuAyinCirosu = buAyinUcretleri.Sum()
        };

        return View(model);
    }
}
