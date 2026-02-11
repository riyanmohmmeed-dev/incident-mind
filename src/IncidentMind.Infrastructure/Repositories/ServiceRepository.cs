using IncidentMind.Core.Entities;
using IncidentMind.Core.Interfaces;
using IncidentMind.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IncidentMind.Infrastructure.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly AppDbContext _db;

    public ServiceRepository(AppDbContext db) => _db = db;

    public async Task<Service?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Services.FindAsync([id], ct);

    public async Task<IReadOnlyList<Service>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Services.OrderBy(s => s.Name).AsNoTracking().ToListAsync(ct);

    public async Task<Service> AddAsync(Service service, CancellationToken ct = default)
    {
        _db.Services.Add(service);
        await _db.SaveChangesAsync(ct);
        return service;
    }

    public async Task UpdateAsync(Service service, CancellationToken ct = default)
    {
        _db.Services.Update(service);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var service = await _db.Services.FindAsync([id], ct);
        if (service != null)
        {
            _db.Services.Remove(service);
            await _db.SaveChangesAsync(ct);
        }
    }
}
