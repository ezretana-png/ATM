using ATM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATM.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.Type)
            .IsRequired()
            .HasConversion<string>(); // Guardamos el Enum como String ("Deposit", "Withdrawal")

        builder.Property(t => t.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.BalanceAfter)
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.OccurredAt)
            .IsRequired();
    }
}
