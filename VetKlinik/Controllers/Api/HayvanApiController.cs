using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Entities;
using VetKlinik.Data;
using VetKlinik.Web.Dtos;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/hayvanlarim")]
[Authorize(Roles = Roller.Uye)]
public class HayvanApiController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
{
    private string KullaniciId => userManager.GetUserId(User)!;

    [HttpGet]
    public async Task<ActionResult<List<HayvanDto>>> Listele(string? tur)
    {
        var sorgu = db.EvcilHayvanlar.Where(e => e.SahipId == KullaniciId);

        if (!string.IsNullOrWhiteSpace(tur))
            sorgu = sorgu.Where(e => e.Tur.ToLower() == tur.ToLower());

        return await sorgu
            .OrderBy(e => e.Ad)
            .Select(e => new HayvanDto
            {
                Id = e.Id,
                Ad = e.Ad,
                Tur = e.Tur,
                Irk = e.Irk,
                DogumTarihi = e.DogumTarihi,
                AsiSayisi = e.AsiKayitlari.Count
            })
            .ToListAsync();
    }

    [HttpGet("{id:int}/asilar")]
    public async Task<ActionResult<AsiGecmisiDto>> AsiGecmisi(int id)
    {
        var hayvan = await db.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == KullaniciId);

        if (hayvan is null)
            return NotFound(new { mesaj = "Bu id ile size ait bir evcil hayvan bulunamadı." });

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var asilar = hayvan.AsiKayitlari
            .OrderByDescending(a => a.YapildigiTarih)
            .Select(a => new AsiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                DozuGecti = a.SonrakiDozTarihi is not null && a.SonrakiDozTarihi < bugun
            })
            .ToList();

        return new AsiGecmisiDto { HayvanId = hayvan.Id, HayvanAdi = hayvan.Ad, Tur = hayvan.Tur, Asilar = asilar };
    }

    [HttpPost("{id:int}/asilar")]
    public async Task<ActionResult<AsiDto>> AsiEkle(int id, AsiEkleDto dto)
    {
        var hayvan = await db.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == id && e.SahipId == KullaniciId);
        if (hayvan is null)
            return NotFound(new { mesaj = "Bu id ile size ait bir evcil hayvan bulunamadı." });

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        if (dto.YapildigiTarih > bugun)
            return BadRequest(new { mesaj = "Yapıldığı tarih bugünden sonra olamaz." });
        if (dto.SonrakiDozTarihi is not null && dto.SonrakiDozTarihi <= dto.YapildigiTarih)
            return BadRequest(new { mesaj = "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır." });

        var asi = new AsiKaydi
        {
            AsiAdi = dto.AsiAdi.Trim(),
            YapildigiTarih = dto.YapildigiTarih!.Value,
            SonrakiDozTarihi = dto.SonrakiDozTarihi,
            EvcilHayvanId = hayvan.Id
        };
        db.AsiKayitlari.Add(asi);
        await db.SaveChangesAsync();

        var sonuc = new AsiDto
        {
            Id = asi.Id,
            AsiAdi = asi.AsiAdi,
            YapildigiTarih = asi.YapildigiTarih,
            SonrakiDozTarihi = asi.SonrakiDozTarihi,
            DozuGecti = asi.SonrakiDozTarihi is not null && asi.SonrakiDozTarihi < bugun
        };
        return CreatedAtAction(nameof(AsiGecmisi), new { id = hayvan.Id }, sonuc);
    }
}
