using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Core.Common;
using VetKlinik.Core.Entities;
using VetKlinik.Data;
using VetKlinik.Data.Seed;
using VetKlinik.Services;
using VetKlinik.Web.Auth;
using VetKlinik.Web.Mcp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddIdentity<AppUser, IdentityRole>(o =>
    {
        o.Password.RequiredLength = 3;
        o.Password.RequireDigit = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireLowercase = false;
        o.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/";
    o.AccessDeniedPath = "/Account/Yetkisiz";
    o.Events.OnRedirectToLogin = ctx => ApiAware(ctx, 401);
    o.Events.OnRedirectToAccessDenied = ctx => ApiAware(ctx, 403);
});

builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpTokenAuthHandler>(McpTokenAuthHandler.SchemeName, null);
builder.Services.AddAuthorization(o =>
    o.AddPolicy("Mcp", p => p.AddAuthenticationSchemes(McpTokenAuthHandler.SchemeName).RequireAuthenticatedUser()));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
builder.Services.AddVetKlinikServices();

builder.Services.AddControllersWithViews();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<VetKlinikTools>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await DbSeeder.SeedAsync(scope.ServiceProvider);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("areas", "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.MapMcp("/mcp").RequireAuthorization("Mcp");

app.Run();

static Task ApiAware(Microsoft.AspNetCore.Authentication.RedirectContext<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions> ctx, int kod)
{
    if (ctx.Request.Path.StartsWithSegments("/api")) ctx.Response.StatusCode = kod;
    else ctx.Response.Redirect(ctx.RedirectUri);
    return Task.CompletedTask;
}
