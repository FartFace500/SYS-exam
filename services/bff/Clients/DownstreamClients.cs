using System.Net.Http.Json;
using EventApp.Bff.Models;

namespace EventApp.Bff.Clients;

public interface IProgrammeClient
{
    Task<ProgrammeDto?> GetProgrammeAsync(Guid eventId, CancellationToken cancellationToken);
}

public interface IAttendanceClient
{
    Task<AttendanceDto?> GetAttendanceAsync(Guid eventId, bool forceFailure, CancellationToken cancellationToken);
}

public sealed class ProgrammeClient(HttpClient http) : IProgrammeClient
{
    public async Task<ProgrammeDto?> GetProgrammeAsync(Guid eventId, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync($"/api/events/{eventId}/programme", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProgrammeDto>(cancellationToken);
    }
}

public sealed class AttendanceClient(HttpClient http) : IAttendanceClient
{
    public async Task<AttendanceDto?> GetAttendanceAsync(Guid eventId, bool forceFailure, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/events/{eventId}/attendance");
        if (forceFailure)
        {
            // Forwards to Attendance's demo failure switch so Compose demos stay simple.
            request.Headers.TryAddWithoutValidation("X-Force-Failure", "true");
        }

        using var response = await http.SendAsync(request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AttendanceDto>(cancellationToken);
    }
}
