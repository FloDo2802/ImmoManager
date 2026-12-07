using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Services;
using ImmoManager.Logic.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.Logic.DependencyInjection;

/// <summary>
/// Registriert alle Validatoren und Geschäftslogik-Services im DI-Container.
/// </summary>
public static class LogicServiceCollectionExtensions
{
    public static IServiceCollection AddImmoManagerLogic(this IServiceCollection services)
    {
        services.AddSingleton<IValidator<Immobilie>, ImmobilieValidator>();
        services.AddSingleton<IValidator<Wohnung>, WohnungValidator>();
        services.AddSingleton<IValidator<Mieter>, MieterValidator>();
        services.AddSingleton<IValidator<ImmobilieDokument>, ImmobilieDokumentValidator>();

        services.AddScoped<IImmobilieService, ImmobilieService>();
        services.AddScoped<IWohnungService, WohnungService>();
        services.AddScoped<IMieterService, MieterService>();
        services.AddScoped<IVermietungService, VermietungService>();
        services.AddScoped<IImmobilieDokumentService, ImmobilieDokumentService>();

        return services;
    }
}
