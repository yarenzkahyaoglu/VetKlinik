using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VetKlinik.Core.Entities;
using VetKlinik.Data;

namespace VetKlinik.Web.Mcp;

public class McpAnahtarDogrulama(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    AppDbContext db,
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string Sema = "McpAnahtar";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? baslik = Request.Headers.Authorization;
        if (baslik is null || !baslik.StartsWith("Bearer "))
            return AuthenticateResult.NoResult();

        var anahtar = baslik.Substring("Bearer ".Length).Trim();
        var hash = McpAnahtar.Hashle(anahtar);

        var kayit = await db.UserTokens
            .FirstOrDefaultAsync(t => t.LoginProvider == McpAnahtar.Saglayici && t.Value == hash);
        if (kayit is null)
            return AuthenticateResult.Fail("Geçersiz MCP anahtarı.");

        var kullanici = await userManager.FindByIdAsync(kayit.UserId);
        if (kullanici is null)
            return AuthenticateResult.Fail("Kullanıcı bulunamadı.");

        var simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        await userManager.SetAuthenticationTokenAsync(kullanici, McpAnahtar.Saglayici, McpAnahtar.SonKullanim, simdi);

        var kimlik = await signInManager.CreateUserPrincipalAsync(kullanici);
        var bilet = new AuthenticationTicket(kimlik, Sema);
        return AuthenticateResult.Success(bilet);
    }
}
