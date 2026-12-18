namespace EventApp.Attendance;

public sealed record VenueDto(
    string Name,
    string Address,
    int Capacity);

public sealed record AttendanceDto(
    Guid EventId,
    int CheckedIn,
    int Registered,
    VenueDto Venue);
