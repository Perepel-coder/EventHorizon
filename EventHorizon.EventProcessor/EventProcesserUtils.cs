using EventHorizon.EventProcessor.Services;
using EventHorizon.Shared.Models;

namespace EventHorizon.EventProcessor;

public static class EventProcesserUtils
{
    public static void LogIncidentCreation(
        ILogger<EventProcessingService> logger, 
        string patternName, IncidentType incidentType, 
        Guid incomingEventId) =>
        logger.LogInformation("Шаблон {patternName}: создали инцидент {type} для события {id}", patternName, incidentType.ToString(), incomingEventId);

    public static void LogEventQueued(
        ILogger<EventProcessingService> logger, 
        Guid incomingEventId, 
        EventType incidentType) =>
        logger.LogInformation("Занесли событие {id} с типом {type} в лист ожидания", incomingEventId, incidentType.ToString());

    public static void LogNoTemplateFound(
        ILogger<EventProcessingService> logger,
        Guid? incomingEventId) =>
        logger.LogError("Не удалось подобрать шаблон для события {eventId}", incomingEventId);

}
