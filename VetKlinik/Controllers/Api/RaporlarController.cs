using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Constants;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Authorize(Roles = Roller.Admin)]
[Route("api/raporlar")]
public class RaporlarController(IRaporService service) : ControllerBase
{
    [HttpGet("ciro")]
    public async Task<ActionResult<IReadOnlyList<CiroRaporDto>>> Ciro([FromQuery] DateOnly? baslangic, [FromQuery] DateOnly? bitis)
    {
        if (baslangic > bitis) return BadRequest("baslangic, bitis'ten büyük olamaz");
        return Ok(await service.HizmeteGoreCiroAsync(baslangic, bitis));
    }
}
