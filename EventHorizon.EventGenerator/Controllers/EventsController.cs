using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Contracts;
using EventHorizon.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventHorizon.EventGenerator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventGeneratorService _eventGenerator;

    public EventsController(IEventGeneratorService eventGenerator)
    {
        _eventGenerator = eventGenerator;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GenerateEvent([FromBody] EventRequest request) =>
        (await _eventGenerator.GenerateManualEventAsync(request.Type)) ?
            Ok(new { Message = "Событие успешно сгенерировано и отправлено" }) :
            StatusCode(500, new { Message = "Не удалось отправить событие процессору" });

    [HttpPost("generate-random")]
    public async Task<IActionResult> GenerateRandomEvent()
    {
        Array eventTypes = Enum.GetValues(typeof(EventType));
        var randomType = (EventType)eventTypes.GetValue(new Random().Next(1, eventTypes.Length))!;

        return (await _eventGenerator.GenerateManualEventAsync(randomType)) ?
            Ok(new { Message = "Событие случайного типа сгенерировано и отправлено", EventType = randomType }) :
            StatusCode(500, new { Message = "Не удалось отправить событие процессору" });
    }
}