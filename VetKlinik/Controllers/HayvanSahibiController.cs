using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class HayvanSahibiController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var kullaniciId = userManager.GetUserId(User);
        var sinir = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

        var tumAsilar = await db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .Where(a => a.EvcilHayvan!.SahipId == kullaniciId)
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToListAsync();

        var asilar = new List<AsiKaydi>();
        foreach (var asi in tumAsilar)
        {
            if (asi.SonrakiDozTarihi is null || asi.SonrakiDozTarihi > sinir)
                continue;

            var sonradanYapildi = tumAsilar.Any(b => b.EvcilHayvanId == asi.EvcilHayvanId
                                                    && b.AsiAdi == asi.AsiAdi
                                                    && b.YapildigiTarih > asi.YapildigiTarih);
            if (!sonradanYapildi)
                asilar.Add(asi);
        }

        ViewBag.HayvanVar = await db.EvcilHayvanlar.AnyAsync(e => e.SahipId == kullaniciId);
        return View(asilar);
    }
}
