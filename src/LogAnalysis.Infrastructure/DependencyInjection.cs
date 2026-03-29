using Hangfire;
using Hangfire.SqlServer;
using LogAnalysis.Application.Common.Interfaces;
using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Application.Interfaces.Services;
using LogAnalysis.Infrastructure.BackgroundJobs;
using LogAnalysis.Infrastructure.Parsers;
using LogAnalysis.Infrastructure.Persistence;
using LogAnalysis.Infrastructure.Persistence.Repositories;
using LogAnalysis.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace LogAnalysis.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // SQL Server
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // Redis (opsiyonel)
        var redisConn = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        try
        {
            var multiplexer = ConnectionMultiplexer.Connect(redisConn);
            services.AddSingleton<IConnectionMultiplexer>(multiplexer);
        }
        catch { /* Redis yoksa devam et */ }

        // Repositories
        services.AddScoped<ILogEntryRepository, LogEntryRepository>();
        services.AddScoped<ILogSourceRepository, LogSourceRepository>();
        services.AddScoped<IAlertRepository, AlertRepository>();

        // Parsers
        services.AddScoped<ILogParser, NginxLogParser>();
        services.AddScoped<ILogParser, ApacheLogParser>();
        services.AddScoped<ILogParser, IisLogParser>();
        services.AddScoped<ILogParser, JsonLogParser>();
        services.AddScoped<ILogParser, SerilogLogParser>();

        // Services
        services.AddScoped<ILogParserService, LogParserService>();
        services.AddScoped<ILogAnalysisService, LogAnalysisService>();
        services.AddScoped<IAnomalyDetectionService, AnomalyDetectionService>();
        services.AddScoped<ICacheService, CacheService>();
        services.AddScoped<IFileIngestionService, FileIngestionService>();
        services.AddScoped<INotificationService, NotificationService>();

        // Hangfire
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));
        services.AddHangfireServer();

        // Background Jobs
        services.AddScoped<LogIngestionJob>();
        services.AddScoped<AlertCheckJob>();
        services.AddScoped<LogCleanupJob>();

        return services;
    }
}
