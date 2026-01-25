using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Application.Interfaces;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(Guid id);
    Task AddAndSaveAsync(Event @event);
    Task AddAsync(Event @event);
    void Update(Event @event);
    Task SaveAsync();
}
