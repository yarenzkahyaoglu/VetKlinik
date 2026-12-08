using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Constants;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Veteriner)]
public class VeterinerPanelController : Controller
{
    public IActionResult Index() => View();
}
