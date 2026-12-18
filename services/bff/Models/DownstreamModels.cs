namespace EventApp.Bff.Models;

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

public sealed record VenueDto(
    string Name,
    string Address,
    int Capacity);

public sealed record AttendanceDto(
    Guid EventId,
    int CheckedIn,
    int Registered,
    VenueDto Venue);
