using System;
using System.Net.Http.Json;
using System.Text.Json;
using WebApp.Model;
using WebApp.Model.DTO;

namespace webapp_testing;

public class WebAppEndpointTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private readonly HttpClient client = fixture.Client;

    [Fact]
    public async Task TestGetFromRoot()
    {
        // When
        var response = await client.GetAsync("api/media");
        // Then
        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task TestGetListOfMediaModels()
    {
        // Given
        var response = await client.GetAsync("api/media");
        // When
        var listOfModels = await response.Content.ReadFromJsonAsync<List<MediaModel>>();
        // Then

        Assert.IsType<List<MediaModel>>(listOfModels);
        Assert.NotNull(listOfModels);
        Assert.NotEmpty(listOfModels);
    }

    [Fact]
    public async Task TestPostMediaDTO()
    {
        // Given
        var dto = new MediaCreateDTO()
        {
            TypeOfMedia = "TV Show",
            Title = "The Institute",
            Genre = "Thriller",
            Details = new List<MediaDetails>()
            {
                new()
                {

                }
            },
            ParentalGuidanceRating = "R"
        };
        // When
        var response = await client.PostAsJsonAsync("api/media", dto);

        // Then
        Assert.True(response.IsSuccessStatusCode);
    }
}
