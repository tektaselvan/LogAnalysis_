FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/LogAnalysis.API/LogAnalysis.API.csproj", "src/LogAnalysis.API/"]
COPY ["src/LogAnalysis.Application/LogAnalysis.Application.csproj", "src/LogAnalysis.Application/"]
COPY ["src/LogAnalysis.Infrastructure/LogAnalysis.Infrastructure.csproj", "src/LogAnalysis.Infrastructure/"]
COPY ["src/LogAnalysis.Domain/LogAnalysis.Domain.csproj", "src/LogAnalysis.Domain/"]
RUN dotnet restore "src/LogAnalysis.API/LogAnalysis.API.csproj"
COPY . .
WORKDIR "/src/src/LogAnalysis.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LogAnalysis.API.dll"]
