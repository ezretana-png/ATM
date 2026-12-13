using System;

namespace ATM.Application.DTOs;

public record TransactionDto(
    Guid Id,
    string Type,
    decimal Amount,
    decimal BalanceAfter,
    DateTimeOffset OccurredAt
);