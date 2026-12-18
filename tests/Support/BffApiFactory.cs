using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace EventApp.Tests.Support;

public sealed class BffApiFactory : WebApplicationFactory<Program>
{
    private readonly string _programmeBaseUrl;
    private readonly string _attendanceBaseUrl;
    private readonly int _programmeCacheTtlSeconds;

    public BffApiFactory(
        string programmeBaseUrl,
        string attendanceBaseUrl,
        int programmeCacheTtlSeconds = 60)
    {
        _programmeBaseUrl = programmeBaseUrl;
        _attendanceBaseUrl = attendanceBaseUrl;
        _programmeCacheTtlSeconds = programmeCacheTtlSeconds;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Downstream:ProgrammeBaseUrl"] = _programmeBaseUrl,
                ["Downstream:AttendanceBaseUrl"] = _attendanceBaseUrl,
                ["ProgrammeCache:TtlSeconds"] = _programmeCacheTtlSeconds.ToString(),
                ["Authentication:SigningKey"] = TestJwt.SigningKey
            });
        });
    }
}
