using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/veterinerler")]
public class VeterinerlerController(IVeterinerService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VeterinerDto>>> Get([FromQuery] string? uzmanlik)
        => Ok(await service.ListeleAsync(uzmanlik));

    [HttpGet("uygun")]
    public async Task<ActionResult<IReadOnlyList<UygunSaatDto>>> Uygun([FromQuery] int hizmetId, [FromQuery] DateOnly tarih)
    {
        if (hizmetId <= 0) return BadRequest("hizmetId zorunlu");
        return Ok(await service.UygunSaatlerAsync(hizmetId, tarih));
    }
}
