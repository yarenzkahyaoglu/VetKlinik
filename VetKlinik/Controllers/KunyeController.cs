using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class KunyeController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    private Task<EvcilHayvan?> HayvanimiBul(int id)
    {
        var kullaniciId = userManager.GetUserId(User);
        return db.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == id && e.SahipId == kullaniciId);
    }

    public async Task<IActionResult> Index(int id)
    {
        var hayvan = await HayvanimiBul(id);
        if (hayvan is null)
            return NotFound();

        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kaydet(int id, string? iletisim, string? not)
    {
        var hayvan = await HayvanimiBul(id);
        if (hayvan is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(iletisim))
        {
            TempData["Hata"] = "Bulan kişinin size ulaşabilmesi için bir iletişim bilgisi yazın.";
            return RedirectToAction(nameof(Index), new { id });
        }

        if (iletisim.Length > 100 || (not?.Length ?? 0) > 300)
        {
            TempData["Hata"] = "İletişim bilgisi en fazla 100, not en fazla 300 karakter olabilir.";
            return RedirectToAction(nameof(Index), new { id });
        }

        hayvan.KunyeIletisim = iletisim.Trim();
        hayvan.KunyeNotu = string.IsNullOrWhiteSpace(not) ? null : not.Trim();
        hayvan.KunyeKodu ??= Guid.NewGuid().ToString("N");
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Künye bilgileri kaydedildi.";
        return RedirectToAction(nameof(Index), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Yenile(int id)
    {
        var hayvan = await HayvanimiBul(id);
        if (hayvan is null)
            return NotFound();

        hayvan.KunyeKodu = Guid.NewGuid().ToString("N");
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Yeni QR kod üretildi. Eski künye artık çalışmaz.";
        return RedirectToAction(nameof(Index), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kapat(int id)
    {
        var hayvan = await HayvanimiBul(id);
        if (hayvan is null)
            return NotFound();

        hayvan.KunyeKodu = null;
        hayvan.KunyeIletisim = null;
        hayvan.KunyeNotu = null;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Künye kapatıldı. QR kod artık hiçbir bilgi göstermez.";
        return RedirectToAction(nameof(Index), new { id });
    }

    [AllowAnonymous]
    [HttpGet("k/{kod}")]
    public async Task<IActionResult> Bul(string kod)
    {
        var hayvan = await db.EvcilHayvanlar.FirstOrDefaultAsync(e => e.KunyeKodu == kod);
        if (hayvan is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("Bulunamadi");
        }

        return View(hayvan);
    }
}
