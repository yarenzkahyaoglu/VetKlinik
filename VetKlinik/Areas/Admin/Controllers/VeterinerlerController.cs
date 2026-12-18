using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;
using VetKlinik.Web.Models;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class VeterinerlerController(AppDbContext db, UserManager<AppUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var veterinerler = await db.Veterinerler
            .Include(v => v.User)
            .Include(v => v.Hizmetler)
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();

        var puanlar = await db.Randevular
            .Where(r => r.Puan != null)
            .Select(r => new { r.VeterinerId, r.Puan })
            .ToListAsync();
        ViewBag.Ortalamalar = puanlar
            .GroupBy(p => p.VeterinerId)
            .ToDictionary(g => g.Key, g => g.Average(p => p.Puan!.Value));
        return View(veterinerler);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        await HizmetleriYukle();
        return View(new VeterinerViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Şifre zorunludur.");

        MesaiKontrol(model);

        if (await userManager.FindByEmailAsync(model.Email) is not null)
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");

        if (!ModelState.IsValid)
        {
            await HizmetleriYukle();
            return View(model);
        }

        var user = new AppUser
        {
            AdSoyad = model.AdSoyad,
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true
        };

        var sonuc = await userManager.CreateAsync(user, model.Sifre!);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError("", hata.Description);
            await HizmetleriYukle();
            return View(model);
        }

        await userManager.AddToRoleAsync(user, Roller.Veteriner);

        var veteriner = new Veteriner
        {
            AdSoyad = model.AdSoyad,
            Uzmanlik = model.Uzmanlik,
            MesaiBaslangic = model.MesaiBaslangic,
            MesaiBitis = model.MesaiBitis,
            UserId = user.Id,
            Hizmetler = await db.Hizmetler.Where(h => model.SeciliHizmetler.Contains(h.Id)).ToListAsync()
        };

        db.Veterinerler.Add(veteriner);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Veteriner eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var veteriner = await db.Veterinerler
            .Include(v => v.User)
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner is null)
            return NotFound();

        var model = new VeterinerViewModel
        {
            Id = veteriner.Id,
            AdSoyad = veteriner.AdSoyad,
            Email = veteriner.User?.Email ?? "",
            Uzmanlik = veteriner.Uzmanlik,
            MesaiBaslangic = veteriner.MesaiBaslangic,
            MesaiBitis = veteriner.MesaiBitis,
            SeciliHizmetler = veteriner.Hizmetler.Select(h => h.Id).ToList()
        };

        await HizmetleriYukle();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, VeterinerViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        var veteriner = await db.Veterinerler
            .Include(v => v.User)
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner is null)
            return NotFound();

        model.Email = veteriner.User?.Email ?? "";
        ModelState.Remove(nameof(model.Email));
        MesaiKontrol(model);

        if (!ModelState.IsValid)
        {
            await HizmetleriYukle();
            return View(model);
        }

        veteriner.AdSoyad = model.AdSoyad;
        veteriner.Uzmanlik = model.Uzmanlik;
        veteriner.MesaiBaslangic = model.MesaiBaslangic;
        veteriner.MesaiBitis = model.MesaiBitis;
        veteriner.Hizmetler.Clear();
        veteriner.Hizmetler.AddRange(await db.Hizmetler.Where(h => model.SeciliHizmetler.Contains(h.Id)).ToListAsync());

        if (veteriner.User is not null)
        {
            veteriner.User.AdSoyad = model.AdSoyad;

            if (!string.IsNullOrWhiteSpace(model.Sifre))
            {
                await userManager.RemovePasswordAsync(veteriner.User);
                await userManager.AddPasswordAsync(veteriner.User, model.Sifre);
            }
        }

        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Veteriner güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var veteriner = await db.Veterinerler
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner is null)
            return NotFound();

        ViewBag.RandevuSayisi = await db.Randevular.CountAsync(r => r.VeterinerId == id);
        return View(veteriner);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var veteriner = await db.Veterinerler
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner is null)
            return NotFound();

        if (await db.Randevular.AnyAsync(r => r.VeterinerId == id))
        {
            TempData["Hata"] = "Bu veterinere ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        var user = veteriner.User;
        db.Veterinerler.Remove(veteriner);
        await db.SaveChangesAsync();

        if (user is not null)
            await userManager.DeleteAsync(user);

        TempData["Mesaj"] = "Veteriner silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void MesaiKontrol(VeterinerViewModel model)
    {
        if (model.MesaiBitis <= model.MesaiBaslangic)
            ModelState.AddModelError(nameof(model.MesaiBitis), "Mesai bitişi başlangıçtan sonra olmalıdır.");
    }

    private async Task HizmetleriYukle()
    {
        ViewBag.Hizmetler = await db.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
    }
}
