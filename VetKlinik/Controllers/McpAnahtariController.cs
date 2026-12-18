using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Web.Mcp;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class McpAnahtariController(UserManager<AppUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var kullanici = await userManager.GetUserAsync(User);
        var hash = await userManager.GetAuthenticationTokenAsync(kullanici!, McpAnahtar.Saglayici, McpAnahtar.Ad);
        ViewBag.AnahtarVar = hash is not null;
        ViewBag.SonKullanim = await userManager.GetAuthenticationTokenAsync(kullanici!, McpAnahtar.Saglayici, McpAnahtar.SonKullanim);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur()
    {
        var kullanici = await userManager.GetUserAsync(User);
        var anahtar = McpAnahtar.Uret();
        await userManager.SetAuthenticationTokenAsync(kullanici!, McpAnahtar.Saglayici, McpAnahtar.Ad, McpAnahtar.Hashle(anahtar));
        await userManager.RemoveAuthenticationTokenAsync(kullanici!, McpAnahtar.Saglayici, McpAnahtar.SonKullanim);
        TempData["YeniAnahtar"] = anahtar;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil()
    {
        var kullanici = await userManager.GetUserAsync(User);
        await userManager.RemoveAuthenticationTokenAsync(kullanici!, McpAnahtar.Saglayici, McpAnahtar.Ad);
        await userManager.RemoveAuthenticationTokenAsync(kullanici!, McpAnahtar.Saglayici, McpAnahtar.SonKullanim);
        TempData["Mesaj"] = "Anahtarınız silindi. Bağlı asistanlar artık hesabınıza erişemez.";
        return RedirectToAction(nameof(Index));
    }
}
