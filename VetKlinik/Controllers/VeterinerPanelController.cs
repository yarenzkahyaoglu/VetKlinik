using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Core.Enums;
using VetKlinik.Data;
using VetKlinik.Web.Models;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Veteriner)]
public class VeterinerPanelController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    private string KullaniciId => userManager.GetUserId(User)!;

    private IQueryable<Randevu> Randevularim() =>
        db.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(e => e!.Sahip)
            .Include(r => r.Hizmet)
            .Where(r => r.Veteriner!.UserId == KullaniciId);

    public async Task<IActionResult> Index(string zaman = "yaklasan", RandevuDurumu? durum = null)
    {
        var veteriner = await db.Veterinerler.FirstOrDefaultAsync(v => v.UserId == KullaniciId);
        if (veteriner is null)
            return View("KayitYok");

        var sorgu = Randevularim();

        var bugun = DateTime.Today;
        var yarin = bugun.AddDays(1);
        if (zaman == "bugun")
            sorgu = sorgu.Where(r => r.Tarih >= bugun && r.Tarih < yarin);
        else if (zaman == "yaklasan")
            sorgu = sorgu.Where(r => r.Tarih >= bugun);
        else if (zaman == "gecmis")
            sorgu = sorgu.Where(r => r.Tarih < bugun);

        if (durum is not null)
            sorgu = sorgu.Where(r => r.Durum == durum);

        var randevular = zaman == "gecmis"
            ? await sorgu.OrderByDescending(r => r.Tarih).ToListAsync()
            : await sorgu.OrderBy(r => r.Tarih).ToListAsync();

        ViewBag.Veteriner = veteriner;
        ViewBag.Zaman = zaman;
        ViewBag.Durum = durum;
        ViewBag.BekleyenSayisi = await Randevularim().CountAsync(r => r.Durum == RandevuDurumu.Bekliyor);
        ViewBag.BugunSayisi = await Randevularim().CountAsync(r => r.Tarih >= bugun && r.Tarih < yarin
                                                                   && r.Durum == RandevuDurumu.Onaylandi);
        return View(randevular);
    }

    public async Task<IActionResult> Takvim(DateOnly? hafta)
    {
        var veteriner = await db.Veterinerler.FirstOrDefaultAsync(v => v.UserId == KullaniciId);
        if (veteriner is null)
            return View("KayitYok");

        var haftaBasi = TakvimViewModel.PazartesiBul(hafta ?? DateOnly.FromDateTime(DateTime.Today));
        var baslangic = haftaBasi.ToDateTime(TimeOnly.MinValue);
        var bitis = baslangic.AddDays(7);

        var model = new TakvimViewModel
        {
            HaftaBasi = haftaBasi,
            DetayAction = nameof(Detay),
            Randevular = await Randevularim()
                .Where(r => r.Tarih >= baslangic && r.Tarih < bitis
                            && r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi)
                .ToListAsync()
        };
        model.SaatleriAyarla(veteriner.MesaiBaslangic.Hour,
            veteriner.MesaiBitis.Minute > 0 ? veteriner.MesaiBitis.Hour + 1 : veteriner.MesaiBitis.Hour);

        ViewBag.Veteriner = veteriner;
        return View(model);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var randevu = await Randevularim()
            .Include(r => r.EvcilHayvan!.AsiKayitlari)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null)
            return NotFound();

        return View(randevu);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null)
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Sadece onay bekleyen randevular onaylanabilir.";
            return RedirectToAction(nameof(Index));
        }

        randevu.Durum = RandevuDurumu.Onaylandi;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Randevu onaylandı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null)
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Sadece onay bekleyen randevular reddedilebilir.";
            return RedirectToAction(nameof(Index));
        }

        randevu.Durum = RandevuDurumu.Reddedildi;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Randevu reddedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id, string? muayeneNotu)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null)
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Onaylandi)
        {
            TempData["Hata"] = "Sadece onaylanmış randevular tamamlanabilir.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        if (string.IsNullOrWhiteSpace(muayeneNotu))
        {
            TempData["Hata"] = "Randevuyu tamamlamak için muayene notu yazmalısınız.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        if (muayeneNotu.Length > 2000)
        {
            TempData["Hata"] = "Muayene notu en fazla 2000 karakter olabilir.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        randevu.MuayeneNotu = muayeneNotu.Trim();
        randevu.Durum = RandevuDurumu.Tamamlandi;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Muayene notu kaydedildi, randevu tamamlandı.";
        return RedirectToAction(nameof(Detay), new { id });
    }
}
