using VetKlinik.Core.Common;
using VetKlinik.Core.Dtos;

namespace VetKlinik.Core.Interfaces;

public interface IEvcilHayvanService
{
    Task<Sonuc<AsiTakvimiDto>> AsiTakvimiAsync(string hayvanAdi);
    Task<Sonuc<AsiTakvimiDto>> AsiTakvimiAsync(int evcilHayvanId);
}
