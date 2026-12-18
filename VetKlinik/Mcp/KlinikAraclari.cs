using System.ComponentModel;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VetKlinik.Core.Entities;
using VetKlinik.Core.Enums;
using VetKlinik.Data;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Mcp;

[McpServerToolType]
public class KlinikAraclari(AppDbContext db, UygunlukServisi uygunluk, IHttpContextAccessor http)
{
    private string KullaniciId => http.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [McpServerTool(Name = "hizmetleri_listele", ReadOnly = true)]
    [Description("Klinikteki hizmetleri id, süre ve ücretleriyle listeler.")]
    public async Task<List<HizmetDto>> HizmetleriListele() =>
        await db.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new HizmetDto { Id = h.Id, Ad = h.Ad, SureDakika = h.SureDakika, Ucret = h.Ucret })
            .ToListAsync();

    [McpServerTool(Name = "uygun_veterinerleri_listele", ReadOnly = true)]
    [Description("Seçilen hizmeti veren veterinerleri ve verilen tarihteki boş saatlerini listeler.")]
    public async Task<List<UygunVeterinerDto>> UygunVeterinerleriListele(
        [Description("Hizmet id'si (hizmetleri_listele ile öğrenilir)")] int hizmetId,
        [Description("Tarih, yyyy-MM-dd biçiminde")] DateOnly tarih)
    {
        if (tarih < DateOnly.FromDateTime(DateTime.Today))
            throw new McpException("Geçmiş bir tarih için uygunluk sorgulanamaz.");

        var hizmet = await db.Hizmetler.FindAsync(hizmetId)
            ?? throw new McpException("Hizmet bulunamadı.");

        var sonuc = new List<UygunVeterinerDto>();
        foreach (var v in await uygunluk.HizmetiVerenler(hizmet.Id))
        {
            var bosSaatler = await uygunluk.BosSaatler(v, hizmet, tarih);
            if (bosSaatler.Count > 0)
                sonuc.Add(new UygunVeterinerDto
                {
                    Id = v.Id,
                    AdSoyad = v.AdSoyad,
                    Uzmanlik = v.Uzmanlik,
                    BosSaatler = bosSaatler.Select(s => s.ToString("HH:mm")).ToList()
                });
        }

        return sonuc;
    }

    [McpServerTool(Name = "hayvanlarim_ve_asilari", ReadOnly = true)]
    [Description("Giriş yapan üyenin evcil hayvanlarını ve aşı geçmişlerini getirir.")]
    public async Task<List<AsiGecmisiDto>> HayvanlarimVeAsilari()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var hayvanlar = await db.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .Where(e => e.SahipId == KullaniciId)
            .OrderBy(e => e.Ad)
            .ToListAsync();

        var sonuc = new List<AsiGecmisiDto>();
        foreach (var e in hayvanlar)
        {
            var gecmis = new AsiGecmisiDto { HayvanId = e.Id, HayvanAdi = e.Ad, Tur = e.Tur };
            foreach (var a in e.AsiKayitlari.OrderByDescending(a => a.YapildigiTarih))
            {
                gecmis.Asilar.Add(new AsiDto
                {
                    Id = a.Id,
                    AsiAdi = a.AsiAdi,
                    YapildigiTarih = a.YapildigiTarih,
                    SonrakiDozTarihi = a.SonrakiDozTarihi,
                    DozuGecti = a.SonrakiDozTarihi is not null && a.SonrakiDozTarihi < bugun
                });
            }
            sonuc.Add(gecmis);
        }

        return sonuc;
    }

    [McpServerTool(Name = "randevularim", ReadOnly = true)]
    [Description("Giriş yapan üyenin randevularını yeniden eskiye listeler.")]
    public async Task<List<RandevuDto>> Randevularim() =>
        await db.Randevular
            .Where(r => r.EvcilHayvan!.SahipId == KullaniciId)
            .OrderByDescending(r => r.Tarih)
            .Select(r => new RandevuDto
            {
                Id = r.Id,
                Tarih = r.Tarih.ToString("yyyy-MM-dd HH:mm"),
                Hayvan = r.EvcilHayvan!.Ad,
                Veteriner = r.Veteriner!.AdSoyad,
                Hizmet = r.Hizmet!.Ad,
                Durum = r.Durum.ToString()
            })
            .ToListAsync();

    [McpServerTool(Name = "randevu_olustur", Destructive = false)]
    [Description("Üyenin kendi hayvanı için randevu talebi oluşturur. Randevu 'Bekliyor' durumunda açılır, veteriner onaylar.")]
    public async Task<RandevuDto> RandevuOlustur(
        [Description("Üyenin evcil hayvanının id'si")] int evcilHayvanId,
        [Description("Hizmet id'si")] int hizmetId,
        [Description("Veteriner id'si")] int veterinerId,
        [Description("Tarih, yyyy-MM-dd biçiminde")] DateOnly tarih,
        [Description("Saat, HH:mm biçiminde (ör. 10:30)")] string saat)
    {
        if (!TimeOnly.TryParse(saat, out var baslangicSaati))
            throw new McpException("Saat HH:mm biçiminde olmalıdır.");

        var hayvan = await db.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == evcilHayvanId && e.SahipId == KullaniciId)
            ?? throw new McpException("Bu id ile size ait bir evcil hayvan bulunamadı.");

        var hizmet = await db.Hizmetler.FindAsync(hizmetId)
            ?? throw new McpException("Hizmet bulunamadı.");

        var veteriner = await db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == veterinerId)
            ?? throw new McpException("Veteriner bulunamadı.");

        if (!veteriner.Hizmetler.Any(h => h.Id == hizmet.Id))
            throw new McpException("Seçilen veteriner bu hizmeti vermiyor.");

        var baslangic = tarih.ToDateTime(baslangicSaati);
        var randevular = await uygunluk.GunlukRandevular(veteriner.Id, tarih);
        if (!UygunlukServisi.BosMu(veteriner, hizmet, baslangic, randevular))
            throw new McpException("Bu saat uygun değil (geçmiş saat, mesai dışı ya da başka bir randevuyla çakışıyor). uygun_veterinerleri_listele ile boş saatlere bakın.");

        var randevu = new Randevu
        {
            EvcilHayvanId = hayvan.Id,
            HizmetId = hizmet.Id,
            VeterinerId = veteriner.Id,
            Tarih = baslangic,
            Durum = RandevuDurumu.Bekliyor,
            AsistanlaAlindi = true
        };
        db.Randevular.Add(randevu);
        await db.SaveChangesAsync();

        return new RandevuDto
        {
            Id = randevu.Id,
            Tarih = baslangic.ToString("yyyy-MM-dd HH:mm"),
            Hayvan = hayvan.Ad,
            Veteriner = veteriner.AdSoyad,
            Hizmet = hizmet.Ad,
            Durum = randevu.Durum.ToString()
        };
    }
}
