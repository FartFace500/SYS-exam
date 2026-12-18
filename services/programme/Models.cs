namespace EventApp.Programme;

public sealed record SessionDto(
    Guid SessionId,
    string Title,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    string Room);

public sealed record ProgrammeDto(
    Guid EventId,
    string EventName,
    IReadOnlyList<SessionDto> Sessions);
