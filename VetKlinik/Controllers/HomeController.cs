using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Web.Helpers;
using VetKlinik.Web.Models;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers;

public class HomeController(AppDbContext db, UygunlukServisi uygunluk) : Controller
{
    public async Task<IActionResult> Index()
    {
        var rol = RolYonlendirme.KullaniciRolu(User);
        if (rol is not null)
            return Redirect(RolYonlendirme.PanelAdresi(rol));

        var simdi = TimeOnly.FromDateTime(DateTime.Now);
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var veterinerler = await db.Veterinerler
            .Include(v => v.Hizmetler)
            .Where(v => v.Hizmetler.Any())
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();

        var model = new AcikDurumViewModel();
        foreach (var v in veterinerler.Where(v => v.MesaiBaslangic <= simdi && simdi < v.MesaiBitis))
        {
            var hizmet = v.Hizmetler.OrderBy(h => h.SureDakika).First();
            var satir = new AcikVeteriner
            {
                AdSoyad = v.AdSoyad,
                Uzmanlik = v.Uzmanlik,
                MesaiBitis = v.MesaiBitis,
                HizmetAdi = hizmet.Ad
            };
            var saatler = await uygunluk.BosSaatler(v, hizmet, bugun);
            if (saatler.Count > 0)
                satir.IlkBosSaat = saatler[0];
            model.Veterinerler.Add(satir);
        }

        if (!model.AcikMi && veterinerler.Count > 0)
        {
            var bugunkuAcilislar = veterinerler.Where(v => v.MesaiBaslangic > simdi).ToList();
            if (bugunkuAcilislar.Count > 0)
            {
                model.SonrakiAcilis = bugunkuAcilislar.Min(v => v.MesaiBaslangic);
            }
            else
            {
                model.SonrakiAcilis = veterinerler.Min(v => v.MesaiBaslangic);
                model.SonrakiAcilisYarin = true;
            }
        }

        return View(model);
    }

    public IActionResult Error() => View();
}
