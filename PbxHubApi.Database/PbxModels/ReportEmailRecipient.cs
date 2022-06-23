using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PbxHubApi.Database.PbxModels;

public class ReportEmailRecipient : BaseEntity<int>
{
    public Guid ReportGuid { get; set; }
    public int UserId { get; set; }
    public bool IsArchived { get; set; }
}

public class ReportEmailRecipientConfiguration : IEntityTypeConfiguration<ReportEmailRecipient>
{
    public void Configure(EntityTypeBuilder<ReportEmailRecipient> builder)
    {
        builder.ToTable(name: "ReportEmailRecipient", schema: "Reporting");
        builder.Property(x => x.ReportGuid).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.IsArchived).HasDefaultValueSql("0");
    }
}