using EventHorizon.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHorizon.Shared.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Event> Events { get; set; }
    DbSet<Incident> Incidents { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
