using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
