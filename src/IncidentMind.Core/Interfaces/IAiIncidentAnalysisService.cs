using IncidentMind.Core.Entities;

namespace IncidentMind.Core.Interfaces;

public class IncidentAiAnalysis
{
    public string Summary { get; set; } = string.Empty;
    public string RootCause { get; set; } = string.Empty;
    public string NextActions { get; set; } = string.Empty;
}

public interface IAiIncidentAnalysisService
{
    Task<IncidentAiAnalysis> AnalyzeAsync(Incident incident, string? rawLogText, CancellationToken ct = default);
}

