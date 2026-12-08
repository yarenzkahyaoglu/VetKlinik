using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Helpers;

namespace VetKlinik.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var rol = RolYonlendirme.KullaniciRolu(User);
        if (rol is not null)
            return Redirect(RolYonlendirme.PanelAdresi(rol));

        return View();
    }

    public IActionResult Error() => View();
}
