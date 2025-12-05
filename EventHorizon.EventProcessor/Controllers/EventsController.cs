using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Contracts;
using EventHorizon.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventProcessor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IIncidentRepository _incidentRepository;
    private readonly IEventProcessingService _eventProcessor;
    private readonly ILogger<EventsController> _logger;

    public EventsController(IIncidentRepository incidentRepository, IEventProcessingService eventProcessor, ILogger<EventsController> logger)
    {
        _incidentRepository = incidentRepository;
        _eventProcessor = eventProcessor;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> ProcessEvent([FromBody] Event @event)
    {
        try
        {
            await _eventProcessor.ProcessEventAsync(@event);
            return Ok(new { Message = "Событие успешно обработано" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Неожиданное исключение при обработке события {EventId}", @event.Id);
            return StatusCode(500, new { Message = "Неожиданное исключение при обработке события" });
        }
    }

    [HttpPost("get-incidents")]
    public async Task<ActionResult<IncidentsQueryResponse>> GetIncidents([FromBody] IncidentsQueryRequest request)
    {
        try
        {
            var result = await _incidentRepository.GetPaginatedAsync(request);

            var response = new IncidentsQueryResponse
            (
                Incidents: result.Items.Select(incident => new Incident
                {
                    Id = incident.Id,
                    Type = incident.Type,
                    Time = incident.Time,
                    Events = incident.Events.Select(e => new Event
                    {
                        Id = e.Id,
                        Type = e.Type,
                        Time = e.Time
                    }).ToList()
                }).ToList(),
                TotalCount: result.TotalCount
            );

            _logger.LogInformation("Получено {Count} инцидентов", result.Items.Count);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Неожиданное исключение при запросе списка инцидентов");
            return StatusCode(500, new { Message = "Неожиданное исключение при запросе списка инцидентов" });
        }
    }
}