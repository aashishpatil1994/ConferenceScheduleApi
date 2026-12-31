using ConferenceSchedule.Api.Models;

namespace ConferenceSchedule.Api.Services;

public interface ISessionStore
{
    IReadOnlyList<Session> GetAll(string? track = null);
    Session? GetById(Guid id);
    IReadOnlyList<Session> GetFavorites();
    IReadOnlyList<string> GetTracks();
    Session? SetFavorite(Guid id, bool isFavorite);
}
