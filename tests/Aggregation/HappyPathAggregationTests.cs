using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using EventApp.Tests.Support;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace EventApp.Tests.Aggregation;

public sealed class HappyPathAggregationTests : IDisposable
{
    private readonly WireMockServer _programme;
    private readonly WireMockServer _attendance;
    private readonly BffApiFactory _factory;
    private readonly HttpClient _client;

    public HappyPathAggregationTests()
    {
        _programme = WireMockServer.Start();
        _attendance = WireMockServer.Start();

        _programme
            .Given(Request.Create().WithPath($"/api/events/{DemoEvent.Id}/programme").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(DemoEvent.ProgrammeJson));

        _attendance
            .Given(Request.Create().WithPath($"/api/events/{DemoEvent.Id}/attendance").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(DemoEvent.AttendanceJson));

        _factory = new BffApiFactory(_programme.Urls[0], _attendance.Urls[0]);
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestJwt.Attendee());
    }

    [Fact]
    public async Task MobileProgramme_ReturnsCompactShape()
    {
        var response = await _client.GetAsync($"/mobile/events/{DemoEvent.Id}/programme");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var session = doc.RootElement.GetProperty("sessions")[0];

        session.TryGetProperty("title", out _).Should().BeTrue();
        session.TryGetProperty("startsAt", out _).Should().BeTrue();
        session.TryGetProperty("room", out _).Should().BeTrue();
        session.TryGetProperty("sessionId", out _).Should().BeFalse();
        session.TryGetProperty("endsAt", out _).Should().BeFalse();
    }

    [Fact]
    public async Task OrganiserOverview_IncludesAttendanceWhenHealthy()
    {
        var response = await _client.GetAsync($"/organiser/events/{DemoEvent.Id}/overview");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;

        root.GetProperty("attendanceStatus").GetString().Should().Be("ok");
        root.GetProperty("attendance").GetProperty("checkedIn").GetInt32().Should().Be(87);
        root.GetProperty("attendance").GetProperty("venue").GetProperty("name").GetString()
            .Should().Be("Campus Auditorium");
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        _programme.Stop();
        _attendance.Stop();
        _programme.Dispose();
        _attendance.Dispose();
    }
}
