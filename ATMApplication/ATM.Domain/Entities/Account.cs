using System;
using System.Collections.Generic;
using ATM.Domain.Exceptions;
using ATM.Domain.ValueObjects;

namespace ATM.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Balance { get; private set; }

    // Concurrencia optimista para EF Core
    //public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    // Constructor vacío requerido por Entity Framework Core
    private Account() { }

    public Account(Guid id, string name, decimal initialBalance = 0)
    {
        Id = id;
        Name = name;
        Balance = initialBalance;
    }

    public void Deposit(Money amount)
    {
        if (amount.Amount <= 0)
            throw new InvalidTransactionException("El monto del depósito debe ser mayor a cero.");

        Balance += amount.Amount;

        _transactions.Add(new Transaction(
            Id,
            TransactionType.Deposit,
            amount.Amount,
            Balance));
    }

    public void Withdraw(Money amount, Guid? transactionGroupId = null)
    {
        if (amount.Amount <= 0)
            throw new InvalidTransactionException("El monto del retiro debe ser mayor a cero.");

        if (Balance < amount.Amount)
            throw new InsufficientFundsException();

        Balance -= amount.Amount;

        _transactions.Add(new Transaction(
            Id,
            TransactionType.Withdrawal,
            amount.Amount,
            Balance,
            transactionGroupId));
    }

    public void TransferOut(Money amount, Guid transactionGroupId)
    {
        if (amount.Amount <= 0)
            throw new InvalidTransactionException("El monto de la transferencia debe ser mayor a cero.");

        if (Balance < amount.Amount)
            throw new InsufficientFundsException();

        Balance -= amount.Amount;

        _transactions.Add(new Transaction(
            Id,
            TransactionType.TransferOut,
            amount.Amount,
            Balance,
            transactionGroupId));
    }

    public void TransferIn(Money amount, Guid transactionGroupId)
    {
        if (amount.Amount <= 0)
            throw new InvalidTransactionException("El monto de la transferencia debe ser mayor a cero.");

        Balance += amount.Amount;

        _transactions.Add(new Transaction(
            Id,
            TransactionType.TransferIn,
            amount.Amount,
            Balance,
            transactionGroupId));
    }
}
