using ConferenceSchedule.Api.Services;
using Xunit;

namespace ConferenceSchedule.Tests;

public class InMemorySessionStoreTests
{
    [Fact]
    public void GetAll_WithoutTrackFilter_ReturnsAllSeededSessionsOrderedByStartTime()
    {
        var store = new InMemorySessionStore();

        var sessions = store.GetAll();

        Assert.Equal(6, sessions.Count);
        Assert.Equal(
            sessions.OrderBy(s => s.StartTime).Select(s => s.Id),
            sessions.Select(s => s.Id));
    }

    [Theory]
    [InlineData("Cloud Native", 2)]
    [InlineData("cloud native", 2)]
    [InlineData("  CLOUD NATIVE  ", 2)]
    [InlineData("Architecture", 2)]
    [InlineData("AI", 1)]
    [InlineData("NonExistentTrack", 0)]
    public void GetAll_WithTrackFilter_FiltersCaseInsensitively(string track, int expectedCount)
    {
        var store = new InMemorySessionStore();

        var sessions = store.GetAll(track);

        Assert.Equal(expectedCount, sessions.Count);
        Assert.All(sessions, s => Assert.Equal(track.Trim(), s.Track, ignoreCase: true));
    }

    [Fact]
    public void GetById_ReturnsSessionWhenFound_AndNullWhenMissing()
    {
        var store = new InMemorySessionStore();
        var knownId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var found = store.GetById(knownId);
        var missing = store.GetById(Guid.NewGuid());

        Assert.NotNull(found);
        Assert.Equal(knownId, found.Id);
        Assert.Null(missing);
    }

    [Fact]
    public void SetFavorite_MarksAndUnmarksSession_AndUpdatesGetFavorites()
    {
        var store = new InMemorySessionStore();
        var sessionId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        Assert.Empty(store.GetFavorites());

        var marked = store.SetFavorite(sessionId, isFavorite: true);
        Assert.NotNull(marked);
        Assert.True(marked.IsFavorite);
        Assert.Single(store.GetFavorites(), s => s.Id == sessionId);

        var unmarked = store.SetFavorite(sessionId, isFavorite: false);
        Assert.NotNull(unmarked);
        Assert.False(unmarked.IsFavorite);
        Assert.Empty(store.GetFavorites());
    }

    [Fact]
    public void SetFavorite_WithUnknownId_ReturnsNull()
    {
        var store = new InMemorySessionStore();

        var result = store.SetFavorite(Guid.NewGuid(), isFavorite: true);

        Assert.Null(result);
    }

    [Fact]
    public void GetTracks_ReturnsDistinctSortedTracks()
    {
        var store = new InMemorySessionStore();

        var tracks = store.GetTracks();

        Assert.Equal(["AI", "Architecture", "Cloud Native", "Security"], tracks);
    }
}
