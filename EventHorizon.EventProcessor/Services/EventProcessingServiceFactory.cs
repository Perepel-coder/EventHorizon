using EventHorizon.Shared.Application.Interfaces;

namespace EventHorizon.EventProcessor.Services;

public interface IEventProcessingServiceFactory
{
    EventProcessingService Create();
}

public class EventProcessingServiceFactory : IEventProcessingServiceFactory
{
    private IServiceProvider _serviceProvider;

    public EventProcessingServiceFactory()
    {
        _serviceProvider = null!;
    }

    public void SetServiceProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public EventProcessingService Create()
    {
        if (_serviceProvider == null)
            throw new InvalidOperationException("ServiceProvider not set. Call SetServiceProvider first.");

        var scope = _serviceProvider.CreateScope();

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<EventProcessingService>>();
        var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();
        var incidentRepository = scope.ServiceProvider.GetRequiredService<IIncidentRepository>();

        return new EventProcessingService(incidentRepository, eventRepository, logger, scope);
    }
}