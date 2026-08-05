using FitHub.Application.Abstractions;
using FitHub.Application.Modules.Admin.DynamicForms;
using FitHub.Application.Modules.Admin.MediaAssets.Services;
using FitHub.Application.Modules.Admin.System.Processes;
using FitHub.Infrastructure.Common.Processes;
using FitHub.Infrastructure.Common;
using FitHub.Infrastructure.Database;
using FitHub.Shared.Constants;
using FitHub.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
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
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IDatabaseBackupService, SqlServerDatabaseBackupService>();

        // Background system processes — one worker per process key.
        services.AddScoped<ISystemProcessWorker, EmailQueueProcessWorker>();
        services.AddScoped<ISystemProcessWorker, DatabaseBackupProcessWorker>();
        services.AddScoped<ISystemProcessWorker, ReportGeneratorProcessWorker>();
        services.AddScoped<ISystemProcessWorker, MediaOptimizerProcessWorker>();

        // Dynamic form definitions come from a JSON file, so forms can change without a rebuild.
        services.AddSingleton<IDynamicFormCatalog>(sp =>
        {
            var configuredPath = configuration["DynamicForms:ConfigPath"];
            var path = string.IsNullOrWhiteSpace(configuredPath)
                ? Path.Combine(AppContext.BaseDirectory, "Configuration", "dynamic-forms.json")
                : Path.GetFullPath(configuredPath);

            return new JsonDynamicFormCatalog(path, sp.GetRequiredService<ILogger<JsonDynamicFormCatalog>>());
        });

        return services;
    }
}
