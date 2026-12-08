using VetKlinik.Core.Common;
using VetKlinik.Core.Dtos;

namespace VetKlinik.Core.Interfaces;

public interface IHizmetService
{
    Task<IReadOnlyList<HizmetDto>> ListeleAsync();
}
