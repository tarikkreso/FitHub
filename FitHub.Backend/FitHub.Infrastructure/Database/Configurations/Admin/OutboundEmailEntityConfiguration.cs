using FitHub.Domain.Entities.Admin;

namespace FitHub.Infrastructure.Database.Configurations.Admin;

public sealed class OutboundEmailEntityConfiguration : IEntityTypeConfiguration<OutboundEmail>
{
    public void Configure(EntityTypeBuilder<OutboundEmail> b)
    {
        b.ToTable("OutboundEmails");

        b.HasKey(x => x.Id);

        b.Property(x => x.ToAddress)
            .IsRequired()
            .HasMaxLength(320);

        b.Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(250);

        b.Property(x => x.Body)
            .IsRequired();

        b.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(20);

        b.Property(x => x.LastError)
            .HasMaxLength(1000);

        // The queue worker reads pending rows oldest-first.
        b.HasIndex(x => new { x.Status, x.CreatedAtUtc });
    }
}
