using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FitHub.Tests.WorkoutsTests.IntegrationTests;

public class WorkoutsIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private const string BaseUrl = "/api/Workouts";
    private readonly CustomWebApplicationFactory<Program> _factory;

    public WorkoutsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static async Task<int> CreateAsync(HttpClient client, object body)
    {
        var response = await client.PostAsJsonAsync(BaseUrl, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task Post_WithoutToken_Returns401()
    {
        var response = await _factory.CreateClient()
            .PostAsJsonAsync(BaseUrl, new { Name = "Anonymous", DurationInMinutes = 30 });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_InvalidInput_Returns400()
    {
        var client = await _factory.GetAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync(BaseUrl, new { Name = "", DurationInMinutes = 0, Difficulty = 9 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Crud_Flow_CreatesUpdatesListsAndSoftDeletes()
    {
        var client = await _factory.GetAuthenticatedClientAsync();
        var marker = $"ITWO{Guid.NewGuid():N}";

        var id = await CreateAsync(client, new { Name = $"{marker} Legs", DurationInMinutes = 50, Difficulty = 4, UserID = 9999 });

        var created = await client.GetFromJsonAsync<JsonElement>($"{BaseUrl}/{id}");
        Assert.Equal(50, created.GetProperty("durationInMinutes").GetInt32());
        Assert.NotEqual(9999, created.GetProperty("userID").GetInt32());

        var update = await client.PutAsJsonAsync($"{BaseUrl}/{id}", new { Name = $"{marker} Legs v2", DurationInMinutes = 55 });
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        var list = await client.GetFromJsonAsync<JsonElement>($"{BaseUrl}?search={marker}&minDuration=55&maxDuration=55");
        Assert.Equal(1, list.GetProperty("total").GetInt32());
        Assert.Equal(JsonValueKind.String, list.GetProperty("items")[0].GetProperty("updatedAtUtc").ValueKind);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"{BaseUrl}/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{BaseUrl}/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"{BaseUrl}/{id}")).StatusCode);
    }
}
