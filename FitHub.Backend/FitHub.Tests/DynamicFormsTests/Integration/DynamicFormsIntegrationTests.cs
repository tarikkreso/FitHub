using System.Net;
using System.Net.Http.Json;
using FitHub.Application.Common;
using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Tests.DynamicFormsTests.Integration;

public sealed class DynamicFormsIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DynamicFormsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.GetAuthenticatedClientAsync().Result;
    }

    [Fact]
    public async Task Get_FitnessCenterDefinition_ShouldIncludeCityAutocomplete()
    {
        var response = await _client.GetAsync("/api/admin/dynamic-forms/fitness-center");

        response.EnsureSuccessStatusCode();
        var definition = await response.Content.ReadFromJsonAsync<DynamicFormDefinitionDto>();

        Assert.NotNull(definition);
        var cityField = Assert.Single(definition!.Fields, x => x.Name == "city");
        Assert.Equal("autocomplete", cityField.Type);
        Assert.Equal("cities", cityField.AutocompleteSource);
    }

    [Fact]
    public async Task Get_CityOptions_ShouldFilterCities()
    {
        var response = await _client.GetAsync("/api/admin/dynamic-forms/options/cities?search=mo");

        response.EnsureSuccessStatusCode();
        var options = await response.Content.ReadFromJsonAsync<List<string>>();

        Assert.NotNull(options);
        Assert.Contains("Mostar", options!);
    }

    [Fact]
    public async Task Post_SubmitFitnessCenterForm_ShouldPersistAndListSubmission()
    {
        var request = new
        {
            values = new Dictionary<string, string?>
            {
                ["name"] = "FitHub Test Center",
                ["city"] = "Mostar",
                ["location"] = "Marsala Tita 1",
                ["phoneNumber"] = "+387 61 111 222",
                ["email"] = "center@fithub.ba"
            }
        };

        var submitResponse = await _client.PostAsJsonAsync("/api/admin/dynamic-forms/fitness-center/submissions", request);
        submitResponse.EnsureSuccessStatusCode();

        var listResponse = await _client.GetAsync("/api/admin/dynamic-forms/fitness-center/submissions?paging.page=1&paging.pageSize=5");
        listResponse.EnsureSuccessStatusCode();
        var page = await listResponse.Content.ReadFromJsonAsync<PageResult<DynamicFormSubmissionDto>>();

        Assert.NotNull(page);
        Assert.Contains(page!.Items, x =>
            x.Summary.Contains("FitHub Test Center") &&
            x.Values.TryGetValue("city", out var city) &&
            city == "Mostar");
    }

    [Fact]
    public async Task Post_SubmitFitnessCenterForm_ShouldRejectUnknownCity()
    {
        var request = new
        {
            values = new Dictionary<string, string?>
            {
                ["name"] = "Invalid City Center",
                ["city"] = "Atlantis",
                ["location"] = "Unknown 1"
            }
        };

        var response = await _client.PostAsJsonAsync("/api/admin/dynamic-forms/fitness-center/submissions", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
