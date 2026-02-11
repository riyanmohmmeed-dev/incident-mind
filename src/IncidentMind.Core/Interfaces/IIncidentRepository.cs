using IncidentMind.Core.Entities;

namespace IncidentMind.Core.Interfaces;

public interface IIncidentRepository
{
    Task<Incident?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Incident>> GetRecentAsync(int take = 50, CancellationToken ct = default);
    Task<IReadOnlyList<Incident>> GetOpenAsync(int take = 50, CancellationToken ct = default);
    Task<IReadOnlyList<Incident>> SearchAsync(string? query, IncidentSeverity? severity, IncidentStatus? status, string? serviceName, int take = 100, CancellationToken ct = default);
    Task<Incident> AddAsync(Incident incident, CancellationToken ct = default);
    Task UpdateAsync(Incident incident, CancellationToken ct = default);
    Task AddEventAsync(IncidentEvent evt, CancellationToken ct = default);
}

