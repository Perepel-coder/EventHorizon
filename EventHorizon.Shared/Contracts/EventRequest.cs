using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Contracts;

public record EventRequest(EventType Type);