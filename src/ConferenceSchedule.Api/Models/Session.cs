namespace ConferenceSchedule.Api.Models;

public record Session(
    Guid Id,
    string Title,
    string Speaker,
    string Track,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string Room,
    bool IsFavorite = false
);
