using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Common;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/randevular")]
public class RandevularController(IRandevuService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post(RandevuOlusturDto dto)
    {
        var s = await service.OlusturAsync(dto);
        return s.Tur switch
        {
            HataTuru.Yok => Created($"/api/randevular/{s.Veri!.Id}", s.Veri),
            HataTuru.BulunamadiVeyaYetkisiz => NotFound(new { hata = s.Hata }),
            HataTuru.Cakisma => Conflict(new { hata = s.Hata }),
            _ => BadRequest(new { hata = s.Hata })
        };
    }
}
