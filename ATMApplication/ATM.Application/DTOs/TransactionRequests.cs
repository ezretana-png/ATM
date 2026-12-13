using System;

namespace ATM.Application.DTOs;

public record DepositRequest(decimal Amount);

public record WithdrawRequest(decimal Amount);

public record TransferRequest(Guid FromAccountId, Guid ToAccountId, decimal Amount);