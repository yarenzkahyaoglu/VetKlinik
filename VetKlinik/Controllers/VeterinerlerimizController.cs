using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Web.Models;

namespace VetKlinik.Web.Controllers;

public class VeterinerlerimizController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var veterinerler = await db.Veterinerler
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerPuanViewModel
            {
                AdSoyad = v.AdSoyad,
                Uzmanlik = v.Uzmanlik,
                MesaiBaslangic = v.MesaiBaslangic,
                MesaiBitis = v.MesaiBitis,
                Hizmetler = v.Hizmetler.Select(h => h.Ad).ToList(),
                Ortalama = v.Randevular.Where(r => r.Puan != null).Average(r => (double?)r.Puan),
                PuanSayisi = v.Randevular.Count(r => r.Puan != null)
            })
            .ToListAsync();

        return View(veterinerler);
    }
}
