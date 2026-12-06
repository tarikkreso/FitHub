using FitHub.Domain.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitHub.Infrastructure.Database.Configurations.Communication;

public sealed class UserNotificationEntityConfiguration : IEntityTypeConfiguration<UserNotifications>
{
    public void Configure(EntityTypeBuilder<UserNotifications> b)
    {
        b.ToTable("UserNotifications");
        b.HasKey(x => x.UserNotificationID);

        b.HasOne(x => x.Notification)
            .WithMany(x => x.Recipients)
            .HasForeignKey(x => x.NotificationID);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserID);

        b.HasIndex(x => new { x.UserID, x.IsRead });
    }
}
