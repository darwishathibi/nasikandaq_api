using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NasiKandaq.Domain.Entities;

namespace NasiKandaq.Domain.EntityConfigurations;

public class BlacklistedTokenConfiguration : IEntityTypeConfiguration<BlacklistedToken>
{
    public void Configure(EntityTypeBuilder<BlacklistedToken> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.Token);
        builder.HasIndex(e => e.ExpiresAt);
        builder.Property(e => e.Token)
            .IsRequired();
    }
}