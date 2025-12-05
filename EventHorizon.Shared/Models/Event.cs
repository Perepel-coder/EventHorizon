using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace EventHorizon.Shared.Models;

[Table("event")]
public class Event
{
    [Column("id")]
    public Guid Id { get; set; }

    [Column("type")]
    public EventType Type { get; set; }

    [Column("time")]
    public DateTime Time { get; set; }

    [DisallowNull]
    public List<Incident> Incidents { get; set; } = new();
}

public enum EventType
{
    None,
    Type1,
    Type2,
    Type3,
}
