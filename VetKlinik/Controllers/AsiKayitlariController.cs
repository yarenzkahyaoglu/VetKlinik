using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class AsiKayitlariController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    private string KullaniciId => userManager.GetUserId(User)!;

    private Task<EvcilHayvan?> HayvanimiBul(int hayvanId) =>
        db.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == hayvanId && e.SahipId == KullaniciId);

    private Task<AsiKaydi?> AsimiBul(int id) =>
        db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan!.SahipId == KullaniciId);

    [HttpGet]
    public async Task<IActionResult> Ekle(int hayvanId)
    {
        var hayvan = await HayvanimiBul(hayvanId);
        if (hayvan is null)
            return NotFound();

        ViewBag.HayvanAdi = hayvan.Ad;
        return View(new AsiKaydi
        {
            EvcilHayvanId = hayvan.Id,
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(AsiKaydi asi)
    {
        var hayvan = await HayvanimiBul(asi.EvcilHayvanId);
        if (hayvan is null)
            return NotFound();

        TarihKontrol(asi);
        if (!ModelState.IsValid)
        {
            ViewBag.HayvanAdi = hayvan.Ad;
            return View(asi);
        }

        db.AsiKayitlari.Add(asi);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Aşı kaydı eklendi.";
        return RedirectToAction("Detay", "EvcilHayvanlar", new { id = hayvan.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var asi = await AsimiBul(id);
        if (asi is null)
            return NotFound();

        ViewBag.HayvanAdi = asi.EvcilHayvan!.Ad;
        return View(asi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, AsiKaydi asi)
    {
        if (id != asi.Id)
            return BadRequest();

        var kayit = await AsimiBul(id);
        if (kayit is null)
            return NotFound();

        TarihKontrol(asi);
        if (!ModelState.IsValid)
        {
            ViewBag.HayvanAdi = kayit.EvcilHayvan!.Ad;
            return View(asi);
        }

        kayit.AsiAdi = asi.AsiAdi;
        kayit.YapildigiTarih = asi.YapildigiTarih;
        kayit.SonrakiDozTarihi = asi.SonrakiDozTarihi;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Aşı kaydı güncellendi.";
        return RedirectToAction("Detay", "EvcilHayvanlar", new { id = kayit.EvcilHayvanId });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var asi = await AsimiBul(id);
        if (asi is null)
            return NotFound();

        return View(asi);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var asi = await AsimiBul(id);
        if (asi is null)
            return NotFound();

        var hayvanId = asi.EvcilHayvanId;
        db.AsiKayitlari.Remove(asi);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Aşı kaydı silindi.";
        return RedirectToAction("Detay", "EvcilHayvanlar", new { id = hayvanId });
    }

    private void TarihKontrol(AsiKaydi asi)
    {
        if (asi.YapildigiTarih > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(AsiKaydi.YapildigiTarih), "Yapıldığı tarih bugünden sonra olamaz.");

        if (asi.SonrakiDozTarihi is not null && asi.SonrakiDozTarihi <= asi.YapildigiTarih)
            ModelState.AddModelError(nameof(AsiKaydi.SonrakiDozTarihi), "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır.");
    }
}
