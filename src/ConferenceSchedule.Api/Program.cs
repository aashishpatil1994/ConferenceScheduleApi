using ConferenceSchedule.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ISessionStore, InMemorySessionStore>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseDefaultFiles();
app.UseStaticFiles();

var sessionsGroup = app.MapGroup("/sessions");

sessionsGroup.MapGet("/", (string? track, ISessionStore store) =>
{
    var sessions = store.GetAll(track);
    return Results.Ok(sessions);
});

sessionsGroup.MapGet("/favorites", (ISessionStore store) =>
{
    var favorites = store.GetFavorites();
    return Results.Ok(favorites);
});

sessionsGroup.MapGet("/{id:guid}", (Guid id, ISessionStore store) =>
{
    var session = store.GetById(id);
    return session is not null
        ? Results.Ok(session)
        : Results.Problem(
            title: "Session not found",
            detail: $"No conference session exists with ID '{id}'.",
            statusCode: StatusCodes.Status404NotFound);
});

sessionsGroup.MapPost("/{id:guid}/favorite", (Guid id, ISessionStore store) =>
{
    var updated = store.SetFavorite(id, isFavorite: true);
    return updated is not null
        ? Results.Ok(updated)
        : Results.Problem(
            title: "Session not found",
            detail: $"No conference session exists with ID '{id}'.",
            statusCode: StatusCodes.Status404NotFound);
});

sessionsGroup.MapDelete("/{id:guid}/favorite", (Guid id, ISessionStore store) =>
{
    var updated = store.SetFavorite(id, isFavorite: false);
    return updated is not null
        ? Results.Ok(updated)
        : Results.Problem(
            title: "Session not found",
            detail: $"No conference session exists with ID '{id}'.",
            statusCode: StatusCodes.Status404NotFound);
});

app.MapGet("/tracks", (ISessionStore store) =>
{
    var tracks = store.GetTracks();
    return Results.Ok(tracks);
});

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.Run();

public partial class Program;
