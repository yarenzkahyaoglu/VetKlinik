using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;
using VetKlinik.Data;

namespace VetKlinik.Services;

public class VeterinerService(AppDbContext db) : IVeterinerService
{
    public async Task<IReadOnlyList<VeterinerDto>> ListeleAsync(string? uzmanlik = null)
    {
        var q = db.Veterinerler.AsQueryable();
        if (!string.IsNullOrWhiteSpace(uzmanlik))
            q = q.Where(v => v.UzmanlikAlanlari.Any(u => u.Ad == uzmanlik));
        return await q.OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerDto(v.Id, v.AdSoyad, v.Klinik!.Ad,
                v.UzmanlikAlanlari.Select(u => u.Ad).ToList()))
            .ToListAsync();
    }

    public Task<IReadOnlyList<UygunSaatDto>> UygunSaatlerAsync(int hizmetId, DateOnly tarih)
    {
        throw new NotImplementedException();
    }
}
