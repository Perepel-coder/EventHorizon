using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Application.Interfaces;

public interface IEventGeneratorService
{
    Task<bool> GenerateManualEventAsync(EventType type);
}
