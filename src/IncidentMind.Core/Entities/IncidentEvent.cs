namespace IncidentMind.Core.Entities;

public class IncidentEvent
{
    public Guid Id { get; set; }
    public Guid IncidentId { get; set; }
    public Incident Incident { get; set; } = null!;

    public DateTime OccurredAt { get; set; }
    public string Type { get; set; } = string.Empty; // Created, StatusChanged, Note, Alert, Mitigation
    public string? Summary { get; set; }
    public string? Details { get; set; }
    public string? Actor { get; set; } // user, system
}

