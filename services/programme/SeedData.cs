namespace EventApp.Programme;

/// <summary>Fixed demo event shared with Attendance and the BFF tests.</summary>
public static class SeedData
{
    public static readonly Guid DemoEventId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    public static ProgrammeDto DemoProgramme { get; } = new(
        DemoEventId,
        "SYS Integration Day",
        [
            new SessionDto(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "Opening keynote",
                DateTimeOffset.Parse("2026-06-01T09:00:00Z"),
                DateTimeOffset.Parse("2026-06-01T10:00:00Z"),
                "Main hall"),
            new SessionDto(
                Guid.Parse("22222222-2222-2222-2222-222222222222"),
                "BFF workshop",
                DateTimeOffset.Parse("2026-06-01T10:30:00Z"),
                DateTimeOffset.Parse("2026-06-01T12:00:00Z"),
                "Room B")
        ]);
}
