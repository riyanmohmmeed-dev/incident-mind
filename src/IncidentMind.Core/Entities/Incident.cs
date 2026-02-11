namespace IncidentMind.Core.Entities;

public class Incident
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty; // P-1234
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public IncidentSeverity Severity { get; set; }
    public IncidentStatus Status { get; set; } = IncidentStatus.Open;

    public Guid? ServiceId { get; set; }
    public Service? Service { get; set; }

    public string Environment { get; set; } = "Prod";
    public DateTime DetectedAt { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime? MitigatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    public string? CreatedBy { get; set; }
    public string? OnCallOwner { get; set; }

    public string? AiSummary { get; set; }
    public string? AiRootCause { get; set; }
    public string? AiNextActions { get; set; }

    public ICollection<IncidentEvent> Events { get; set; } = new List<IncidentEvent>();
}

