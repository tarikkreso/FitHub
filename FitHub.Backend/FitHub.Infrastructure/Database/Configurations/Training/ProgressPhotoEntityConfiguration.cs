using FitHub.Domain.Entities.Training;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitHub.Infrastructure.Database.Configurations.Training;

public sealed class ProgressPhotoEntityConfiguration : IEntityTypeConfiguration<ProgressPhotos>
{
    public void Configure(EntityTypeBuilder<ProgressPhotos> b)
    {
        b.ToTable("ProgressPhotos");
        b.HasKey(x => x.ProgressPhotoID);

        b.Property(x => x.StorageKey).IsRequired().HasMaxLength(100);
        b.Property(x => x.Pose).IsRequired().HasMaxLength(20);
        b.Property(x => x.Note).HasMaxLength(500);
        b.Property(x => x.WeightKg).HasPrecision(5, 1);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserID);

        b.HasIndex(x => new { x.UserID, x.TakenAt });
    }
}
