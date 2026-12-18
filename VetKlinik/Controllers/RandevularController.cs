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

[Authorize(Roles = Roller.Uye)]
public class RandevularController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    private string KullaniciId => userManager.GetUserId(User)!;

    private IQueryable<Randevu> Randevularim() =>
        db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .Where(r => r.EvcilHayvan!.SahipId == KullaniciId);

    public async Task<IActionResult> Index()
    {
        var randevular = await Randevularim()
            .OrderByDescending(r => r.Tarih)
            .ToListAsync();
        return View(randevular);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null)
            return NotFound();

        return View(randevu);
    }

    [HttpGet]
    public async Task<IActionResult> Al()
    {
        await ListeleriYukle();
        return View(new RandevuAlViewModel { Tarih = DateOnly.FromDateTime(DateTime.Today.AddDays(1)) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Al(RandevuAlViewModel model)
    {
        if (ModelState.IsValid)
            await RandevuKontrol(model);

        if (!ModelState.IsValid)
        {
            await ListeleriYukle();
            return View(model);
        }

        db.Randevular.Add(new Randevu
        {
            EvcilHayvanId = model.EvcilHayvanId!.Value,
            HizmetId = model.HizmetId!.Value,
            VeterinerId = model.VeterinerId!.Value,
            Tarih = model.Tarih!.Value.ToDateTime(model.Saat!.Value),
            Durum = RandevuDurumu.Bekliyor
        });
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Randevu talebiniz alındı. Veterinerin onayı bekleniyor.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> BosSaatler(int hizmetId, int veterinerId, DateOnly tarih)
    {
        var hizmet = await db.Hizmetler.FindAsync(hizmetId);
        var veteriner = await db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == veterinerId);
        if (hizmet is null || veteriner is null || !veteriner.Hizmetler.Any(h => h.Id == hizmetId))
            return Json(new List<string>());

        var gunBasi = tarih.ToDateTime(TimeOnly.MinValue);
        var gunSonu = gunBasi.AddDays(1);
        var doluSaatler = await db.Randevular
            .Include(r => r.Hizmet)
            .Where(r => r.VeterinerId == veterinerId
                        && r.Tarih >= gunBasi && r.Tarih < gunSonu
                        && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi))
            .ToListAsync();

        var saatler = new List<string>();
        var aday = tarih.ToDateTime(veteriner.MesaiBaslangic);
        var mesaiBitis = tarih.ToDateTime(veteriner.MesaiBitis);
        while (aday.AddMinutes(hizmet.SureDakika) <= mesaiBitis)
        {
            var bitis = aday.AddMinutes(hizmet.SureDakika);
            var dolu = doluSaatler.Any(r => aday < r.Tarih.AddMinutes(r.Hizmet!.SureDakika) && r.Tarih < bitis);
            if (aday > DateTime.Now && !dolu)
                saatler.Add(aday.ToString("HH:mm"));
            aday = aday.AddMinutes(15);
        }

        return Json(saatler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Iptal(int id)
    {
        var randevu = await Randevularim().FirstOrDefaultAsync(r => r.Id == id);
        if (randevu is null)
            return NotFound();

        if (!IptalEdilebilir(randevu))
        {
            TempData["Hata"] = "Bu randevu iptal edilemez. Onaylanmış randevular en geç 2 saat öncesine kadar iptal edilebilir.";
            return RedirectToAction(nameof(Index));
        }

        randevu.Durum = RandevuDurumu.IptalEdildi;
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Randevu iptal edildi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task RandevuKontrol(RandevuAlViewModel model)
    {
        var hayvanBenim = await db.EvcilHayvanlar.AnyAsync(e => e.Id == model.EvcilHayvanId && e.SahipId == KullaniciId);
        if (!hayvanBenim)
        {
            ModelState.AddModelError(nameof(model.EvcilHayvanId), "Geçerli bir evcil hayvan seçin.");
            return;
        }

        var hizmet = await db.Hizmetler.FindAsync(model.HizmetId);
        var veteriner = await db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == model.VeterinerId);
        if (hizmet is null || veteriner is null)
        {
            ModelState.AddModelError("", "Hizmet veya veteriner bulunamadı.");
            return;
        }

        if (!veteriner.Hizmetler.Any(h => h.Id == hizmet.Id))
        {
            ModelState.AddModelError(nameof(model.VeterinerId), "Seçilen veteriner bu hizmeti vermiyor.");
            return;
        }

        var baslangic = model.Tarih!.Value.ToDateTime(model.Saat!.Value);
        var bitis = baslangic.AddMinutes(hizmet.SureDakika);

        if (baslangic <= DateTime.Now)
        {
            ModelState.AddModelError(nameof(model.Tarih), "Geçmiş bir tarih veya saate randevu alınamaz.");
            return;
        }

        var mesaiBaslangic = model.Tarih.Value.ToDateTime(veteriner.MesaiBaslangic);
        var mesaiBitis = model.Tarih.Value.ToDateTime(veteriner.MesaiBitis);
        if (baslangic < mesaiBaslangic || bitis > mesaiBitis)
        {
            ModelState.AddModelError(nameof(model.Saat),
                $"Randevu veterinerin mesai saatleri ({veteriner.MesaiBaslangic:HH:mm} - {veteriner.MesaiBitis:HH:mm}) içinde olmalıdır. Bu hizmet {hizmet.SureDakika} dakika sürüyor.");
            return;
        }

        var gunBasi = model.Tarih.Value.ToDateTime(TimeOnly.MinValue);
        var gunSonu = gunBasi.AddDays(1);
        var oGunkuRandevular = await db.Randevular
            .Include(r => r.Hizmet)
            .Where(r => r.VeterinerId == veteriner.Id
                        && r.Tarih >= gunBasi && r.Tarih < gunSonu
                        && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi))
            .ToListAsync();

        var cakisan = oGunkuRandevular.FirstOrDefault(r =>
            baslangic < r.Tarih.AddMinutes(r.Hizmet!.SureDakika) && r.Tarih < bitis);
        if (cakisan is not null)
        {
            var cakisanBitis = cakisan.Tarih.AddMinutes(cakisan.Hizmet!.SureDakika);
            ModelState.AddModelError(nameof(model.Saat),
                $"Veterinerin {cakisan.Tarih:HH:mm} - {cakisanBitis:HH:mm} arasında başka bir randevusu var. Lütfen başka bir saat seçin.");
        }
    }

    private async Task ListeleriYukle()
    {
        ViewBag.Hayvanlar = await db.EvcilHayvanlar
            .Where(e => e.SahipId == KullaniciId)
            .OrderBy(e => e.Ad)
            .ToListAsync();
        ViewBag.Hizmetler = await db.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        ViewBag.Veterinerler = await db.Veterinerler
            .Include(v => v.Hizmetler)
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();
    }

    public static bool IptalEdilebilir(Randevu r) =>
        r.Durum == RandevuDurumu.Bekliyor
        || (r.Durum == RandevuDurumu.Onaylandi && r.Tarih > DateTime.Now.AddHours(2));
}
