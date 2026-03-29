using AutoMapper;
using Hangfire;
using LogAnalysis.Application.Common.Behaviors;
using LogAnalysis.Application.Common.Mappings;
using LogAnalysis.API.Hubs;
using LogAnalysis.API.Middleware;
using LogAnalysis.Infrastructure;
using LogAnalysis.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Host.UseSerilog();

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Log Analysis API", Version = "v1" });
});

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ValidationBehavior<,>).Assembly));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));

// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(ValidationBehavior<,>).Assembly);

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// SignalR
builder.Services.AddSignalR();

// Auth
builder.Services.AddAuthentication("Bearer").AddJwtBearer();
builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(o => o.AddPolicy("AllowAll",
    b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// Auto Migration
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    Log.Information("Database migration completed.");
}
catch (Exception ex)
{
    Log.Warning(ex, "Database migration failed - continuing anyway.");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseSerilogRequestLogging();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<LogStreamHub>("/hubs/logs");
app.UseHangfireDashboard("/hangfire");

var recurringJobs = app.Services.GetRequiredService<IRecurringJobManager>();
recurringJobs.AddOrUpdate<LogAnalysis.Infrastructure.BackgroundJobs.LogIngestionJob>(
    "log-ingestion", j => j.ExecuteAsync(), "*/5 * * * *");
recurringJobs.AddOrUpdate<LogAnalysis.Infrastructure.BackgroundJobs.AlertCheckJob>(
    "alert-check", j => j.ExecuteAsync(), "* * * * *");
recurringJobs.AddOrUpdate<LogAnalysis.Infrastructure.BackgroundJobs.LogCleanupJob>(
    "log-cleanup", j => j.ExecuteAsync(90), "0 2 * * *");

app.Run();
