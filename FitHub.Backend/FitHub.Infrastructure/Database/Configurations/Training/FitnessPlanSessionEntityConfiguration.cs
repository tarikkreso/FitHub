using FitHub.Domain.Entities.Training;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitHub.Infrastructure.Database.Configurations.Training;

public sealed class FitnessPlanSessionEntityConfiguration : IEntityTypeConfiguration<FitnessPlanSessions>
{
    public void Configure(EntityTypeBuilder<FitnessPlanSessions> b)
    {
        b.ToTable("FitnessPlanSessions");
        b.HasKey(x => x.SessionID);

        b.Property(x => x.Title).IsRequired().HasMaxLength(150);
        b.Property(x => x.Content).IsRequired().HasMaxLength(4000);

        b.HasOne(x => x.FitnessPlan)
            .WithMany(x => x.Sessions)
            .HasForeignKey(x => x.PlanID);
    }
}
