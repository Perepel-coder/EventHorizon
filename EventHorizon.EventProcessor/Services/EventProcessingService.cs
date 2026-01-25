using EventHorizon.EventProcessor.Models;
using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Application.Repositories;
using EventHorizon.Shared.Models;
using System.Collections.Concurrent;

namespace EventHorizon.EventProcessor.Services;

public class EventProcessingService : BackgroundService, IEventProcessingService
{
    private readonly ConcurrentDictionary<Guid, PendingEvent> _pendingEvents = new();
    private readonly ILogger<EventProcessingService> _logger;
    private readonly IIncidentRepository _incidentRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IServiceScope _serviceScope;

    public EventProcessingService(
        ILogger<EventProcessingService> logger,
        IServiceScope serviceScope)
    {

        _serviceScope = serviceScope;

        _incidentRepository = _serviceScope.ServiceProvider.GetService<IIncidentRepository>();
        _logger = logger;
        _eventRepository = _serviceScope.ServiceProvider.GetService<IEventRepository>();
    }

    /// <summary>
    ///     Асинхронная обработка входящего события
    /// </summary>
    /// <param name="incomingEvent"></param>
    /// <returns></returns>
    public async Task ProcessEventAsync(Event incomingEvent)
    {
        // Проверяем Шаблон 2

        List<Incident>? incidents;
        List<PendingEvent> completedPendingEvents = new();

        await _eventRepository.AddAndSaveAsync(incomingEvent);

        foreach (var pending in _pendingEvents.Values)
        {
            if (pending.EventAwaits == incomingEvent.Type && DateTime.UtcNow <= pending.ExpiryTime)
            {
                completedPendingEvents.Add(pending);

                incidents = await CreatIncidents(incomingEvent, await _eventRepository.GetByIdAsync(pending.Id));

                if (incidents is not null)
                    await SaveIncidents(incidents);
            }
        }

        foreach (var completed in completedPendingEvents)
            _pendingEvents.TryRemove(completed.Id, out _);

        // Проверяем Шаблон 1, 3
        incidents = await CreatIncidents(incomingEvent);

        if (incidents is not null)
            await SaveIncidents(incidents);

        async Task SaveIncidents(List<Incident> incidentsToSave)
        {
            foreach (var incident in incidentsToSave)
            {
                await _incidentRepository.AddAndSaveAsync(incident);

                foreach (var ev in incident.Events)
                {
                    ev.Incidents.Add(incident);
                    _eventRepository.Update(ev);
                }
                await _eventRepository.SaveAsync();
            }
        }
    }

    /// <summary>
    ///     Создает инциденты на основе входящего события и ожидающего события (если есть)
    /// </summary>
    /// <param name="incomingEvent"></param>
    /// <param name="pendingEvent"></param>
    /// <returns></returns>
    private async Task<List<Incident>?> CreatIncidents(Event incomingEvent, Event? pendingEvent = null)
    {
        switch (incomingEvent.Type)
        {
            case EventType.Type1 when pendingEvent is null:
                EventProcesserUtils.LogIncidentCreation(_logger, "1", IncidentType.Type1, incomingEvent.Id);
                return new() { new(type: IncidentType.Type1, events: new() { incomingEvent }) };

            case EventType.Type1 when pendingEvent.Type is EventType.Type2:
                EventProcesserUtils.LogIncidentCreation(_logger, "2", IncidentType.Type2, incomingEvent.Id);

                Incident incidentType2 = new(
                    type: IncidentType.Type2,
                    events: new() { pendingEvent, incomingEvent });

                return await CheckPendingEventsAgainstIncident(incidentType2);

            case EventType.Type2 when pendingEvent is null:
                _pendingEvents.TryAdd(incomingEvent.Id, new(incomingEvent.Id, incomingEvent.Type, 20, EventType.Type1));
                EventProcesserUtils.LogEventQueued(_logger, incomingEvent.Id, incomingEvent.Type);

                return null;

            case EventType.Type3 when pendingEvent is null:
                _pendingEvents.TryAdd(incomingEvent.Id, new(incomingEvent.Id, incomingEvent.Type, 60, IncidentType.Type2));
                EventProcesserUtils.LogEventQueued(_logger, incomingEvent.Id, incomingEvent.Type);

                return null;
        }

        EventProcesserUtils.LogNoTemplateFound(_logger, incomingEvent.Id);

        return null;
    }

    /// <summary>
    ///     Создает инцидент на основе входящего инцидента и ожидающего события
    /// </summary>
    /// <param name="incomingIncident"></param>
    /// <param name="pendingEvent"></param>
    /// <returns></returns>
    private Incident? CreatIncident(Incident incomingIncident, Event? pendingEvent)
    {
        switch (incomingIncident.Type)
        {
            case IncidentType.Type2 when pendingEvent is not null && pendingEvent.Type is EventType.Type3:
                EventProcesserUtils.LogIncidentCreation(_logger, "3", IncidentType.Type3, pendingEvent.Id);

                List<Event> events = new() { pendingEvent };
                events.AddRange(incomingIncident.Events);

                return new(type: IncidentType.Type3, events: events);
        }

        EventProcesserUtils.LogNoTemplateFound(_logger, pendingEvent?.Id);

        return null;
    }

    /// <summary>
    ///     Проверка ожидающих событий на соответствие Инциденту
    /// </summary>
    /// <param name="incidentEvent"></param>
    /// <returns></returns>
    private async Task<List<Incident>> CheckPendingEventsAgainstIncident(Incident incidentEvent)
    {
        List<Incident> incidents = new() { incidentEvent };
        List<PendingEvent> completedPendingEvents = new();

        switch (incidentEvent.Type)
        {
            case IncidentType.Type2:
                foreach (var pending in _pendingEvents.Values)
                {
                    if (pending.IncidentAwaits == incidentEvent.Type && DateTime.UtcNow <= pending.ExpiryTime)
                    {
                        completedPendingEvents.Add(pending);

                        Incident? incident = CreatIncident(incidentEvent, await _eventRepository.GetByIdAsync(pending.Id));

                        if (incident is not null)
                            incidents.Add(incident);
                    }
                }
                break;
            default:
                _logger.LogError("Нет шаблона для проверки ожидающих событий по инциденту типа {type}", incidentEvent.Type);
                break;
        }

        foreach (var completed in completedPendingEvents)
            _pendingEvents.TryRemove(completed.Id, out _);

        return incidents;
    }

    /// <summary>
    ///     Жизненный цикл фоновой службы для обработки истекших интервалов ожидания
    /// </summary>
    /// <param name="stoppingToken"></param>
    /// <returns></returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTime.UtcNow;
                var expiredKeys = _pendingEvents.Where(p => now > p.Value.ExpiryTime).Select(p => p.Key).ToList();

                foreach (var key in expiredKeys)
                {
                    if (_pendingEvents.TryRemove(key, out var expiredEvent))
                    {
                        _logger.LogInformation("Срок ожидания события {EventID} истек. Создаем тип инцидента по умолчанию 1", expiredEvent.Id);

                        Event? originalEvent = await _eventRepository.GetByIdAsync(expiredEvent.Id);

                        if (originalEvent != null)
                            await _incidentRepository.AddAndSaveAsync(new(type: IncidentType.Type1, events: new() { originalEvent }));
                    }
                }

                await Task.Delay(5000, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка в очистке службы обработки событий");
                await Task.Delay(5000, stoppingToken);
            }
        }

        _serviceScope?.Dispose();
    }
}