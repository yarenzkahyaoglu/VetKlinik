using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Entities;
using VetKlinik.Data;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/veterinerler")]
public class VeterinerApiController(AppDbContext db, UygunlukServisi uygunluk) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VeterinerDto>>> Listele(string? uzmanlik, int? hizmetId)
    {
        var sorgu = db.Veterinerler.Include(v => v.Hizmetler).AsQueryable();

        if (!string.IsNullOrWhiteSpace(uzmanlik))
            sorgu = sorgu.Where(v => v.Uzmanlik.ToLower().Contains(uzmanlik.ToLower()));

        if (hizmetId is not null)
            sorgu = sorgu.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId));

        var veterinerler = await sorgu.OrderBy(v => v.AdSoyad).ToListAsync();

        return veterinerler.Select(DtoyaCevir).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeterinerDto>> Getir(int id)
    {
        var v = await db.Veterinerler.Include(x => x.Hizmetler).FirstOrDefaultAsync(x => x.Id == id);
        if (v is null)
            return NotFound(new { mesaj = "Veteriner bulunamadı." });

        return DtoyaCevir(v);
    }

    [HttpGet("uygun")]
    public async Task<ActionResult<List<UygunVeterinerDto>>> Uygunlar(int? hizmetId, DateOnly? tarih, TimeOnly? saat)
    {
        if (hizmetId is null || tarih is null)
            return BadRequest(new { mesaj = "hizmetId ve tarih parametreleri zorunludur (örnek: ?hizmetId=1&tarih=2026-12-20)." });

        if (tarih < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new { mesaj = "Geçmiş bir tarih için uygunluk sorgulanamaz." });

        var hizmet = await db.Hizmetler.FindAsync(hizmetId);
        if (hizmet is null)
            return NotFound(new { mesaj = "Hizmet bulunamadı." });

        var sonuc = new List<UygunVeterinerDto>();
        foreach (var v in await uygunluk.HizmetiVerenler(hizmet.Id))
        {
            if (saat is not null)
            {
                var randevular = await uygunluk.GunlukRandevular(v.Id, tarih.Value);
                if (!UygunlukServisi.BosMu(v, hizmet, tarih.Value.ToDateTime(saat.Value), randevular))
                    continue;
            }

            var bosSaatler = await uygunluk.BosSaatler(v, hizmet, tarih.Value);
            if (bosSaatler.Count > 0)
                sonuc.Add(new UygunVeterinerDto
                {
                    Id = v.Id,
                    AdSoyad = v.AdSoyad,
                    Uzmanlik = v.Uzmanlik,
                    BosSaatler = bosSaatler.Select(s => s.ToString("HH:mm")).ToList()
                });
        }

        return sonuc;
    }

    private static VeterinerDto DtoyaCevir(Veteriner v) => new VeterinerDto
    {
        Id = v.Id,
        AdSoyad = v.AdSoyad,
        Uzmanlik = v.Uzmanlik,
        MesaiBaslangic = v.MesaiBaslangic.ToString("HH:mm"),
        MesaiBitis = v.MesaiBitis.ToString("HH:mm"),
        Hizmetler = v.Hizmetler.OrderBy(h => h.Ad).Select(h => h.Ad).ToList()
    };
}
