namespace EventApp.Tests.Support;

public static class DemoEvent
{
    public static readonly Guid Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    public const string ProgrammeJson = """
        {
          "eventId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
          "eventName": "SYS Integration Day",
          "sessions": [
            {
              "sessionId": "11111111-1111-1111-1111-111111111111",
              "title": "Opening keynote",
              "startsAt": "2026-06-01T09:00:00+00:00",
              "endsAt": "2026-06-01T10:00:00+00:00",
              "room": "Main hall"
            }
          ]
        }
        """;

    public const string AttendanceJson = """
        {
          "eventId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
          "checkedIn": 87,
          "registered": 120,
          "venue": {
            "name": "Campus Auditorium",
            "address": "Examplevej 1, 8000 Aarhus",
            "capacity": 150
          }
        }
        """;
}
