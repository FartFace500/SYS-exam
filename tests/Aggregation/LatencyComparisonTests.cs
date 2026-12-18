using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using EventApp.Tests.Support;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit.Abstractions;

namespace EventApp.Tests.Aggregation;

/// <summary>
/// Compares client-perceived latency: BFF (1 call) vs direct Programme+Attendance.
/// WireMock delays make sequential vs parallel differences visible on localhost.
/// </summary>
public sealed class LatencyComparisonTests : IDisposable
{
    private const int DownstreamDelayMs = 80;
    private const int Iterations = 7;

    private readonly WireMockServer _programme;
    private readonly WireMockServer _attendance;
    private readonly BffApiFactory _factory;
    private readonly HttpClient _bffClient;
    private readonly HttpClient _directClient;
    private readonly ITestOutputHelper _output;

    public LatencyComparisonTests(ITestOutputHelper output)
    {
        _output = output;
        _programme = WireMockServer.Start();
        _attendance = WireMockServer.Start();

        _programme
            .Given(Request.Create().WithPath($"/api/events/{DemoEvent.Id}/programme").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(DemoEvent.ProgrammeJson)
                .WithDelay(DownstreamDelayMs));

        _attendance
            .Given(Request.Create().WithPath($"/api/events/{DemoEvent.Id}/attendance").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(DemoEvent.AttendanceJson)
                .WithDelay(DownstreamDelayMs));

        // Cache disabled so repeated BFF calls are not artificially fast.
        _factory = new BffApiFactory(_programme.Urls[0], _attendance.Urls[0], programmeCacheTtlSeconds: 0);
        _bffClient = _factory.CreateClient();
        _bffClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestJwt.Attendee());

        _directClient = new HttpClient();
    }

    [Fact]
    public async Task Latency_BffVsDirectCalls_ReportsMediansAndTradeOffs()
    {
        // Warm-up (JIT / first host request)
        await MeasureBffAsync();
        await MeasureDirectSequentialAsync();
        await MeasureDirectParallelAsync();

        var bffSamples = new List<double>(Iterations);
        var sequentialSamples = new List<double>(Iterations);
        var parallelSamples = new List<double>(Iterations);

        for (var i = 0; i < Iterations; i++)
        {
            bffSamples.Add(await MeasureBffAsync());
            sequentialSamples.Add(await MeasureDirectSequentialAsync());
            parallelSamples.Add(await MeasureDirectParallelAsync());
        }

        var bffMedian = Median(bffSamples);
        var sequentialMedian = Median(sequentialSamples);
        var parallelMedian = Median(parallelSamples);

        _output.WriteLine("Latency medians over {0} iterations (WireMock delay {1} ms each stub):", Iterations, DownstreamDelayMs);
        _output.WriteLine("  BFF organiser overview (1 client round-trip):     {0:F1} ms", bffMedian);
        _output.WriteLine("  Direct sequential Programme+Attendance:          {0:F1} ms", sequentialMedian);
        _output.WriteLine("  Direct parallel   Programme+Attendance:          {0:F1} ms", parallelMedian);
        _output.WriteLine(
            "Interpretation: BFF < sequential supports less chattiness vs a naïve client; " +
            "BFF >= parallel challenges the claim that BFF is always faster (extra hop / work).");

        // Naïve client baseline: two sequential calls should cost more than parallel.
        sequentialMedian.Should().BeGreaterThan(
            parallelMedian,
            "with artificial downstream delay, sequential direct calls should be slower than parallel");

        // Positive evidence vs naïve sequential client.
        bffMedian.Should().BeLessThan(
            sequentialMedian,
            "BFF should beat a sequential client that waits for Programme then Attendance");

        // Negative / nuancing evidence vs a smart parallel client: BFF is not "free".
        bffMedian.Should().BeGreaterThanOrEqualTo(
            parallelMedian,
            "BFF adds aggregation work on top of parallel downstream calls, so it should not be faster than parallel direct calls to the same stubs");
    }

    private async Task<double> MeasureBffAsync()
    {
        var sw = Stopwatch.StartNew();
        var response = await _bffClient.GetAsync($"/organiser/events/{DemoEvent.Id}/overview");
        sw.Stop();
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return sw.Elapsed.TotalMilliseconds;
    }

    private async Task<double> MeasureDirectSequentialAsync()
    {
        var sw = Stopwatch.StartNew();
        var programme = await _directClient.GetAsync(
            $"{_programme.Urls[0]}/api/events/{DemoEvent.Id}/programme");
        var attendance = await _directClient.GetAsync(
            $"{_attendance.Urls[0]}/api/events/{DemoEvent.Id}/attendance");
        sw.Stop();
        programme.StatusCode.Should().Be(HttpStatusCode.OK);
        attendance.StatusCode.Should().Be(HttpStatusCode.OK);
        return sw.Elapsed.TotalMilliseconds;
    }

    private async Task<double> MeasureDirectParallelAsync()
    {
        var sw = Stopwatch.StartNew();
        var programmeTask = _directClient.GetAsync(
            $"{_programme.Urls[0]}/api/events/{DemoEvent.Id}/programme");
        var attendanceTask = _directClient.GetAsync(
            $"{_attendance.Urls[0]}/api/events/{DemoEvent.Id}/attendance");
        var responses = await Task.WhenAll(programmeTask, attendanceTask);
        sw.Stop();
        responses[0].StatusCode.Should().Be(HttpStatusCode.OK);
        responses[1].StatusCode.Should().Be(HttpStatusCode.OK);
        return sw.Elapsed.TotalMilliseconds;
    }

    private static double Median(List<double> samples)
    {
        var sorted = samples.OrderBy(x => x).ToList();
        var mid = sorted.Count / 2;
        return sorted.Count % 2 == 0
            ? (sorted[mid - 1] + sorted[mid]) / 2.0
            : sorted[mid];
    }

    public void Dispose()
    {
        _bffClient.Dispose();
        _directClient.Dispose();
        _factory.Dispose();
        _programme.Stop();
        _attendance.Stop();
        _programme.Dispose();
        _attendance.Dispose();
    }
}
