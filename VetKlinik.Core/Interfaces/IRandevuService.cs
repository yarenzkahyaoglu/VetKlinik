using VetKlinik.Core.Common;
using VetKlinik.Core.Dtos;

namespace VetKlinik.Core.Interfaces;

public interface IRandevuService
{
    Task<Sonuc<RandevuDto>> OlusturAsync(RandevuOlusturDto dto);
    Task<Sonuc<RandevuDto>> OnaylaAsync(int randevuId);
    Task<Sonuc<RandevuDto>> ReddetAsync(int randevuId);
    Task<IReadOnlyList<RandevuDto>> BenimRandevularimAsync();
}
