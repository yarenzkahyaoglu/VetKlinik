using System.Security.Claims;
using VetKlinik.Core.Constants;

namespace VetKlinik.Web.Helpers;

public static class RolYonlendirme
{
    public static bool GecerliMi(string? rol) =>
        rol is Roller.Admin or Roller.Veteriner or Roller.Uye;

    public static string Ad(string rol) => rol switch
    {
        Roller.Admin => "Admin",
        Roller.Veteriner => "Veteriner",
        Roller.Uye => "Hayvan Sahibi",
        _ => rol
    };

    public static string PanelAdresi(string rol) => rol switch
    {
        Roller.Admin => "/Admin/Dashboard",
        Roller.Veteriner => "/VeterinerPanel",
        Roller.Uye => "/HayvanSahibi",
        _ => "/"
    };

    public static string? KullaniciRolu(ClaimsPrincipal user)
    {
        foreach (var rol in new[] { Roller.Admin, Roller.Veteriner, Roller.Uye })
            if (user.IsInRole(rol)) return rol;
        return null;
    }
}
