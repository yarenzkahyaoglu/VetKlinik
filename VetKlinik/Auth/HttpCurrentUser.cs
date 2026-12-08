using System.Security.Claims;
using VetKlinik.Core.Common;
using VetKlinik.Core.Constants;

namespace VetKlinik.Web.Auth;

public class HttpCurrentUser(IHttpContextAccessor acc) : ICurrentUser
{
    private ClaimsPrincipal? U => acc.HttpContext?.User;
    public string? UserId => U?.FindFirstValue(ClaimTypes.NameIdentifier);
    public bool IsAdmin => U?.IsInRole(Roller.Admin) ?? false;
    public bool IsVeteriner => U?.IsInRole(Roller.Veteriner) ?? false;
}
