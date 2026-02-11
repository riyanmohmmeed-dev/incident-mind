using IncidentMind.Core.Entities;
using IncidentMind.Core.Interfaces;
using IncidentMind.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IncidentMind.Infrastructure.Repositories;

public class IncidentRepository : IIncidentRepository
{
    private readonly AppDbContext _db;

    public IncidentRepository(AppDbContext db) => _db = db;

    public async Task<Incident?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Incidents
            .Include(i => i.Service)
            .Include(i => i.Events.OrderByDescending(e => e.OccurredAt))
            .FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task<IReadOnlyList<Incident>> GetRecentAsync(int take = 50, CancellationToken ct = default) =>
        await _db.Incidents
            .Include(i => i.Service)
            .OrderByDescending(i => i.DetectedAt)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Incident>> GetOpenAsync(int take = 50, CancellationToken ct = default) =>
        await _db.Incidents
            .Include(i => i.Service)
            .Where(i => i.Status == IncidentStatus.Open || i.Status == IncidentStatus.Investigating || i.Status == IncidentStatus.Mitigated)
            .OrderByDescending(i => i.DetectedAt)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Incident>> SearchAsync(string? query, IncidentSeverity? severity, IncidentStatus? status, string? serviceName, int take = 100, CancellationToken ct = default)
    {
        var q = _db.Incidents.Include(i => i.Service).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
        {
            q = q.Where(i => i.Title.Contains(query) || i.Key.Contains(query));
        }
        if (severity.HasValue)
        {
            q = q.Where(i => i.Severity == severity.Value);
        }
        if (status.HasValue)
        {
            q = q.Where(i => i.Status == status.Value);
        }
        if (!string.IsNullOrWhiteSpace(serviceName))
        {
            q = q.Where(i => i.Service != null && i.Service.Name == serviceName);
        }

        return await q.OrderByDescending(i => i.DetectedAt)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Incident> AddAsync(Incident incident, CancellationToken ct = default)
    {
        _db.Incidents.Add(incident);
        await _db.SaveChangesAsync(ct);
        return incident;
    }

    public async Task UpdateAsync(Incident incident, CancellationToken ct = default)
    {
        _db.Incidents.Update(incident);
        await _db.SaveChangesAsync(ct);
    }

    public async Task AddEventAsync(IncidentEvent evt, CancellationToken ct = default)
    {
        _db.IncidentEvents.Add(evt);
        await _db.SaveChangesAsync(ct);
    }
}

