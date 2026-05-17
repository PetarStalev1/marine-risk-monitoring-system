using MaritimeRisk.Core.Entities;
using MaritimeRisk.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MaritimeRisk.Infrastructure.Repositories;

public class ZoneRepository
{
    private readonly MaritimeDbContext _context;

    public ZoneRepository(MaritimeDbContext context)
    {
        _context = context;
    }

    public async Task<List<Zone>> GetAllWithSnapshotAsync()
    {
        return await _context.Zones
            .Include(z => z.WeatherSnapshot)
            .Where(z => z.IsActive)
            .ToListAsync();
    }

    public async Task<Zone?> GetByIdAsync(int id)
    {
        return await _context.Zones
            .Include(z => z.WeatherSnapshot)
            .Include(z => z.RiskLogs.OrderByDescending(l => l.AssessedAt).Take(10))
            .FirstOrDefaultAsync(z => z.Id == id);
    }
}