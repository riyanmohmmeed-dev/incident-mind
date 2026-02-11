using IncidentMind.Core.Interfaces;
using IncidentMind.Infrastructure.Data;
using IncidentMind.Infrastructure.Repositories;
using IncidentMind.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IncidentMind.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OpenAiOptions>(configuration.GetSection(OpenAiOptions.Section));

        var conn = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite(conn ?? "Data Source=IncidentMind.db");
            options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        });

        services.AddScoped<IIncidentRepository, IncidentRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddHttpClient<IAiIncidentAnalysisService, AiIncidentAnalysisService>();

        return services;
    }
}

