using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Enums;
using VetKlinik.Core.Interfaces;
using VetKlinik.Data;

namespace VetKlinik.Services;

public class RaporService(AppDbContext db) : IRaporService
{
    public async Task<IReadOnlyList<CiroRaporDto>> HizmeteGoreCiroAsync(DateOnly? baslangic, DateOnly? bitis)
    {
        var q = db.Randevular.Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi);
        if (baslangic is { } b) q = q.Where(r => r.Baslangic >= b.ToDateTime(TimeOnly.MinValue));
        if (bitis is { } e) q = q.Where(r => r.Baslangic < e.AddDays(1).ToDateTime(TimeOnly.MinValue));

        var satirlar = await q.Select(r => new { r.Hizmet!.Ad, r.Ucret }).ToListAsync();
        return satirlar.GroupBy(x => x.Ad)
            .Select(g => new CiroRaporDto(g.Key, g.Count(), g.Sum(x => x.Ucret)))
            .OrderByDescending(x => x.ToplamCiro)
            .ToList();
    }
}
