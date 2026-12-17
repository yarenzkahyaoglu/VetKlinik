using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Entities;
using VetKlinik.Core.Enums;
using VetKlinik.Data;

namespace VetKlinik.Web.Services;

public class UygunlukServisi(AppDbContext db)
{
    public async Task<List<Randevu>> GunlukRandevular(int veterinerId, DateOnly tarih)
    {
        var gunBasi = tarih.ToDateTime(TimeOnly.MinValue);
        var gunSonu = gunBasi.AddDays(1);
        return await db.Randevular
            .Include(r => r.Hizmet)
            .Where(r => r.VeterinerId == veterinerId
                        && r.Tarih >= gunBasi && r.Tarih < gunSonu
                        && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi))
            .ToListAsync();
    }

    public static bool BosMu(Veteriner veteriner, Hizmet hizmet, DateTime baslangic, List<Randevu> oGunkuRandevular)
    {
        var bitis = baslangic.AddMinutes(hizmet.SureDakika);
        var tarih = DateOnly.FromDateTime(baslangic);

        if (baslangic <= DateTime.Now)
            return false;
        if (baslangic < tarih.ToDateTime(veteriner.MesaiBaslangic) || bitis > tarih.ToDateTime(veteriner.MesaiBitis))
            return false;

        return !oGunkuRandevular.Any(r => baslangic < r.Tarih.AddMinutes(r.Hizmet!.SureDakika) && r.Tarih < bitis);
    }

    public async Task<List<TimeOnly>> BosSaatler(Veteriner veteriner, Hizmet hizmet, DateOnly tarih)
    {
        var randevular = await GunlukRandevular(veteriner.Id, tarih);
        var saatler = new List<TimeOnly>();
        var aday = tarih.ToDateTime(veteriner.MesaiBaslangic);
        var mesaiBitis = tarih.ToDateTime(veteriner.MesaiBitis);

        while (aday.AddMinutes(hizmet.SureDakika) <= mesaiBitis)
        {
            if (BosMu(veteriner, hizmet, aday, randevular))
                saatler.Add(TimeOnly.FromDateTime(aday));
            aday = aday.AddMinutes(15);
        }

        return saatler;
    }

    public async Task<List<Veteriner>> HizmetiVerenler(int hizmetId) =>
        await db.Veterinerler
            .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();
}
