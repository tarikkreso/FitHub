using FitHub.Domain.Entities.Training;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitHub.Infrastructure.Database.Configurations.Training;

public sealed class FitnessPlanVariantEntityConfiguration : IEntityTypeConfiguration<FitnessPlanVariants>
{
    public void Configure(EntityTypeBuilder<FitnessPlanVariants> b)
    {
        b.ToTable("FitnessPlanVariants");
        b.HasKey(x => x.VariantID);

        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        b.Property(x => x.Price)
            .HasPrecision(18, 2);

        b.HasOne(x => x.FitnessPlan)
            .WithMany(x => x.Variants)
            .HasForeignKey(x => x.PlanID);
    }
}
