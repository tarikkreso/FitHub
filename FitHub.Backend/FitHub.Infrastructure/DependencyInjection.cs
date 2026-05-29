using FitHub.Application.Abstractions;
using FitHub.Application.Modules.Admin.MediaAssets.Services;
using FitHub.Infrastructure.Common;
using FitHub.Infrastructure.Database;
using FitHub.Shared.Constants;
using FitHub.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace FitHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment env)
    {
        services.AddOptions<ConnectionStringsOptions>()
            .Bind(configuration.GetSection(ConnectionStringsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddDbContext<DatabaseContext>((sp, options) =>
        {
            if (env.IsTest())
            {
                options.UseInMemoryDatabase("IntegrationTestsDb");
                return;
            }

            var cs = sp.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value.Main;
            options.UseSqlServer(cs);
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<DatabaseContext>());
        services.AddScoped<IPasswordHasher<Users>, PasswordHasher<Users>>();
        services.AddTransient<IJwtTokenService, JwtTokenService>();

        services.AddHttpContextAccessor();
        services.AddScoped<IAppCurrentUser, AppCurrentUser>();
        services.AddScoped<IMediaAssetStorage, LocalMediaAssetStorage>();

        return services;
    }
}
