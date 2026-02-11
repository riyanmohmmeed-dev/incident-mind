namespace IncidentMind.Core.Entities;

public class Service
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g. payments-api
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public string? Team { get; set; }
    public bool IsCritical { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
}

