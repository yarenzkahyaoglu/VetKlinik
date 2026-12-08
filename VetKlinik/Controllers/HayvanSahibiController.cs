using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Core.Constants;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class HayvanSahibiController : Controller
{
    public IActionResult Index() => View();
}
