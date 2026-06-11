using FitHub.Domain.Entities.Admin;

namespace FitHub.Infrastructure.Database.Configurations.Admin;

public sealed class DynamicFormSubmissionEntityConfiguration : IEntityTypeConfiguration<DynamicFormSubmission>
{
    public void Configure(EntityTypeBuilder<DynamicFormSubmission> b)
    {
        b.ToTable("DynamicFormSubmissions");

        b.HasKey(x => x.Id);

        b.Property(x => x.FormKey)
            .IsRequired()
            .HasMaxLength(80);

        b.Property(x => x.PayloadJson)
            .IsRequired();

        b.Property(x => x.Summary)
            .IsRequired()
            .HasMaxLength(250);

        b.HasIndex(x => new { x.FormKey, x.CreatedAtUtc });

        b.HasOne(x => x.SubmittedByUser)
            .WithMany()
            .HasForeignKey(x => x.SubmittedByUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
