using System;
using System.Collections.Generic;
using System.Text;

namespace ATM.Domain.Exceptions;

public class InsufficientFundsException : DomainException
{
    public InsufficientFundsException() : base("Saldo insuficiente para realizar la operación.") { }
}