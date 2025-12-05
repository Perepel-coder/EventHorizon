using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Contracts;

public record IncidentsQueryResponse(List<Incident> Incidents, int TotalCount);