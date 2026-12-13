using ATM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection.Emit;

namespace ATM.Infrastructure.Persistence;

public class AtmDbContext : DbContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    public AtmDbContext(DbContextOptions<AtmDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas las configuraciones (AccountConfiguration, TransactionConfiguration)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AtmDbContext).Assembly);

        // SEED DATA: Creamos 2 cuentas iniciales por defecto
        modelBuilder.Entity<Account>().HasData(
            new
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Cuenta de Ahorros",
                Balance = 1000.00m
            },
            new
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Cuenta Corriente",
                Balance = 500.00m
            }
        );
    }
}
