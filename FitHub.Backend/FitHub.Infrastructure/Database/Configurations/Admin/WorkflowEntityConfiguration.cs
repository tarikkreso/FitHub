using FitHub.Domain.Entities.Admin;

namespace FitHub.Infrastructure.Database.Configurations.Admin;

public sealed class WorkflowEntityConfiguration : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> b)
    {
        b.ToTable("Workflows");

        b.HasKey(x => x.Id);

        b.Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(80);

        b.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(120);

        b.Property(x => x.Subtitle)
            .IsRequired()
            .HasMaxLength(180);

        b.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(1000);

        b.Property(x => x.Icon)
            .IsRequired()
            .HasMaxLength(60);

        b.Property(x => x.TriggerKey)
            .HasMaxLength(80);

        b.HasIndex(x => x.Key).IsUnique();
    }
}
