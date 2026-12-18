using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Enums;
using VetKlinik.Data;
using VetKlinik.Web.Models;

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var randevu = await db.Randevular.FindAsync(id);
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
    public async Task<IActionResult> Reddet(int id, string? sebep)
    {
        var randevu = await db.Randevular.FindAsync(id);
        if (randevu is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(sebep))
        {
            TempData["Hata"] = "Reddetmek için sebep yazmalısınız.";
            return RedirectToAction(nameof(Index));
        }

        if (randevu.Durum != RandevuDurumu.Bekliyor && randevu.Durum != RandevuDurumu.Onaylandi)
        {
            TempData["Hata"] = "Sadece bekleyen veya onaylanmış randevular reddedilebilir.";
            return RedirectToAction(nameof(Index));
        }

        randevu.Durum = RandevuDurumu.Reddedildi;
        randevu.MuayeneNotu = sebep.Trim();
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Randevu reddedildi, sebep üyeye gösterilecek.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Takvim(DateOnly? hafta, int? veterinerId)
    {
        var haftaBasi = TakvimViewModel.PazartesiBul(hafta ?? DateOnly.FromDateTime(DateTime.Today));
        var baslangic = haftaBasi.ToDateTime(TimeOnly.MinValue);
        var bitis = baslangic.AddDays(7);

        var sorgu = db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .Where(r => r.Tarih >= baslangic && r.Tarih < bitis
                        && r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi);
        if (veterinerId is not null)
            sorgu = sorgu.Where(r => r.VeterinerId == veterinerId);

        var veterinerler = await db.Veterinerler.OrderBy(v => v.AdSoyad).ToListAsync();
        var mesailer = veterinerler.Where(v => veterinerId is null || v.Id == veterinerId).ToList();

        var model = new TakvimViewModel
        {
            HaftaBasi = haftaBasi,
            VeterinerGoster = veterinerId is null,
            Randevular = await sorgu.ToListAsync()
        };
        if (veterinerId is not null)
            model.RotaDegerleri["veterinerId"] = veterinerId.Value.ToString();
        model.SaatleriAyarla(
            mesailer.Count > 0 ? mesailer.Min(v => v.MesaiBaslangic.Hour) : 9,
            mesailer.Count > 0 ? mesailer.Max(v => v.MesaiBitis.Minute > 0 ? v.MesaiBitis.Hour + 1 : v.MesaiBitis.Hour) : 17);

        ViewBag.Veterinerler = veterinerler;
        ViewBag.VeterinerId = veterinerId;
        return View(model);
    }
}
