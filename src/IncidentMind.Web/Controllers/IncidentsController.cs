using IncidentMind.Core.Entities;
using IncidentMind.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IncidentMind.Web.Controllers;

public class IncidentsController : Controller
{
    private readonly IIncidentRepository _incidents;
    private readonly IServiceRepository _services;
    private readonly IAiIncidentAnalysisService _ai;

    public IncidentsController(IIncidentRepository incidents, IServiceRepository services, IAiIncidentAnalysisService ai)
    {
        _incidents = incidents;
        _services = services;
        _ai = ai;
    }

    public async Task<IActionResult> Index(string? query, IncidentSeverity? severity, IncidentStatus? status, string? serviceName, CancellationToken ct)
    {
        ViewBag.Services = await _services.GetAllAsync(ct);
        ViewBag.Query = query ?? "";
        ViewBag.SeverityFilter = severity.HasValue ? (int)severity.Value : (int?)null;
        ViewBag.StatusFilter = status.HasValue ? (int)status.Value : (int?)null;
        ViewBag.ServiceName = serviceName ?? "";

        var list = await _incidents.SearchAsync(query, severity, status, serviceName, 100, ct);
        return View(list);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        ViewBag.Services = await _services.GetAllAsync(ct);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string title, string key, IncidentSeverity severity, string environment, string? description, Guid? serviceId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            ViewBag.Services = await _services.GetAllAsync(ct);
            ModelState.AddModelError(nameof(title), "Title is required.");
            return View();
        }

        var incident = new Incident
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Key = string.IsNullOrWhiteSpace(key) ? $"P-{Random.Shared.Next(1000, 9999)}" : key.Trim(),
            Severity = severity,
            Environment = string.IsNullOrWhiteSpace(environment) ? "Prod" : environment.Trim(),
            Description = description,
            ServiceId = serviceId,
            DetectedAt = DateTime.UtcNow,
            Status = IncidentStatus.Open,
            CreatedBy = User.Identity?.Name ?? "anonymous",
            OnCallOwner = User.Identity?.Name ?? "anonymous"
        };

        await _incidents.AddAsync(incident, ct);
        return RedirectToAction(nameof(Details), new { id = incident.Id });
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var incident = await _incidents.GetByIdAsync(id, ct);
        if (incident == null) return NotFound();
        return View(incident);
    }

    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        var incident = await _incidents.GetByIdAsync(id, ct);
        if (incident == null) return NotFound();
        ViewBag.Services = await _services.GetAllAsync(ct);
        return View(incident);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, string title, string key, string? description, IncidentSeverity severity, IncidentStatus status, string environment, string? onCallOwner, Guid? serviceId, CancellationToken ct)
    {
        var incident = await _incidents.GetByIdAsync(id, ct);
        if (incident == null) return NotFound();

        if (string.IsNullOrWhiteSpace(title))
        {
            ViewBag.Services = await _services.GetAllAsync(ct);
            ModelState.AddModelError(nameof(title), "Title is required.");
            return View(incident);
        }

        incident.Title = title.Trim();
        if (!string.IsNullOrWhiteSpace(key)) incident.Key = key.Trim();
        incident.Description = description;
        incident.Severity = severity;
        incident.Environment = string.IsNullOrWhiteSpace(environment) ? "Prod" : environment.Trim();
        incident.OnCallOwner = string.IsNullOrWhiteSpace(onCallOwner) ? null : onCallOwner.Trim();
        incident.ServiceId = serviceId;

        var previousStatus = incident.Status;
        incident.Status = status;

        var now = DateTime.UtcNow;
        if (status >= IncidentStatus.Investigating && !incident.AcknowledgedAt.HasValue)
            incident.AcknowledgedAt = now;
        if (status >= IncidentStatus.Mitigated && !incident.MitigatedAt.HasValue)
            incident.MitigatedAt = now;
        if (status >= IncidentStatus.Resolved && !incident.ResolvedAt.HasValue)
            incident.ResolvedAt = now;

        await _incidents.UpdateAsync(incident, ct);
        TempData["Message"] = "Incident updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Analyze(Guid id, CancellationToken ct)
    {
        var incident = await _incidents.GetByIdAsync(id, ct);
        if (incident == null) return NotFound();

        var result = await _ai.AnalyzeAsync(incident, null, ct);
        incident.AiSummary = result.Summary;
        incident.AiRootCause = result.RootCause;
        incident.AiNextActions = result.NextActions;
        await _incidents.UpdateAsync(incident, ct);

        TempData["Message"] = "AI analysis completed.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEvent(Guid id, string type, string? summary, string? details, CancellationToken ct)
    {
        var incident = await _incidents.GetByIdAsync(id, ct);
        if (incident == null) return NotFound();

        var evt = new IncidentEvent
        {
            Id = Guid.NewGuid(),
            IncidentId = id,
            OccurredAt = DateTime.UtcNow,
            Type = string.IsNullOrWhiteSpace(type) ? "Note" : type.Trim(),
            Summary = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim(),
            Details = string.IsNullOrWhiteSpace(details) ? null : details.Trim(),
            Actor = User.Identity?.Name ?? "anonymous"
        };
        await _incidents.AddEventAsync(evt, ct);
        TempData["Message"] = "Event added.";
        return RedirectToAction(nameof(Details), new { id });
    }
}

