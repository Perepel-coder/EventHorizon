using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Application.Interfaces;

public interface IEventProcessingService
{
    Task ProcessEventAsync(Event incomingEvent);
}
