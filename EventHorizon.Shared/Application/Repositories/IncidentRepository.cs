using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Contracts;
using EventHorizon.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHorizon.Shared.Application.Repositories;

public class IncidentRepository : IIncidentRepository
{
    private readonly IApplicationDbContext _context;

    public IncidentRepository(IApplicationDbContext context) => _context = context;

    public async Task<Incident?> GetByIdAsync(Guid id)
    {
        return await _context.Incidents
            .Include(i => i.Events)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task AddAndSaveAsync(Incident incident)
    {
        await _context.Incidents.AddAsync(incident);
        await _context.SaveChangesAsync();
    }

    public async Task AddAsync(Incident incident) => await _context.Incidents.AddAsync(incident);

    public async Task<PaginatedResult<Incident>> GetPaginatedAsync(IncidentsQueryRequest request)
    {
        var query = _context.Incidents
            .Include(i => i.Events)
            .AsQueryable();

        // Фильтрация
        if (request.TypeFilter.HasValue)
            query = query.Where(i => i.Type == request.TypeFilter.Value);

        // Сортировка
        query = request.SortDescending
                ? query.OrderByDescending(i => i.Time)
                : query.OrderBy(i => i.Time);

        // Получаем общее количество
        var totalCount = await query.CountAsync();

        // Пагинация
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PaginatedResult<Incident>
        {
            Items = items,
            TotalCount = totalCount
        };
    }

    public async Task<List<IncidentTypeStats>> GetStatisticsAsync()
    {
        return await _context.Incidents
            .GroupBy(i => i.Type)
            .Select(g => new IncidentTypeStats
            {
                Type = g.Key,
                Count = g.Count(),
                LastCreated = g.Max(i => i.Time)
            })
            .ToListAsync();
    }
}
