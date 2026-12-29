using System.Collections.Concurrent;
using ConferenceSchedule.Api.Models;

namespace ConferenceSchedule.Api.Services;

public class InMemorySessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<Guid, Session> _sessions;

    public InMemorySessionStore() : this(CreateSeedSessions())
    {
    }

    internal InMemorySessionStore(IEnumerable<Session> initialSessions)
    {
        _sessions = new ConcurrentDictionary<Guid, Session>(
            initialSessions.Select(s => new KeyValuePair<Guid, Session>(s.Id, s)));
    }

    public IReadOnlyList<Session> GetAll(string? track = null)
    {
        IEnumerable<Session> query = _sessions.Values;

        if (!string.IsNullOrWhiteSpace(track))
        {
            var trimmedTrack = track.Trim();
            query = query.Where(s => string.Equals(s.Track, trimmedTrack, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderBy(s => s.StartTime)
            .ThenBy(s => s.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public Session? GetById(Guid id)
    {
        return _sessions.TryGetValue(id, out var session) ? session : null;
    }

    public IReadOnlyList<Session> GetFavorites()
    {
        return _sessions.Values
            .Where(s => s.IsFavorite)
            .OrderBy(s => s.StartTime)
            .ThenBy(s => s.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public IReadOnlyList<string> GetTracks()
    {
        return _sessions.Values
            .Select(s => s.Track)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(t => t, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public Session? SetFavorite(Guid id, bool isFavorite)
    {
        while (true)
        {
            if (!_sessions.TryGetValue(id, out var existing))
            {
                return null;
            }

            var updated = existing with { IsFavorite = isFavorite };
            if (_sessions.TryUpdate(id, updated, existing))
            {
                return updated;
            }
        }
    }

    public static IReadOnlyList<Session> CreateSeedSessions() =>
    [
        new Session(
            Id: Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Title: "Keynote: Modern Distributed Architecture at Scale",
            Speaker: "Dr. Elena Vance",
            Track: "Architecture",
            StartTime: new DateTimeOffset(2026, 10, 15, 9, 0, 0, TimeSpan.Zero),
            EndTime: new DateTimeOffset(2026, 10, 15, 10, 0, 0, TimeSpan.Zero),
            Room: "Grand Ballroom A",
            IsFavorite: false),
        new Session(
            Id: Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Title: "High-Performance Minimal APIs in ASP.NET Core",
            Speaker: "Marcus Chen",
            Track: "Cloud Native",
            StartTime: new DateTimeOffset(2026, 10, 15, 10, 30, 0, TimeSpan.Zero),
            EndTime: new DateTimeOffset(2026, 10, 15, 11, 30, 0, TimeSpan.Zero),
            Room: "Hall 201",
            IsFavorite: false),
        new Session(
            Id: Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Title: "Production-Grade Agentic Workflows",
            Speaker: "Priya Nair",
            Track: "AI",
            StartTime: new DateTimeOffset(2026, 10, 15, 11, 45, 0, TimeSpan.Zero),
            EndTime: new DateTimeOffset(2026, 10, 15, 12, 45, 0, TimeSpan.Zero),
            Room: "Hall 104",
            IsFavorite: false),
        new Session(
            Id: Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Title: "Zero-Trust Service Meshes with OpenTelemetry",
            Speaker: "Lucas Meyer",
            Track: "Security",
            StartTime: new DateTimeOffset(2026, 10, 15, 14, 0, 0, TimeSpan.Zero),
            EndTime: new DateTimeOffset(2026, 10, 15, 15, 0, 0, TimeSpan.Zero),
            Room: "Hall 302",
            IsFavorite: false),
        new Session(
            Id: Guid.Parse("55555555-5555-5555-5555-555555555555"),
            Title: "Event-Driven Microservices Without the Headaches",
            Speaker: "Sofia Rossi",
            Track: "Architecture",
            StartTime: new DateTimeOffset(2026, 10, 15, 15, 15, 0, TimeSpan.Zero),
            EndTime: new DateTimeOffset(2026, 10, 15, 16, 15, 0, TimeSpan.Zero),
            Room: "Grand Ballroom B",
            IsFavorite: false),
        new Session(
            Id: Guid.Parse("66666666-6666-6666-6666-666666666666"),
            Title: "Kubernetes Autoscaling Deep Dive",
            Speaker: "Devon Brooks",
            Track: "Cloud Native",
            StartTime: new DateTimeOffset(2026, 10, 15, 16, 30, 0, TimeSpan.Zero),
            EndTime: new DateTimeOffset(2026, 10, 15, 17, 30, 0, TimeSpan.Zero),
            Room: "Hall 201",
            IsFavorite: false)
    ];
}
