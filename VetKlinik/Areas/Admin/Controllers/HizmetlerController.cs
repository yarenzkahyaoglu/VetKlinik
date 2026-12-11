using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class HizmetlerController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var hizmetler = await db.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        return View(hizmetler);
    }

    [HttpGet]
    public IActionResult Ekle() => View(new Hizmet { SureDakika = 30 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Hizmet hizmet)
    {
        if (!ModelState.IsValid)
            return View(hizmet);

        db.Hizmetler.Add(hizmet);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Hizmet eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hizmet = await db.Hizmetler.FindAsync(id);
        if (hizmet is null)
            return NotFound();

        return View(hizmet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, Hizmet hizmet)
    {
        if (id != hizmet.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(hizmet);

        var kayit = await db.Hizmetler.FindAsync(id);
        if (kayit is null)
            return NotFound();

        kayit.Ad = hizmet.Ad;
        kayit.SureDakika = hizmet.SureDakika;
        kayit.Ucret = hizmet.Ucret;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Hizmet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var hizmet = await db.Hizmetler.FindAsync(id);
        if (hizmet is null)
            return NotFound();

        ViewBag.RandevuSayisi = await db.Randevular.CountAsync(r => r.HizmetId == id);
        return View(hizmet);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hizmet = await db.Hizmetler.FindAsync(id);
        if (hizmet is null)
            return NotFound();

        if (await db.Randevular.AnyAsync(r => r.HizmetId == id))
        {
            TempData["Hata"] = "Bu hizmete ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        db.Hizmetler.Remove(hizmet);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Hizmet silindi.";
        return RedirectToAction(nameof(Index));
    }
}
