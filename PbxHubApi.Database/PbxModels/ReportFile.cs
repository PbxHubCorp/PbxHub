using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PbxHubApi.Database.PbxModels;

public class ReportFile : BaseEntity<int>
{
    public Guid ReportGuid { get; set; }
    public DateTime CreateDateTimeUtc { get; set; }
    public string FileName { get; set; }
    public string ContentType { get; set; }
    public byte[] Content { get; set; }
}

public class ReportFileConfiguration : IEntityTypeConfiguration<ReportFile>
{
    public void Configure(EntityTypeBuilder<ReportFile> builder)
    {
        builder.ToTable(name: "ReportFile", schema: "Reporting");
        builder.Property(x => x.ReportGuid).IsRequired();
        builder.Property(x => x.CreateDateTimeUtc).IsRequired().HasDefaultValueSql("getutcdate()");
        builder.Property(x => x.FileName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.ContentType).HasColumnType("nvarchar").HasMaxLength(75).IsRequired();
        builder.Property(x => x.Content).HasColumnType("varbinary(max)").IsRequired();
    }
};