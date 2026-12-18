using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class EvcilHayvanlarController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    private string KullaniciId => userManager.GetUserId(User)!;

    private Task<EvcilHayvan?> HayvanimiBul(int id) =>
        db.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == id && e.SahipId == KullaniciId);

    public async Task<IActionResult> Index()
    {
        var hayvanlar = await db.EvcilHayvanlar
            .Where(e => e.SahipId == KullaniciId)
            .OrderBy(e => e.Ad)
            .ToListAsync();
        return View(hayvanlar);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var hayvan = await db.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == KullaniciId);
        if (hayvan is null)
            return NotFound();

        ViewBag.KiloOlcumleri = await db.Randevular
            .Where(r => r.EvcilHayvanId == id && r.Kilo != null)
            .OrderBy(r => r.Tarih)
            .ToListAsync();
        return View(hayvan);
    }

    [HttpGet]
    public IActionResult Ekle() => View(new EvcilHayvan { DogumTarihi = DateOnly.FromDateTime(DateTime.Today) });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(EvcilHayvan hayvan)
    {
        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        TarihKontrol(hayvan);
        if (!ModelState.IsValid)
            return View(hayvan);

        hayvan.SahipId = KullaniciId;
        db.EvcilHayvanlar.Add(hayvan);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Evcil hayvan eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hayvan = await HayvanimiBul(id);
        if (hayvan is null)
            return NotFound();

        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, EvcilHayvan hayvan)
    {
        if (id != hayvan.Id)
            return BadRequest();

        var kayit = await HayvanimiBul(id);
        if (kayit is null)
            return NotFound();

        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        TarihKontrol(hayvan);
        if (!ModelState.IsValid)
            return View(hayvan);

        kayit.Ad = hayvan.Ad;
        kayit.Tur = hayvan.Tur;
        kayit.Irk = hayvan.Irk;
        kayit.DogumTarihi = hayvan.DogumTarihi;
        kayit.Kilo = hayvan.Kilo;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Evcil hayvan güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var hayvan = await HayvanimiBul(id);
        if (hayvan is null)
            return NotFound();

        ViewBag.RandevuSayisi = await db.Randevular.CountAsync(r => r.EvcilHayvanId == id);
        return View(hayvan);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hayvan = await HayvanimiBul(id);
        if (hayvan is null)
            return NotFound();

        if (await db.Randevular.AnyAsync(r => r.EvcilHayvanId == id))
        {
            TempData["Hata"] = "Bu hayvana ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        db.EvcilHayvanlar.Remove(hayvan);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Evcil hayvan silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void TarihKontrol(EvcilHayvan hayvan)
    {
        if (hayvan.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(EvcilHayvan.DogumTarihi), "Doğum tarihi bugünden sonra olamaz.");
    }
}
