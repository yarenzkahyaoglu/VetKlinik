using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;
using VetKlinik.Data;

namespace VetKlinik.Services;

public class HizmetService(AppDbContext db) : IHizmetService
{
    public async Task<IReadOnlyList<HizmetDto>> ListeleAsync() =>
        await db.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new HizmetDto(h.Id, h.Ad, h.SureDakika, h.Ucret, h.Klinik!.Ad))
            .ToListAsync();
}
