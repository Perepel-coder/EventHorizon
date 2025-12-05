using EventHorizon.Shared.Models;

namespace EventHorizon.EventProcessor.Models;

public class PendingEvent
{
    public Guid Id { get; set; }

    public EventType Type { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime ExpiryTime { get; set; }

    public EventType EventAwaits { get; set; } = EventType.None;

    public IncidentType IncidentAwaits { get; set; } = IncidentType.None;

    public PendingEvent() { }

    public PendingEvent(Guid id, EventType type, double period) 
    {
        Id = id;
        Type = type;
        StartTime = DateTime.UtcNow;
        ExpiryTime = DateTime.UtcNow.AddSeconds(period);
    }

    public PendingEvent(Guid id, EventType type, double period, EventType eventAwaits) : this(id, type, period)
    {
        EventAwaits = eventAwaits;
    }

    public PendingEvent(Guid id, EventType type, double period, IncidentType incidentAwaits) : this(id, type, period)
    {
        IncidentAwaits = incidentAwaits;
    }
}