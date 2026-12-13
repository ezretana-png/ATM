using System;
using System.Collections.Generic;
using System.Text;

namespace ATM.Domain.Exceptions
{
    public class InvalidTransactionException : DomainException
    {
        public InvalidTransactionException(string message) : base(message) { }
    }
}
