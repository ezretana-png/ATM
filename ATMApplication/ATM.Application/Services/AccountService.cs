using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ATM.Application.DTOs;
using ATM.Application.Exceptions;
using ATM.Application.Interfaces;
using ATM.Domain.ValueObjects;

namespace ATM.Application.Services;

public class AccountService
{
    private readonly IAccountRepository _accountRepository;

    public AccountService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    // 1. Obtener todas las cuentas
    public async Task<IEnumerable<AccountDto>> GetAllAccountsAsync(CancellationToken cancellationToken = default)
    {
        var accounts = await _accountRepository.GetAllAsync(cancellationToken);

        return accounts.Select(a => new AccountDto(a.Id, a.Name, a.Balance));
    }

    // 2. Obtener historial de transacciones de una cuenta
    public async Task<IEnumerable<TransactionDto>> GetTransactionsAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        var account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
            throw new NotFoundException($"La cuenta con ID {accountId} no existe.");

        return account.Transactions
            .OrderByDescending(t => t.OccurredAt)
            .Select(t => new TransactionDto(t.Id, t.Type.ToString(), t.Amount, t.BalanceAfter, t.OccurredAt));
    }

    // 3. Depositar
    public async Task DepositAsync(Guid accountId, decimal amount, CancellationToken cancellationToken = default)
    {
        var account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
            throw new NotFoundException($"La cuenta con ID {accountId} no existe.");

        var money = Money.Create(amount);
        account.Deposit(money); // Regla de dominio

        await _accountRepository.SaveChangesAsync(cancellationToken);
    }

    // 4. Retirar
    public async Task WithdrawAsync(Guid accountId, decimal amount, CancellationToken cancellationToken = default)
    {
        var account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
            throw new NotFoundException($"La cuenta con ID {accountId} no existe.");

        var money = Money.Create(amount);
        account.Withdraw(money); // Regla de dominio

        await _accountRepository.SaveChangesAsync(cancellationToken);
    }

    // 5. Transferir (La operación más crítica)
    public async Task TransferAsync(Guid fromAccountId, Guid toAccountId, decimal amount, CancellationToken cancellationToken = default)
    {
        if (fromAccountId == toAccountId)
            throw new InvalidOperationException("No puedes transferir dinero a la misma cuenta.");

        var fromAccount = await _accountRepository.GetByIdAsync(fromAccountId, cancellationToken);
        var toAccount = await _accountRepository.GetByIdAsync(toAccountId, cancellationToken);

        if (fromAccount == null || toAccount == null)
            throw new NotFoundException("Una o ambas cuentas no existen.");

        var money = Money.Create(amount);

        // Generamos un ID de grupo para unir ambas transacciones en el historial
        var transactionGroupId = Guid.NewGuid();

        // Ejecutamos las reglas de negocio
        fromAccount.TransferOut(money, transactionGroupId);
        toAccount.TransferIn(money, transactionGroupId);

        // Al guardar los cambios, EF Core (Infraestructura) se encargará de que esto sea atómico (Todo o nada)
        await _accountRepository.SaveChangesAsync(cancellationToken);
    }
}