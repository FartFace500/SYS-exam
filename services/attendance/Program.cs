using EventApp.Attendance;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/health");

// Header X-Force-Failure: true simulates a downstream outage for partial-failure demos/tests.
app.MapGet("/api/events/{eventId:guid}/attendance", (Guid eventId, HttpRequest request) =>
{
    if (request.Headers.TryGetValue("X-Force-Failure", out var force) &&
        string.Equals(force.ToString(), "true", StringComparison.OrdinalIgnoreCase))
    {
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }

    if (eventId != SeedData.DemoEventId)
    {
        return Results.NotFound(new { message = $"No attendance for event {eventId}" });
    }

    return Results.Ok(SeedData.DemoAttendance);
})
.WithName("GetAttendance");

app.Run();

public partial class Program;
