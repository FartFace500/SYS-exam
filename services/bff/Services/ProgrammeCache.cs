using System.Collections.Concurrent;
using EventApp.Bff.Models;

namespace EventApp.Bff.Services;

/// <summary>Tiny in-process cache for slowly changing programme data.</summary>
public sealed class ProgrammeCache(IConfiguration configuration)
{
    private readonly ConcurrentDictionary<Guid, CacheEntry> _entries = new();
    private readonly TimeSpan _ttl = TimeSpan.FromSeconds(
        configuration.GetValue("ProgrammeCache:TtlSeconds", 30));

    public bool TryGet(Guid eventId, out ProgrammeDto? programme)
    {
        programme = null;
        if (!_entries.TryGetValue(eventId, out var entry))
        {
            return false;
        }

        if (DateTimeOffset.UtcNow - entry.StoredAt > _ttl)
        {
            _entries.TryRemove(eventId, out _);
            return false;
        }

        programme = entry.Value;
        return true;
    }

    public void Set(Guid eventId, ProgrammeDto programme)
        => _entries[eventId] = new CacheEntry(programme, DateTimeOffset.UtcNow);

    public int Count => _entries.Count;

    private sealed record CacheEntry(ProgrammeDto Value, DateTimeOffset StoredAt);
}
