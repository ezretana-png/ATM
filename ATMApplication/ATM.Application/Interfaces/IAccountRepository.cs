using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ATM.Domain.Entities;

namespace ATM.Application.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
