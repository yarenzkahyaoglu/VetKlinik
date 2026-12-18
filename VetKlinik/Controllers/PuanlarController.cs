using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Core.Enums;
using VetKlinik.Data;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class PuanlarController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ver(int id, int puan)
    {
        var kullaniciId = userManager.GetUserId(User);
        var randevu = await db.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan!.SahipId == kullaniciId);
        if (randevu is null)
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Tamamlandi)
            TempData["Hata"] = "Sadece tamamlanan randevular puanlanabilir.";
        else if (randevu.Puan is not null)
            TempData["Hata"] = "Bu randevuyu zaten puanladınız.";
        else if (puan < 1 || puan > 5)
            TempData["Hata"] = "Puan 1 ile 5 arasında olmalıdır.";
        else
        {
            randevu.Puan = puan;
            await db.SaveChangesAsync();
            TempData["Mesaj"] = "Puanınız için teşekkürler!";
        }

        return RedirectToAction("Detay", "Randevular", new { id });
    }
}
