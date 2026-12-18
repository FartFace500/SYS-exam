namespace EventApp.Bff.Models;

/// <summary>Compact programme shaped for a mobile client.</summary>
public sealed record MobileProgrammeResponse(
    Guid EventId,
    string EventName,
    IReadOnlyList<MobileSessionItem> Sessions);

public sealed record MobileSessionItem(
    string Title,
    DateTimeOffset StartsAt,
    string Room);

/// <summary>Organiser view: programme plus attendance/venue, with explicit section status.</summary>
public sealed record OrganiserOverviewResponse(
    Guid EventId,
    string EventName,
    IReadOnlyList<SessionDto> Sessions,
    string AttendanceStatus,
    AttendanceSection? Attendance);

public sealed record AttendanceSection(
    int CheckedIn,
    int Registered,
    VenueDto Venue);
