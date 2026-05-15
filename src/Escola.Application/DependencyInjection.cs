using Escola.Application.Interfaces;
using Escola.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Escola.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEscolaService, EscolaService>();
        services.AddScoped<IAlunoService, AlunoService>();
        services.AddScoped<IProvaService, ProvaService>();
        services.AddScoped<INotaService, NotaService>();
        services.AddScoped<IPresencaService, PresencaService>();

        return services;
    }
}
