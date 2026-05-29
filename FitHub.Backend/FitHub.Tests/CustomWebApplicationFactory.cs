using FitHub.Application.Abstractions;
using FitHub.Infrastructure.Database.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]
namespace FitHub.Tests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<Program>
{
    private static string? _cachedToken;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTests");
    }

    public async Task<HttpClient> GetAuthenticatedClientAsync()
    {
        var client = CreateClient();
        if (string.IsNullOrEmpty(_cachedToken))
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var jwt = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
            if (!await db.Users.AnyAsync(x => x.Email == "admin@fithub.com" && !x.IsDeleted))
            {
                await DynamicDataSeeder.SeedAsync(db);
            }

            var user = await db.Users.FirstAsync(x => x.Email == "admin@fithub.com" && !x.IsDeleted);
            _cachedToken = jwt.IssueTokens(user).AccessToken;
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _cachedToken);
        return client;
    }
}
