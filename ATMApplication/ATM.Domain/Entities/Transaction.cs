using System;

namespace ATM.Domain.Entities;

public enum TransactionType
{
    Deposit,
    Withdrawal,
    TransferIn,
    TransferOut
}

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    // Para agrupar transferencias (ej: si transfieres de A a B, ambas comparten este ID)
    public Guid? TransactionGroupId { get; private set; }

    // Constructor vacío requerido por Entity Framework Core
    private Transaction() { }

    public Transaction(Guid accountId, TransactionType type, decimal amount, decimal balanceAfter, Guid? transactionGroupId = null)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        OccurredAt = DateTimeOffset.UtcNow;
        TransactionGroupId = transactionGroupId;
    }
}