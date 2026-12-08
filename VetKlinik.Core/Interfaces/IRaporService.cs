using VetKlinik.Core.Dtos;

namespace VetKlinik.Core.Interfaces;

public interface IRaporService
{
    Task<IReadOnlyList<CiroRaporDto>> HizmeteGoreCiroAsync(DateOnly? baslangic, DateOnly? bitis);
}
