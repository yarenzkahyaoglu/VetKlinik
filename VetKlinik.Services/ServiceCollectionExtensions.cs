using Microsoft.Extensions.DependencyInjection;
using VetKlinik.Core.Interfaces;

namespace VetKlinik.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddVetKlinikServices(this IServiceCollection s)
    {
        s.AddScoped<IHizmetService, HizmetService>();
        s.AddScoped<IVeterinerService, VeterinerService>();
        s.AddScoped<IEvcilHayvanService, EvcilHayvanService>();
        s.AddScoped<IRandevuService, RandevuService>();
        s.AddScoped<IRaporService, RaporService>();
        return s;
    }
}
