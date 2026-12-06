using FitHub.Domain.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitHub.Infrastructure.Database.Configurations.Communication;

public sealed class NotificationPreferenceEntityConfiguration : IEntityTypeConfiguration<NotificationPreferences>
{
    public void Configure(EntityTypeBuilder<NotificationPreferences> b)
    {
        b.ToTable("NotificationPreferences");
        b.HasKey(x => x.NotificationPreferenceID);

        b.Property(x => x.MutedCategories).HasMaxLength(200);
        b.Property(x => x.MinPriority).IsRequired().HasMaxLength(20);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserID);

        b.HasIndex(x => x.UserID).IsUnique();
    }
}
