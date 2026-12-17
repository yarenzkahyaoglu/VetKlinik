using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Enums;
using VetKlinik.Data;
using VetKlinik.Web.Dtos;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = Roller.Admin)]
public class RaporApiController(AppDbContext db) : ControllerBase
{
    [HttpGet("hizmetler")]
    public async Task<ActionResult<List<HizmetRaporDto>>> HizmetRaporu(DateOnly? baslangic, DateOnly? bitis)
    {
        if (baslangic is not null && bitis is not null && baslangic > bitis)
            return BadRequest(new { mesaj = "Başlangıç tarihi bitiş tarihinden sonra olamaz." });

        var bas = baslangic?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue;
        var bit = bitis?.AddDays(1).ToDateTime(TimeOnly.MinValue) ?? DateTime.MaxValue;

        var satirlar = await db.Hizmetler
            .Select(h => new
            {
                h.Id,
                h.Ad,
                h.Ucret,
                Toplam = h.Randevular.Count(r => r.Tarih >= bas && r.Tarih < bit),
                Gelirli = h.Randevular.Count(r => r.Tarih >= bas && r.Tarih < bit
                    && (r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi)),
                Iptal = h.Randevular.Count(r => r.Tarih >= bas && r.Tarih < bit
                    && (r.Durum == RandevuDurumu.IptalEdildi || r.Durum == RandevuDurumu.Reddedildi))
            })
            .ToListAsync();

        return satirlar
            .Select(s => new HizmetRaporDto
            {
                HizmetId = s.Id,
                HizmetAdi = s.Ad,
                Ucret = s.Ucret,
                ToplamRandevu = s.Toplam,
                OnaylananVeTamamlanan = s.Gelirli,
                IptalVeRed = s.Iptal,
                Ciro = s.Gelirli * s.Ucret
            })
            .OrderByDescending(r => r.Ciro)
            .ThenBy(r => r.HizmetAdi)
            .ToList();
    }
}
