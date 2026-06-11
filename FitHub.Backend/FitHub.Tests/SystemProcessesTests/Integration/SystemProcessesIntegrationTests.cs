using System.Net;
using System.Net.Http.Json;
using FitHub.Application.Modules.Admin.System.Processes;
using Microsoft.Extensions.DependencyInjection;

namespace FitHub.Tests.SystemProcessesTests.Integration;

public sealed class SystemProcessesIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public SystemProcessesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.GetAuthenticatedClientAsync().Result;
    }

    [Fact]
    public async Task Get_Processes_ShouldReturnRegisteredProcesses()
    {
        var response = await _client.GetAsync("/api/admin/system/processes");

        response.EnsureSuccessStatusCode();
        var processes = await response.Content.ReadFromJsonAsync<List<SystemProcessDto>>();

        Assert.NotNull(processes);
        Assert.Contains(processes!, x => x.Key == "email-queue");
        Assert.Contains(processes!, x => x.Key == "database-backup");
        Assert.All(processes!, x => Assert.True(x.IsScheduled));
    }

    [Fact]
    public async Task Post_TriggerProcess_ShouldUpdateStatusAndWriteAuditLog()
    {
        var response = await _client.PostAsJsonAsync("/api/admin/system/processes/email-queue/trigger", new { });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SystemProcessTriggerResultDto>();

        Assert.NotNull(result);
        Assert.Equal("email-queue", result!.Key);
        Assert.Equal("Success", result.Status);

        var processesResponse = await _client.GetAsync("/api/admin/system/processes");
        processesResponse.EnsureSuccessStatusCode();
        var processes = await processesResponse.Content.ReadFromJsonAsync<List<SystemProcessDto>>();
        var emailProcess = Assert.Single(processes!, x => x.Key == "email-queue");

        Assert.Equal("Success", emailProcess.Status);
        Assert.True(emailProcess.RunCount > 0);
        Assert.NotNull(emailProcess.LastRunUtc);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var hasAudit = await db.AuditLog.AnyAsync(x => x.Type == "SystemProcess:email-queue");

        Assert.True(hasAudit);
    }

    [Fact]
    public async Task Post_TriggerUnknownProcess_ShouldReturnNotFound()
    {
        var response = await _client.PostAsJsonAsync("/api/admin/system/processes/unknown-process/trigger", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
