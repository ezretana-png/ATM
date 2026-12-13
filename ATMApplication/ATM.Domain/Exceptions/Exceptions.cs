using System;

namespace ATM.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}