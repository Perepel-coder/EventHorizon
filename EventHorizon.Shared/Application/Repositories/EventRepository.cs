using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Application.Repositories;

public class EventRepository : IEventRepository
{
    private readonly IApplicationDbContext _context;

    public EventRepository(IApplicationDbContext context) => _context = context;


    public async Task AddAndSaveAsync(Event @event)
    {
        await _context.Events.AddAsync(@event);
        await _context.SaveChangesAsync();
    }

    public async Task AddAsync(Event @event) => await _context.Events.AddAsync(@event);

    public async Task<Event?> GetByIdAsync(Guid id) => await _context.Events.FindAsync(id);

    public void Update(Event @event) => _context.Events.Update(@event);
    public async Task SaveAsync() => await _context.SaveChangesAsync();
}
