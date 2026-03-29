# Log Analysis API

.NET 8 Web API for log analysis built with Clean Architecture.

## Features
- Multi-format log parsing (Nginx, Apache, IIS, JSON, Serilog)
- CQRS with MediatR
- Real-time log streaming via SignalR
- Anomaly detection
- Alert system with background job checks
- MSSQL + Redis
- Hangfire background jobs

## Getting Started
```bash
cd docker
docker-compose up -d
cd ../src/LogAnalysis.API
dotnet run
```
Swagger: http://localhost:5000/swagger
Hangfire: http://localhost:5000/hangfire
