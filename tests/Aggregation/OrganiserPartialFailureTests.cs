using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EventApp.Tests.Support;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace EventApp.Tests.Aggregation;

public sealed class OrganiserPartialFailureTests : IDisposable
{
    private readonly WireMockServer _programme;
    private readonly WireMockServer _attendance;
    private readonly BffApiFactory _factory;
    private readonly HttpClient _client;

    public OrganiserPartialFailureTests()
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
            .RespondWith(Response.Create().WithStatusCode(503));

        _factory = new BffApiFactory(_programme.Urls[0], _attendance.Urls[0]);
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestJwt.Attendee());
    }

    [Fact]
    public async Task OrganiserOverview_ReturnsProgramme_WhenAttendanceIsDown()
    {
        var response = await _client.GetAsync($"/organiser/events/{DemoEvent.Id}/overview");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;

        root.GetProperty("eventName").GetString().Should().Be("SYS Integration Day");
        root.GetProperty("attendanceStatus").GetString().Should().Be("unavailable");
        root.GetProperty("attendance").ValueKind.Should().Be(JsonValueKind.Null);
        root.GetProperty("sessions").GetArrayLength().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task MobileProgramme_RequiresAuthentication()
    {
        using var anonymous = _factory.CreateClient();
        var response = await anonymous.GetAsync($"/mobile/events/{DemoEvent.Id}/programme");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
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
