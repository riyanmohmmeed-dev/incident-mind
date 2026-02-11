using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using IncidentMind.Core.Interfaces;
using IncidentMind.Web.Models;

namespace IncidentMind.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IIncidentRepository _incidents;

    public HomeController(ILogger<HomeController> logger, IIncidentRepository incidents)
    {
        _logger = logger;
        _incidents = incidents;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var open = await _incidents.GetOpenAsync(50, ct);
        ViewBag.OpenIncidents = open;
        ViewBag.OpenCount = open.Count;
        ViewBag.Sev1Count = open.Count(i => i.Severity == Core.Entities.IncidentSeverity.Sev1);
        ViewBag.Sev2Count = open.Count(i => i.Severity == Core.Entities.IncidentSeverity.Sev2);
        ViewBag.Sev3Count = open.Count(i => i.Severity == Core.Entities.IncidentSeverity.Sev3);
        var topService = open.Where(i => i.Service != null).GroupBy(i => i.Service!.Name).OrderByDescending(g => g.Count()).FirstOrDefault();
        ViewBag.TopServiceName = topService?.Key ?? "—";
        ViewBag.TopServiceCount = topService?.Count() ?? 0;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult ComingSoon(string section = "")
    {
        ViewBag.Section = string.IsNullOrEmpty(section) ? "Feature" : section;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
