using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentEngine.Domain.Entities;

namespace PaymentEngine.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .IsRequired();

        builder.Property(a => a.ClientId)
            .IsRequired();

        builder.Property(a => a.AvailableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.ReservedBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.CreditLimit)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .IsRequired();

        builder.Property(a => a.RowVersion)
            .IsRowVersion()
            .IsRequired();

        builder.HasOne(a => a.Client)
            .WithMany(c => c.Accounts)
            .HasForeignKey(a => a.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Transactions)
            .WithOne(t => t.Account)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.ClientId);
    }
}

