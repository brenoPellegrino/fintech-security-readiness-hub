using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SecurityHub.Core.Assessments;

namespace SecurityHub.Data.Configurations;

public class AssessmentResponseConfiguration : IEntityTypeConfiguration<AssessmentResponse>
{
    public void Configure(EntityTypeBuilder<AssessmentResponse> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.ControlId)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(r => r.Notes)
            .HasMaxLength(2000);

        builder.HasIndex(r => new { r.CompanyProfileId, r.ControlId })
            .IsUnique();
    }
}
