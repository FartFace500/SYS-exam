namespace EventApp.Attendance;

/// <summary>Fixed demo event shared with Programme and the BFF tests.</summary>
public static class SeedData
{
    public static readonly Guid DemoEventId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    public static AttendanceDto DemoAttendance { get; } = new(
        DemoEventId,
        CheckedIn: 87,
        Registered: 120,
        Venue: new VenueDto(
            "Campus Auditorium",
            "Examplevej 1, 8000 Aarhus",
            Capacity: 150));
}
