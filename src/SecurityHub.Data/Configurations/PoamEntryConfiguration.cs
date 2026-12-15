using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SecurityHub.Core.Poam;

namespace SecurityHub.Data.Configurations;

public class PoamEntryConfiguration : IEntityTypeConfiguration<PoamEntry>
{
    public void Configure(EntityTypeBuilder<PoamEntry> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.RiskId)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.Owner)
            .HasMaxLength(200);

        builder.Property(p => p.ResourcesRequired)
            .HasMaxLength(500);

        builder.Property(p => p.ExceptionApprovedBy)
            .HasMaxLength(200);

        builder.Property(p => p.ExceptionRationale)
            .HasMaxLength(1000);

        builder.HasIndex(p => new { p.CompanyProfileId, p.RiskId });
    }
}
