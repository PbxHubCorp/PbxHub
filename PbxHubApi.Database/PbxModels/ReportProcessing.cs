using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PbxHubApi.Database.PbxModels;

public class ReportProcessing : BaseEntity<int>
{
    public Guid ReportGuid { get; set; }
    public Guid JobGuid { get; set; }
    public DateTime ProcessingDateTimeUtc { get; set; }
    public int Delivery { get; set; }
    public bool Success { get; set; }
}

public class ReportDataConfiguration : IEntityTypeConfiguration<ReportProcessing>
{
    public void Configure(EntityTypeBuilder<ReportProcessing> builder)
    {
        builder.ToTable("ReportProcessing", schema: "Reporting");
        builder.Property(x => x.ReportGuid).IsRequired();
        builder.Property(x => x.JobGuid).IsRequired();
        builder.Property(x => x.ProcessingDateTimeUtc).HasDefaultValueSql("getutcdate()");
        builder.Property(x => x.Delivery).IsRequired();
        builder.Property(x => x.Success).HasDefaultValue(true);
    }
}