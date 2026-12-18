using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class PatiKarnesiController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    public async Task<IActionResult> Index(int id)
    {
        var kullaniciId = userManager.GetUserId(User);
        var hayvan = await db.EvcilHayvanlar
            .Include(e => e.Sahip)
            .Include(e => e.AsiKayitlari)
            .Include(e => e.Randevular).ThenInclude(r => r.Veteriner)
            .Include(e => e.Randevular).ThenInclude(r => r.Hizmet)
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == kullaniciId);
        if (hayvan is null)
            return NotFound();

        return View(hayvan);
    }
}
