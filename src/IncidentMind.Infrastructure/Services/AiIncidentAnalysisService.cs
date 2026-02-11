using System.Net.Http.Json;
using System.Text.Json;
using IncidentMind.Core.Entities;
using IncidentMind.Core.Interfaces;
using Microsoft.Extensions.Options;

namespace IncidentMind.Infrastructure.Services;

public class OpenAiOptions
{
    public const string Section = "OpenAI";
    public string? ApiKey { get; set; }
    public string Model { get; set; } = "gpt-4o-mini";
    public string BaseUrl { get; set; } = "https://api.openai.com/v1/";
}

public class AiIncidentAnalysisService : IAiIncidentAnalysisService
{
    private readonly HttpClient _http;
    private readonly OpenAiOptions _options;

    public AiIncidentAnalysisService(HttpClient http, IOptions<OpenAiOptions> options)
    {
        _http = http;
        _options = options.Value;
        if (!string.IsNullOrEmpty(_options.ApiKey))
        {
            _http.BaseAddress = new Uri(_options.BaseUrl);
            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.ApiKey);
        }
    }

    public async Task<IncidentAiAnalysis> AnalyzeAsync(Incident incident, string? rawLogText, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
        {
            return new IncidentAiAnalysis
            {
                Summary = "Configure OpenAI:ApiKey in appsettings to enable AI-powered incident summaries.",
                RootCause = "Once configured, AI will infer likely root causes from incident context and logs.",
                NextActions = "Add an OpenAI API key, then re-run analysis from the incident detail page."
            };
        }

        var prompt = $$"""
        You are an SRE assistant. Analyze this incident and respond ONLY with JSON.

        Required JSON shape:
        {
          "summary": "...",
          "root_cause": "...",
          "next_actions": "..."
        }

        Incident:
        Key: {{incident.Key}}
        Title: {{incident.Title}}
        Severity: {{incident.Severity}}
        Status: {{incident.Status}}
        Service: {{incident.Service?.Name}}
        Environment: {{incident.Environment}}
        Description: {{incident.Description}}

        Recent log excerpt (may be empty):
        {{rawLogText}}
        """;

        var payload = new
        {
            model = _options.Model,
            messages = new[] { new { role = "user", content = prompt } },
            max_tokens = 600
        };

        var response = await _http.PostAsJsonAsync("chat/completions", payload, ct);
        response.EnsureSuccessStatusCode();

        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var content = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";

        var json = ExtractJson(content);
        try
        {
            var root = JsonDocument.Parse(json).RootElement;
            return new IncidentAiAnalysis
            {
                Summary = root.GetProperty("summary").GetString() ?? "",
                RootCause = root.GetProperty("root_cause").GetString() ?? "",
                NextActions = root.GetProperty("next_actions").GetString() ?? ""
            };
        }
        catch
        {
            return new IncidentAiAnalysis
            {
                Summary = content,
                RootCause = "",
                NextActions = ""
            };
        }
    }

    private static string ExtractJson(string s)
    {
        var start = s.IndexOf('{');
        var end = s.LastIndexOf('}');
        if (start >= 0 && end > start)
        {
            return s[start..(end + 1)];
        }
        return s;
    }
}

