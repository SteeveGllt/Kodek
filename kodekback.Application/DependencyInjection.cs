using kodekback.Application.Services;
using kodekback.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace kodekback.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<Utilisateur>, PasswordHasher<Utilisateur>>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICompteService, CompteService>();
        services.AddScoped<IEnveloppeService, EnveloppeService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IRevenuService, RevenuService>();
        services.AddScoped<IDepenseService, DepenseService>();
        services.AddScoped<IEcheanceService, EcheanceService>();
        services.AddScoped<IVirementService, VirementService>();
        services.AddScoped<ITransfertService, TransfertService>();

        return services;
    }
}
