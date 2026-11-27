using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace FitHub.Tests.ExercisesTests.IntegrationTests;

public class ExercisesIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private const string BaseUrl = "/api/Exercises";
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ExercisesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private Task<HttpClient> AuthClient() => _factory.GetAuthenticatedClientAsync();

    private static async Task<int> CreateAsync(HttpClient client, object body)
    {
        var response = await client.PostAsJsonAsync(BaseUrl, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("id").GetInt32();
    }

    private static async Task<JsonElement> GetJsonAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task Get_List_IsPublic_AndReturnsPageResult()
    {
        var anonymous = _factory.CreateClient();

        var json = await GetJsonAsync(anonymous, BaseUrl);

        Assert.True(json.TryGetProperty("total", out _));
        Assert.Equal(JsonValueKind.Array, json.GetProperty("items").ValueKind);
    }

    [Fact]
    public async Task Post_WithoutToken_Returns401()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.PostAsJsonAsync(BaseUrl, new { Title = "Anonymous" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_ThenGet_ReturnsCreatedWithAuthorFromToken()
    {
        var client = await AuthClient();

        var response = await client.PostAsJsonAsync(BaseUrl, new
        {
            Title = "  IT Burpee  ",
            Description = "",
            ImageURL = "https://example.com/burpee.png",
            UserID = 9999 // must be ignored – author comes from the token
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var id = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
        Assert.True(id > 0);

        var dto = await GetJsonAsync(_factory.CreateClient(), $"{BaseUrl}/{id}");
        Assert.Equal("IT Burpee", dto.GetProperty("title").GetString());
        Assert.Equal(JsonValueKind.Null, dto.GetProperty("description").ValueKind);
        Assert.NotEqual(9999, dto.GetProperty("userID").GetInt32());
        Assert.Equal(1, dto.GetProperty("centerID").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(dto.GetProperty("trainer").GetString()));
    }

    [Fact]
    public async Task Post_InvalidInput_Returns400WithValidatorMessages()
    {
        var client = await AuthClient();

        var response = await client.PostAsJsonAsync(BaseUrl, new { Title = "", VideoURL = "not-a-url" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Title", body);
        Assert.Contains("Video URL must be a valid absolute URL", body);
    }

    [Fact]
    public async Task Post_UnknownCenter_Returns404()
    {
        var client = await AuthClient();

        var response = await client.PostAsJsonAsync(BaseUrl, new { Title = "IT Ghost center", CenterID = 987654 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404_AndNonIntRouteIsNotMatched()
    {
        var anonymous = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"{BaseUrl}/987654")).StatusCode);

        // Unmatched routes fall under the global fallback policy, so use an authenticated client.
        var client = await AuthClient();
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{BaseUrl}/abc")).StatusCode);
    }

    [Fact]
    public async Task Put_UpdatesExercise_ValidatesInput_And404ForUnknown()
    {
        var client = await AuthClient();
        var id = await CreateAsync(client, new { Title = "IT Before update" });

        var ok = await client.PutAsJsonAsync($"{BaseUrl}/{id}", new
        {
            Title = " IT After update ",
            Description = "Changed",
            VideoURL = "https://example.com/video.mp4"
        });
        Assert.Equal(HttpStatusCode.NoContent, ok.StatusCode);

        var dto = await GetJsonAsync(client, $"{BaseUrl}/{id}");
        Assert.Equal("IT After update", dto.GetProperty("title").GetString());
        Assert.Equal("Changed", dto.GetProperty("description").GetString());
        Assert.Equal("https://example.com/video.mp4", dto.GetProperty("videoURL").GetString());

        var invalid = await client.PutAsJsonAsync($"{BaseUrl}/{id}", new { Title = "", ImageURL = "ftp//x" });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var missing = await client.PutAsJsonAsync($"{BaseUrl}/987654", new { Title = "IT Missing" });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var anonymous = await _factory.CreateClient().PutAsJsonAsync($"{BaseUrl}/{id}", new { Title = "IT Anon" });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
    }

    [Fact]
    public async Task Delete_IsSoftDelete_AndHidesExerciseEverywhere()
    {
        var client = await AuthClient();
        var marker = $"ITDEL{Guid.NewGuid():N}";
        var id = await CreateAsync(client, new { Title = marker });

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"{BaseUrl}/{id}")).StatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{BaseUrl}/{id}")).StatusCode);
        var list = await GetJsonAsync(client, $"{BaseUrl}?search={marker}");
        Assert.Equal(0, list.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"{BaseUrl}/{id}")).StatusCode);

        // Row still exists in the database, flagged as deleted.
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var raw = await db.Exercises.IgnoreQueryFilters().AsNoTracking().SingleAsync(x => x.ExerciseID == id);
        Assert.True(raw.IsDeleted);
    }

    [Fact]
    public async Task Get_List_FiltersSortsAndPages()
    {
        var client = await AuthClient();
        var marker = $"ITLIST{Guid.NewGuid():N}";
        await CreateAsync(client, new { Title = $"{marker} C" });
        await CreateAsync(client, new { Title = $"{marker} A" });
        await CreateAsync(client, new { Title = "ZZ Unrelated title", Description = $"mentions {marker}" });

        var page1 = await GetJsonAsync(client, $"{BaseUrl}?search={marker}&paging.page=1&paging.pageSize=2");
        Assert.Equal(3, page1.GetProperty("total").GetInt32());
        var items = page1.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal($"{marker} A", items[0].GetProperty("title").GetString());
        Assert.Equal($"{marker} C", items[1].GetProperty("title").GetString());
        Assert.False(string.IsNullOrWhiteSpace(items[0].GetProperty("trainerName").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(items[0].GetProperty("centerName").GetString()));

        var page2 = await GetJsonAsync(client, $"{BaseUrl}?search={marker}&paging.page=2&paging.pageSize=2");
        Assert.Single(page2.GetProperty("items").EnumerateArray());

        var otherCenter = await GetJsonAsync(client, $"{BaseUrl}?search={marker}&centerID=2");
        Assert.Equal(0, otherCenter.GetProperty("total").GetInt32());

        var otherTrainer = await GetJsonAsync(client, $"{BaseUrl}?search={marker}&userID=987654");
        Assert.Equal(0, otherTrainer.GetProperty("total").GetInt32());
    }
}
