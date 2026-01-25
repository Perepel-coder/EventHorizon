using EventHorizon.Shared.Contracts;
using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Application.Interfaces;

public interface IIncidentRepository
{
    Task<Incident?> GetByIdAsync(Guid id);
    Task AddAndSaveAsync(Incident incident);
    Task AddAsync(Incident incident);
    Task<PaginatedResult<Incident>> GetPaginatedAsync(IncidentsQueryRequest request);
    Task<List<IncidentTypeStats>> GetStatisticsAsync();
}

public class IncidentTypeStats
{
    public IncidentType Type { get; set; }
    public int Count { get; set; }
    public DateTime LastCreated { get; set; }
}