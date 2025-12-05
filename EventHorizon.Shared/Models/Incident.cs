using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace EventHorizon.Shared.Models;

[Table("incident")]
public class Incident
{
    [Column("id")]
    public Guid Id { get; set; }

    [Column("type")]
    public IncidentType Type { get; set; }

    [Column("time")]
    public DateTime Time { get; set; }

    [DisallowNull]
    public List<Event> Events { get; set; } = new();

    public Incident() { }

    public Incident(IncidentType type)
    {
        Type = type;
        Time = DateTime.UtcNow;
    }

    public Incident(IncidentType type, DateTime time)
    {
        Type = type;
        Time = time;
    }

    public Incident(IncidentType type, DateTime time, List<Event> events) : this(type, time)
    {
        Events = events;
    }

    public Incident(IncidentType type, List<Event> events) : this(type)
    {
        Events = events;
    }
}

public enum IncidentType
{
    None,
    Type1,
    Type2,
    Type3,
}