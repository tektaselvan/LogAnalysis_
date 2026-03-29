using LogAnalysis.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogAnalysis.Infrastructure.Persistence.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<LogAlert>
{
    public void Configure(EntityTypeBuilder<LogAlert> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Pattern).IsRequired();
    }
}
