using EventApp.Programme;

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

app.MapGet("/api/events/{eventId:guid}/programme", (Guid eventId) =>
{
    if (eventId != SeedData.DemoEventId)
    {
        return Results.NotFound(new { message = $"No programme for event {eventId}" });
    }

    return Results.Ok(SeedData.DemoProgramme);
})
.WithName("GetProgramme");

app.Run();

public partial class Program;
