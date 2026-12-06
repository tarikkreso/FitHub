using FitHub.Domain.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitHub.Infrastructure.Database.Configurations.Communication;

public sealed class NotificationEntityConfiguration : IEntityTypeConfiguration<Notifications>
{
    public void Configure(EntityTypeBuilder<Notifications> b)
    {
        b.ToTable("Notifications");
        b.HasKey(x => x.NotificationID);

        b.Property(x => x.Title).IsRequired().HasMaxLength(150);
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.Priority).IsRequired().HasMaxLength(20);
        b.Property(x => x.Category).IsRequired().HasMaxLength(30);

        b.HasOne(x => x.FitnessCenter)
            .WithMany()
            .HasForeignKey(x => x.CenterID);
    }
}
