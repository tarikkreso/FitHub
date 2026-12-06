using FitHub.Application.Abstractions;
using FitHub.Infrastructure.Common;
using FitHub.Shared.Constants;
using FitHub.Shared.Dtos;
using FitHub.Shared.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

namespace FitHub.API;

public static class DependencyInjection
{
    // Matches the placeholder shipped in appsettings.json. If this is still the value
    // outside Development, the app is one missing environment override away from
    // signing production JWTs with a key anyone can read from source control.
    private const string PlaceholderJwtKey = "LOCAL_DEVELOPMENT_ONLY_REPLACE_WITH_ENV_KEY_32_CHARS";

    public static IServiceCollection AddAPI(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment env)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(opts =>
            {
                opts.InvalidModelStateResponseFactory = ctx =>
                {
                    var msg = string.Join("; ",
                        ctx.ModelState.Values.SelectMany(v => v.Errors)
                                             .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                                                 ? "Validation error"
                                                 : e.ErrorMessage));
                    return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new ErrorDto
                    {
                        Code = "validation.failed",
                        Message = msg
                    });
                };
            });

        services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = configuration.GetValue<long?>("Media:MaxUploadBytes") ?? 100_000_000;
        });

        services.AddOptions<AccountTokenOptions>()
            .Bind(configuration.GetSection(AccountTokenOptions.SectionName));

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                // Development and the test-host environments run against the checked-in
                // placeholder by design; anything else (Staging, Production, ...) must not.
                opts => env.IsDevelopment() || env.IsTest() || opts.Key != PlaceholderJwtKey,
                "Jwt:Key is still the placeholder value from source control. Set a real key via " +
                "environment variables or user-secrets before running outside Development.")
            .ValidateOnStart();

        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()!;

            o.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = jwt.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            o.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/chat"))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                },
                OnTokenValidated = async context =>
                {
                    var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                    var tokenVersionValue = context.Principal?.FindFirstValue("TokenVersion");

                    if (!int.TryParse(userIdValue, out var userId) ||
                        !int.TryParse(tokenVersionValue, out var tokenVersion))
                    {
                        context.Fail("Invalid token identity.");
                        return;
                    }

                    var db = context.HttpContext.RequestServices.GetRequiredService<IAppDbContext>();
                    var userState = await db.Users
                        .AsNoTracking()
                        .Where(x => x.UserID == userId)
                        .Select(x => new { x.IsDeleted, x.Status, x.TokenVersion })
                        .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

                    if (userState is null ||
                        userState.IsDeleted ||
                        userState.Status == "Inactive" ||
                        (userState.TokenVersion ?? 0) != tokenVersion)
                    {
                        context.Fail("Token is no longer valid.");
                    }
                }
            };
        });

        services.AddAuthorization(o =>
        {
            o.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "FitHub API", Version = "v1" });
            var xml = Path.Combine(AppContext.BaseDirectory, "FitHub.API.xml");
            if (File.Exists(xml))
                c.IncludeXmlComments(xml, includeControllerXmlComments: true);

            var bearer = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Enter JWT token. Format: **Bearer {token}**",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            };
            c.AddSecurityDefinition("Bearer", bearer);
            c.AddSecurityRequirement(new OpenApiSecurityRequirement { { bearer, Array.Empty<string>() } });
        });

        services.AddExceptionHandler<MarketExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
