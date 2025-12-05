using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Application.Interfaces;

public interface IEventSender
{
    Task<bool> SendEventAsync(Event @event);
}
