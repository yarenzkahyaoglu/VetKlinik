using VetKlinik.Core.Dtos;

namespace VetKlinik.Core.Interfaces;

public interface IVeterinerService
{
    Task<IReadOnlyList<VeterinerDto>> ListeleAsync(string? uzmanlik = null);
    Task<IReadOnlyList<UygunSaatDto>> UygunSaatlerAsync(int hizmetId, DateOnly tarih);
}
