using VetKlinik.Core.Common;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;
using VetKlinik.Data;

namespace VetKlinik.Services;

public class EvcilHayvanService(AppDbContext db, ICurrentUser user) : IEvcilHayvanService
{
    public Task<Sonuc<AsiTakvimiDto>> AsiTakvimiAsync(string hayvanAdi)
    {
        throw new NotImplementedException();
    }

    public Task<Sonuc<AsiTakvimiDto>> AsiTakvimiAsync(int evcilHayvanId) => throw new NotImplementedException();
}
