using IncidentMind.Core.Entities;
using IncidentMind.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IncidentMind.Web.Controllers;

public class ServicesController : Controller
{
    private readonly IServiceRepository _services;

    public ServicesController(IServiceRepository services) => _services = services;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var list = await _services.GetAllAsync(ct);
        return View(list);
    }

    public IActionResult Create() => View(new Service { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string? displayName, string? description, string? team, bool isCritical, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(nameof(name), "Name is required.");
            return View(new Service { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow });
        }

        var service = new Service
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Team = string.IsNullOrWhiteSpace(team) ? null : team.Trim(),
            IsCritical = isCritical,
            CreatedAt = DateTime.UtcNow
        };
        await _services.AddAsync(service, ct);
        TempData["Message"] = "Service created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        var service = await _services.GetByIdAsync(id, ct);
        if (service == null) return NotFound();
        return View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, string name, string? displayName, string? description, string? team, bool isCritical, CancellationToken ct)
    {
        var service = await _services.GetByIdAsync(id, ct);
        if (service == null) return NotFound();

        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(nameof(name), "Name is required.");
            return View(service);
        }

        service.Name = name.Trim();
        service.DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
        service.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        service.Team = string.IsNullOrWhiteSpace(team) ? null : team.Trim();
        service.IsCritical = isCritical;
        await _services.UpdateAsync(service, ct);
        TempData["Message"] = "Service updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _services.DeleteAsync(id, ct);
        TempData["Message"] = "Service deleted.";
        return RedirectToAction(nameof(Index));
    }
}
