using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Web.Helpers;
using VetKlinik.Web.Models;

namespace VetKlinik.Web.Controllers;

public class AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : Controller
{
    [HttpGet]
    public IActionResult Giris(string rol)
    {
        if (!RolYonlendirme.GecerliMi(rol))
            return RedirectToAction("Index", "Home");

        return View(new GirisViewModel { Rol = rol });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisViewModel model)
    {
        if (!RolYonlendirme.GecerliMi(model.Rol))
            return RedirectToAction("Index", "Home");

        if (!ModelState.IsValid)
            return View(model);

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, model.Sifre))
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View(model);
        }

        if (!await userManager.IsInRoleAsync(user, model.Rol))
        {
            ModelState.AddModelError("", $"Bu hesap {RolYonlendirme.Ad(model.Rol)} girişi için yetkili değil.");
            return View(model);
        }

        var sonuc = await signInManager.PasswordSignInAsync(user, model.Sifre, model.BeniHatirla, lockoutOnFailure: false);
        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View(model);
        }

        return Redirect(RolYonlendirme.PanelAdresi(model.Rol));
    }

    [HttpGet]
    public IActionResult Kayit() => View(new KayitViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await userManager.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
            return View(model);
        }

        var user = new AppUser
        {
            AdSoyad = model.AdSoyad,
            UserName = model.Email,
            Email = model.Email
        };

        var sonuc = await userManager.CreateAsync(user, model.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError("", hata.Description);
            return View(model);
        }

        await userManager.AddToRoleAsync(user, Roller.Uye);
        await signInManager.SignInAsync(user, isPersistent: false);

        return Redirect(RolYonlendirme.PanelAdresi(Roller.Uye));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Yetkisiz() => View();
}
