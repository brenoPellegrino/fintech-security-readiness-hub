using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SecurityHub.Core.Profiles;

namespace SecurityHub.Data.Configurations;

public class CompanyProfileConfiguration : IEntityTypeConfiguration<CompanyProfile>
{
    public void Configure(EntityTypeBuilder<CompanyProfile> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.OwnerUserId)
            .HasMaxLength(450);

        builder.PrimitiveCollection(p => p.BusinessModels);
        builder.PrimitiveCollection(p => p.StatesServed);

        builder.HasMany(p => p.Responses)
            .WithOne()
            .HasForeignKey(r => r.CompanyProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
