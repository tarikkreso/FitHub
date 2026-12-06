using FitHub.API;
using FitHub.API.Middleware;
using Microsoft.AspNetCore.Http.Features;
using FitHub.Application;
using FitHub.Infrastructure;
using Serilog;
using Microsoft.AspNetCore.Identity;
using FitHub.Domain.Entities.Identity;
using FitHub.Infrastructure.Common;
using FitHub.Application.Abstractions;
using FitHub.Application.Common.Interfaces;
using Microsoft.Extensions.ML;
using Stripe;
using FitHub.Application.Modules.MachineLearning.Models;
using FitHub.Application.Modules.Auth.Commands.ExternalLogin;
using FitHub.Application.Modules.AIChat.Commands;
using FitHub.API.Hubs;
using FitHub.API.Services;
using FitHub.Application.Modules.Admin.System.Processes;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        //
        // 0) Bootstrap logger (very early, no full config yet)
        //
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console() // minimal sink so we see startup errors
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting FitHub API...");

            //
            // 1) Standard builder (includes appsettings.json, appsettings.{ENV}.json,
            //    environment variables, user-secrets (Dev), and command-line args)
            //
            var builder = WebApplication.CreateBuilder(args);

            // 2) Promote Serilog to full configuration from builder.Configuration
            //    (reads "Serilog" section from appsettings + ENV overrides)
            //
            builder.Host.UseSerilog((ctx, services, cfg) =>
            {
                cfg.ReadFrom.Configuration(ctx.Configuration)   // Serilog section in appsettings
                   .ReadFrom.Services(services)                 // DI enrichers if any
                   .Enrich.FromLogContext()
                   .Enrich.WithThreadId()
                   .Enrich.WithProcessId()
                   .Enrich.WithMachineName();
            });

            // Optional: remove default providers to have only Serilog
            builder.Logging.ClearProviders();

            // Kestrel and the multipart form reader both default to 30 MB, which is well
            // below the configured media upload limit — without this, an upload between
            // 30 MB and Media:MaxUploadBytes is killed by the server before the storage
            // layer can return its own ErrorDto, leaving the client with an opaque failure.
            var maxUploadBytes = builder.Configuration.GetValue<long?>("Media:MaxUploadBytes") ?? 100_000_000;
            builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = maxUploadBytes);
            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = maxUploadBytes;
            });

           builder.Services.AddPredictionEnginePool<FitnessPlanRating, FitnessPlanPrediction>()
            .FromFile(filePath: "FitnessRecommender.zip", watchForChanges: true);

            // ---------------------------------------------------------
            // 3. Layer registrations
            // ---------------------------------------------------------
            builder.Services
                .AddAPI(builder.Configuration, builder.Environment)
                .AddInfrastructure(builder.Configuration, builder.Environment)
                .AddApplication();
            builder.Services.AddSignalR();
            builder.Services.AddScoped<IChatNotifier, SignalRChatNotifier>();
            builder.Services.AddSingleton<SystemProcessScheduler>();
            builder.Services.AddSingleton<ISystemProcessScheduler>(sp => sp.GetRequiredService<SystemProcessScheduler>());
            builder.Services.AddHostedService(sp => sp.GetRequiredService<SystemProcessScheduler>());

            //Captcha
            builder.Services.AddHttpClient<ICaptchaService, CaptchaService>();

            builder.Services.AddHttpClient<ExternalLoginCommandHandler>();
            builder.Services.AddHttpClient<SendMessageCommandHandler>();



            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    policy =>
                    {
                        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                            ?? [builder.Configuration["FrontendUrl"] ?? "http://localhost:4200"];
                        policy
                        .WithOrigins(origins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                    });
            });


            StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

            var app = builder.Build();
            app.UseCors("AllowAngular");

            // ---------------------------------------------------------
            // 4. Middleware pipeline
            // ---------------------------------------------------------
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Keep request/response logging outside the exception handler. This lets the
            // logger buffer and record the JSON error response produced by the global
            // handler instead of observing an exception before it has been translated.
            app.UseMiddleware<RequestResponseLoggingMiddleware>();
            app.UseExceptionHandler(new ExceptionHandlerOptions
            {
                // A not-found domain error is an expected API response, not a failure in
                // the exception-handling pipeline itself.
                AllowStatusCode404Response = true
            });

            if (!app.Environment.IsDevelopment())
                app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapControllers();
            app.MapHub<ChatHub>("/hubs/chat");

            // Database migrations + seeding
            await app.Services.InitializeDatabaseAsync(app.Environment);

            Log.Information("FitHub API started successfully.");
            app.Run();
        }
        catch (HostAbortedException)
        {
            // EF Core tools abort the host after they obtain DbContext.
            // This is not a runtime error - just exit silently.
            Log.Information("Host aborted by EF Core tooling (design-time) - its ok.");
        }
        catch (Exception ex)
        {
            // Any startup failure will be logged here
            Log.Fatal(ex, "FitHub API terminated unexpectedly.");
        }
        finally
        {
            // Ensure all logs are flushed before the app exits
            Log.CloseAndFlush();
        }
    }
}
