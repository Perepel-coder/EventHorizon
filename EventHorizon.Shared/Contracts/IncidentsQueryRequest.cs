using EventHorizon.Shared.Models;

namespace EventHorizon.Shared.Contracts;

public record IncidentsQueryRequest(
    int PageNumber = 1, 
    int PageSize = 10, 
    bool SortDescending = true, 
    IncidentType? TypeFilter = null);
