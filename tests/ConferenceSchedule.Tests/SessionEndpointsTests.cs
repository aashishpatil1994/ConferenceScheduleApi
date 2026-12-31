using System.Net;
using System.Net.Http.Json;
using ConferenceSchedule.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ConferenceSchedule.Tests;

public class SessionEndpointsTests
{
    private static WebApplicationFactory<Program> CreateFactory() => new();

    [Fact]
    public async Task GetSessions_ReturnsAllSeededSessions()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/sessions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var sessions = await response.Content.ReadFromJsonAsync<List<Session>>();
        Assert.NotNull(sessions);
        Assert.Equal(6, sessions.Count);
    }

    [Fact]
    public async Task GetSessions_WithTrackQuery_ReturnsFilteredSessionsCaseInsensitively()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/sessions?track=cloud%20native");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var sessions = await response.Content.ReadFromJsonAsync<List<Session>>();
        Assert.NotNull(sessions);
        Assert.Equal(2, sessions.Count);
        Assert.All(sessions, s => Assert.Equal("Cloud Native", s.Track));
    }

    [Fact]
    public async Task GetSessionById_ReturnsOkWhenFound_AndNotFoundProblemDetailsWhenMissing()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();
        var existingId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var okResponse = await client.GetAsync($"/sessions/{existingId}");
        Assert.Equal(HttpStatusCode.OK, okResponse.StatusCode);
        var session = await okResponse.Content.ReadFromJsonAsync<Session>();
        Assert.NotNull(session);
        Assert.Equal(existingId, session.Id);

        var notFoundResponse = await client.GetAsync($"/sessions/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, notFoundResponse.StatusCode);
        var problem = await notFoundResponse.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(404, problem.Status);
    }

    [Fact]
    public async Task FavoriteLifecycle_PostAndDeleteFavorite_UpdatesSessionAndFavoritesList()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();
        var sessionId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        // Initially no favorites
        var initialFavorites = await client.GetFromJsonAsync<List<Session>>("/sessions/favorites");
        Assert.NotNull(initialFavorites);
        Assert.Empty(initialFavorites);

        // Mark as favorite
        var postResponse = await client.PostAsync($"/sessions/{sessionId}/favorite", content: null);
        Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);
        var favoritedSession = await postResponse.Content.ReadFromJsonAsync<Session>();
        Assert.NotNull(favoritedSession);
        Assert.True(favoritedSession.IsFavorite);

        // Verify GET /sessions/favorites returns the session
        var favoritesAfterPost = await client.GetFromJsonAsync<List<Session>>("/sessions/favorites");
        Assert.NotNull(favoritesAfterPost);
        var singleFavorite = Assert.Single(favoritesAfterPost);
        Assert.Equal(sessionId, singleFavorite.Id);
        Assert.True(singleFavorite.IsFavorite);

        // Unmark favorite via DELETE
        var deleteResponse = await client.DeleteAsync($"/sessions/{sessionId}/favorite");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
        var unfavoritedSession = await deleteResponse.Content.ReadFromJsonAsync<Session>();
        Assert.NotNull(unfavoritedSession);
        Assert.False(unfavoritedSession.IsFavorite);

        // Verify GET /sessions/favorites is empty again
        var favoritesAfterDelete = await client.GetFromJsonAsync<List<Session>>("/sessions/favorites");
        Assert.NotNull(favoritesAfterDelete);
        Assert.Empty(favoritesAfterDelete);
    }

    [Fact]
    public async Task FavoriteEndpoints_ReturnNotFound_WhenSessionDoesNotExist()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();
        var missingId = Guid.NewGuid();

        var postResponse = await client.PostAsync($"/sessions/{missingId}/favorite", content: null);
        Assert.Equal(HttpStatusCode.NotFound, postResponse.StatusCode);

        var deleteResponse = await client.DeleteAsync($"/sessions/{missingId}/favorite");
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task GetTracks_ReturnsDistinctSortedTracks()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var tracks = await client.GetFromJsonAsync<List<string>>("/tracks");

        Assert.NotNull(tracks);
        Assert.Equal(["AI", "Architecture", "Cloud Native", "Security"], tracks);
    }

    [Fact]
    public async Task GetHealth_ReturnsOkWithHealthyStatus()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.NotNull(payload);
        Assert.Equal("Healthy", payload["status"]);
    }

    [Fact]
    public async Task GetRootPage_ServesStaticHtmlWithTrackFilter()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Conference Schedule 2026", html);
        Assert.Contains("trackFilter", html);
    }
}
