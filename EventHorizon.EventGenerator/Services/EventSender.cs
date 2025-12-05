using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Models;

namespace EventHorizon.EventGenerator.Services;

public class EventSender : IEventSender
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EventSender> _logger;
    private const string _apiV1EventsPath = "api/events";

    public EventSender(HttpClient httpClient, ILogger<EventSender> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> SendEventAsync(Event @event)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(_apiV1EventsPath, @event);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Событие с типом {EventType} успешно отправлено", @event.Type);
                return true;
            }

            _logger.LogWarning("Ошибка при отправке события с типом {EventType}. Статус: {StatusCode}", @event.Type, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Неожиданное исключение при отправке события с типом {EventType}", @event.Type);
            return false;
        }
    }
}