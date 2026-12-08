using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/evcilhayvanlar")]
public class EvcilHayvanlarController(IEvcilHayvanService service) : ControllerBase
{
    [HttpGet("{id:int}/asilar")]
    public async Task<ActionResult<AsiTakvimiDto>> Asilar(int id)
    {
        var s = await service.AsiTakvimiAsync(id);
        return s.Basarili ? Ok(s.Veri) : NotFound(new { hata = s.Hata });
    }
}
