using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Enums;
using VetKlinik.Data;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class RandevularController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(int? veterinerId, RandevuDurumu? durum)
    {
        var sorgu = db.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(e => e!.Sahip)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (veterinerId is not null)
            sorgu = sorgu.Where(r => r.VeterinerId == veterinerId);
        if (durum is not null)
            sorgu = sorgu.Where(r => r.Durum == durum);

        ViewBag.Veterinerler = await db.Veterinerler.OrderBy(v => v.AdSoyad).ToListAsync();
        ViewBag.VeterinerId = veterinerId;
        ViewBag.Durum = durum;
        return View(await sorgu.OrderByDescending(r => r.Tarih).ToListAsync());
    }
}
