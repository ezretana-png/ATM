using ATM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATM.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Precisión para el dinero en SQLite (aunque SQLite guarda como TEXT/REAL, EF lo traduce a decimal)
        builder.Property(a => a.Balance)
            .HasColumnType("decimal(18,2)");

        // Concurrencia optimista (Evita que dos transacciones modifiquen el saldo a la vez)
        //builder.Property(a => a.RowVersion)
        //    .IsRowVersion();

        // Relación 1 a N con Transacciones
        builder.HasMany(a => a.Transactions)
            .WithOne()
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}