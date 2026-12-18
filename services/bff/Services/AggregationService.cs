using EventApp.Bff.Clients;
using EventApp.Bff.Models;

namespace EventApp.Bff.Services;

public sealed class AggregationService(
    IProgrammeClient programmeClient,
    IAttendanceClient attendanceClient,
    ProgrammeCache programmeCache)
{
    public async Task<MobileProgrammeResponse?> GetMobileProgrammeAsync(
        Guid eventId,
        CancellationToken cancellationToken)
    {
        var programme = await GetProgrammeAsync(eventId, cancellationToken);
        if (programme is null)
        {
            return null;
        }

        return new MobileProgrammeResponse(
            programme.EventId,
            programme.EventName,
            programme.Sessions
                .Select(s => new MobileSessionItem(s.Title, s.StartsAt, s.Room))
                .ToList());
    }

    public async Task<OrganiserOverviewResponse?> GetOrganiserOverviewAsync(
        Guid eventId,
        bool forceAttendanceFailure,
        CancellationToken cancellationToken)
    {
        var programmeTask = GetProgrammeAsync(eventId, cancellationToken);
        var attendanceTask = GetAttendanceSafeAsync(eventId, forceAttendanceFailure, cancellationToken);

        await Task.WhenAll(programmeTask, attendanceTask);

        var programme = await programmeTask;
        if (programme is null)
        {
            return null;
        }

        var (attendance, status) = await attendanceTask;

        return new OrganiserOverviewResponse(
            programme.EventId,
            programme.EventName,
            programme.Sessions,
            status,
            attendance is null
                ? null
                : new AttendanceSection(
                    attendance.CheckedIn,
                    attendance.Registered,
                    attendance.Venue));
    }

    private async Task<ProgrammeDto?> GetProgrammeAsync(Guid eventId, CancellationToken cancellationToken)
    {
        if (programmeCache.TryGet(eventId, out var cached))
        {
            return cached;
        }

        var programme = await programmeClient.GetProgrammeAsync(eventId, cancellationToken);
        if (programme is not null)
        {
            programmeCache.Set(eventId, programme);
        }

        return programme;
    }

    private async Task<(AttendanceDto? Attendance, string Status)> GetAttendanceSafeAsync(
        Guid eventId,
        bool forceFailure,
        CancellationToken cancellationToken)
    {
        try
        {
            var attendance = await attendanceClient.GetAttendanceAsync(eventId, forceFailure, cancellationToken);
            return attendance is null
                ? (null, "not_found")
                : (attendance, "ok");
        }
        catch (Exception)
        {
            // Partial failure: organiser still gets programme; attendance is marked unavailable.
            return (null, "unavailable");
        }
    }
}
