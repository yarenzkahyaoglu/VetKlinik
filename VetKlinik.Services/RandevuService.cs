using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Common;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Enums;
using VetKlinik.Core.Interfaces;
using VetKlinik.Data;

namespace VetKlinik.Services;

public class RandevuService(AppDbContext db, ICurrentUser user) : IRandevuService
{
    public async Task<Sonuc<RandevuDto>> OlusturAsync(RandevuOlusturDto dto)
    {
        var hayvan = await db.EvcilHayvanlar.FirstOrDefaultAsync(h => h.Id == dto.EvcilHayvanId && h.SahipId == user.UserId);
        if (hayvan is null) return Sonuc<RandevuDto>.Fail("Evcil hayvan bulunamadı.", HataTuru.BulunamadiVeyaYetkisiz);

        var hizmet = await db.Hizmetler.FindAsync(dto.HizmetId);
        if (hizmet is null) return Sonuc<RandevuDto>.Fail("Hizmet bulunamadı.", HataTuru.Dogrulama);
        var veriyor = await db.VeterinerHizmetleri.AnyAsync(x => x.VeterinerId == dto.VeterinerId && x.HizmetId == dto.HizmetId);
        if (!veriyor) return Sonuc<RandevuDto>.Fail("Seçilen hekim bu hizmeti vermiyor.", HataTuru.Dogrulama);

        var bas = dto.Baslangic;
        var bit = bas.AddMinutes(hizmet.SureDakika);

        var gun = bas.DayOfWeek;
        var sigiyor = await db.Musaitlikler.AnyAsync(m => m.VeterinerId == dto.VeterinerId && m.Gun == gun
            && m.Baslangic <= TimeOnly.FromDateTime(bas) && m.Bitis >= TimeOnly.FromDateTime(bit));
        if (!sigiyor) return Sonuc<RandevuDto>.Fail("Hekim bu saatte müsait değil.", HataTuru.Cakisma);

        var gunBas = bas.Date; var gunBit = gunBas.AddDays(1);
        var oGunku = await db.Randevular
            .Where(r => r.VeterinerId == dto.VeterinerId
                && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                && r.Baslangic >= gunBas && r.Baslangic < gunBit)
            .Select(r => new { r.Baslangic, r.SureDakika })
            .ToListAsync();
        var cakisan = oGunku.FirstOrDefault(r => bas < r.Baslangic.AddMinutes(r.SureDakika) && r.Baslangic < bit);
        if (cakisan is not null)
            return Sonuc<RandevuDto>.Fail(
                $"Hekimin {cakisan.Baslangic:HH:mm}-{cakisan.Baslangic.AddMinutes(cakisan.SureDakika):HH:mm} arasında başka randevusu var.",
                HataTuru.Cakisma);

        throw new NotImplementedException();
    }

    public Task<Sonuc<RandevuDto>> OnaylaAsync(int randevuId) => throw new NotImplementedException();
    public Task<Sonuc<RandevuDto>> ReddetAsync(int randevuId) => throw new NotImplementedException();
    public Task<IReadOnlyList<RandevuDto>> BenimRandevularimAsync() => throw new NotImplementedException();
}
