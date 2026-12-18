using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EventApp.Bff.Clients;
using EventApp.Bff.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<ProgrammeCache>();
builder.Services.AddScoped<AggregationService>();

void ConfigureDownstreamResilience(Microsoft.Extensions.Http.Resilience.HttpStandardResilienceOptions options)
{
    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(3);
    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(10);
    options.Retry.MaxRetryAttempts = 2;
    options.Retry.Delay = TimeSpan.FromMilliseconds(100);
    options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
    options.CircuitBreaker.FailureRatio = 0.5;
    options.CircuitBreaker.MinimumThroughput = 5;
    options.CircuitBreaker.BreakDuration = TimeSpan.FromSeconds(15);
}

// Resolve base URLs from IConfiguration at client creation so WebApplicationFactory overrides apply.
builder.Services.AddHttpClient<IProgrammeClient, ProgrammeClient>((sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    client.BaseAddress = new Uri(config["Downstream:ProgrammeBaseUrl"] ?? "http://localhost:5101");
    client.Timeout = Timeout.InfiniteTimeSpan;
})
.AddStandardResilienceHandler(ConfigureDownstreamResilience);

builder.Services.AddHttpClient<IAttendanceClient, AttendanceClient>((sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    client.BaseAddress = new Uri(config["Downstream:AttendanceBaseUrl"] ?? "http://localhost:5102");
    client.Timeout = Timeout.InfiniteTimeSpan;
})
.AddStandardResilienceHandler(ConfigureDownstreamResilience);

// Local demo signing key only — same approach as the course gateway faucet.
var signingKey = builder.Configuration["Authentication:SigningKey"]
    ?? "local-eventapp-demo-key-only-change-before-any-real-deployment-2026";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            NameClaimType = "sub",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");

app.MapPost("/faucet", (FaucetRequest request) =>
{
    var claims = request.Claims
        .Select(pair => new Claim(pair.Key, pair.Value))
        .ToList();

    if (claims.All(c => c.Type != "sub"))
    {
        claims.Add(new Claim("sub", "mobile-user"));
    }

    var credentials = new SigningCredentials(
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: credentials);

    return Results.Ok(new { value = new JwtSecurityTokenHandler().WriteToken(token) });
})
.AllowAnonymous()
.WithName("Faucet");

app.MapGet("/mobile/events/{eventId:guid}/programme", async (
    Guid eventId,
    AggregationService aggregation,
    CancellationToken cancellationToken) =>
{
    var result = await aggregation.GetMobileProgrammeAsync(eventId, cancellationToken);
    return result is null ? Results.NotFound() : Results.Ok(result);
})
.RequireAuthorization()
.WithName("GetMobileProgramme");

app.MapGet("/organiser/events/{eventId:guid}/overview", async (
    Guid eventId,
    AggregationService aggregation,
    CancellationToken cancellationToken,
    [FromQuery] bool forceAttendanceFailure = false) =>
{
    var result = await aggregation.GetOrganiserOverviewAsync(
        eventId,
        forceAttendanceFailure,
        cancellationToken);
    return result is null ? Results.NotFound() : Results.Ok(result);
})
.RequireAuthorization()
.WithName("GetOrganiserOverview");

app.Run();

public sealed record FaucetRequest(Dictionary<string, string> Claims);

public partial class Program;
