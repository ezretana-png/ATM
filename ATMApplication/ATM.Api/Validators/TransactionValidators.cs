using ATM.Application.DTOs;
using FluentValidation;

namespace ATM.Api.Validators;

public class DepositRequestValidator : AbstractValidator<DepositRequest>
{
    public DepositRequestValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto a depositar debe ser mayor a cero.");
    }
}

public class WithdrawRequestValidator : AbstractValidator<WithdrawRequest>
{
    public WithdrawRequestValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto a retirar debe ser mayor a cero.");
    }
}

public class TransferRequestValidator : AbstractValidator<TransferRequest>
{
    public TransferRequestValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto a transferir debe ser mayor a cero.");
        RuleFor(x => x.FromAccountId).NotEmpty().WithMessage("La cuenta de origen es requerida.");
        RuleFor(x => x.ToAccountId).NotEmpty().WithMessage("La cuenta de destino es requerida.");
        RuleFor(x => x).Must(x => x.FromAccountId != x.ToAccountId)
            .WithMessage("La cuenta de origen y destino no pueden ser la misma.");
    }
}
