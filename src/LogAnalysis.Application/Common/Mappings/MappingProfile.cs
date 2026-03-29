using AutoMapper;
using LogAnalysis.Domain.Entities;

namespace LogAnalysis.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<LogEntry, LogEntry>();
        CreateMap<LogSource, LogSource>();
        CreateMap<LogAlert, LogAlert>();
        CreateMap<LogAnalysisResult, LogAnalysisResult>();
    }
}
