using FitHub.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitHub.Infrastructure.Database.Configurations.Identity;

public sealed class UserTokenEntityConfiguration : IEntityTypeConfiguration<UserTokens>
{
    public void Configure(EntityTypeBuilder<UserTokens> b)
    {
        b.ToTable("UserTokens");
        b.HasKey(x => x.UserTokenID);

        b.Property(x => x.Email).IsRequired().HasMaxLength(200);
        b.Property(x => x.Purpose).IsRequired().HasMaxLength(30);
        b.Property(x => x.TokenHash).IsRequired().HasMaxLength(100);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserID);

        b.HasIndex(x => x.TokenHash);
    }
}
