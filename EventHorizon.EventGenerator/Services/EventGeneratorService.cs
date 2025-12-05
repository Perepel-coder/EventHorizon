using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Models;

namespace EventHorizon.EventGenerator.Services;

public class EventGeneratorService : BackgroundService, IEventGeneratorService
{
    private readonly IEventSender _eventSender;
    private readonly ILogger<EventGeneratorService> _logger;
    private readonly Random _random;

    public EventGeneratorService(IEventSender eventSender, ILogger<EventGeneratorService> logger)
    {
        _eventSender = eventSender;
        _logger = logger;
        _random = new Random();
    }

    /// <summary>
    ///     Жизненный цикл фоновой службы для генерации событий
    /// </summary>
    /// <param name="stoppingToken"></param>
    /// <returns></returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Сервис генерации событий запущен");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_random.Next(0, 2001), stoppingToken);

                Event @event = GenerateRandomEvent();

                await _eventSender.SendEventAsync(@event);
            }
            catch (TaskCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка в фоновом сервисе генерации событий");
            }
        }

        _logger.LogInformation("Сервис генерации событий остановлен");
    }

    /// <summary>
    ///     Метод, который генерирует событие случайного типа
    /// </summary>
    /// <returns></returns>
    private Event GenerateRandomEvent()
    {
        var eventTypes = Enum.GetValues(typeof(EventType));
        var randomType = (EventType)eventTypes.GetValue(_random.Next(1, eventTypes.Length))!;

        return new Event
        {
            Type = randomType,
            Time = DateTime.UtcNow
        };
    }

    /// <summary>
    ///     Метод для ручной генерации события 
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public async Task<bool> GenerateManualEventAsync(EventType type)
    {
        _logger.LogInformation("Ручная генерация события типа {EventType}", type.ToString());

        return Enum.IsDefined(typeof(EventType), type.ToString()) ? await _eventSender.SendEventAsync(new Event
        {
            Type = type,
            Time = DateTime.UtcNow
        }) : false;
    }
}
