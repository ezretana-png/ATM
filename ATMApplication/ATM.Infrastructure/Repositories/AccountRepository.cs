using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ATM.Application.Interfaces;
using ATM.Domain.Entities;
using ATM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ATM.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AtmDbContext _context;

    public AccountRepository(AtmDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Incluimos las transacciones para que estén disponibles en el Dominio
        return await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Accounts
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Aquí EF Core intercepta los cambios. 
        // Si hay un conflicto de RowVersion, lanzará DbUpdateConcurrencyException.
        foreach (var entry in _context.ChangeTracker.Entries())
        {
            Console.WriteLine($"Entidad: {entry.Entity.GetType().Name}, Estado: {entry.State}, Id: {entry.Property("Id")?.CurrentValue}");
        }
        await _context.SaveChangesAsync(cancellationToken);
    }
}
