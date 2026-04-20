using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

using FluentAssertions;
using Xunit;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Pawgress.Server.IntegrationTests.Controllers;

public class GameStateControllerTests 
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    private readonly WebApplicationFactory<Program> _factory;

   public GameStateControllerTests(WebApplicationFactory<Program> factory)
{
    _factory = factory;
    _client = factory.CreateClient();
}

    [Fact]
    public async Task GetGameState_Should_Return_200()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "test-token");

        // Act
        var response = await _client.GetAsync("/api/game-state");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("money");
    }

    [Fact]
    public async Task Should_Return_401_When_No_Token()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/game-state");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Should_Return_401_When_Invalid_Token()
    {
        var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "invalid-token");

        var response = await client.GetAsync("/api/game-state");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Should_Return_403_When_User_Has_No_Required_Claim()
    {
        var client = _factory.CreateClient();

        // simulate missing claim (depends on your TestAuthHandler)
        // e.g. use special token

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "no-user");

        var response = await client.GetAsync("/api/game-state");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    /*[Fact]
    public async Task Should_Return_500_When_Db_Error()
    {
        var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "test");

        // simulate DB failure via mocked service or special setup

        var response = await client.GetAsync("/api/game-state");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }*/

    [Fact]
    public async Task Should_Create_GameState_When_Not_Exists()
    {
        var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "test");

        var response = await client.GetAsync("/api/game-state");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("money");
    }

    
}
