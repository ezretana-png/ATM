namespace ATM.Domain.ValueObjects;

public record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    // Constructor privado para forzar el uso de Create
    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Create(decimal amount, string currency = "USD")
    {
        if (amount < 0)
            throw new ArgumentException("El monto no puede ser negativo");

        // Redondeo bancario a 2 decimales
        var roundedAmount = Math.Round(amount, 2, MidpointRounding.ToEven);
        return new Money(roundedAmount, currency);
    }

    // Operadores para manejar matemáticas de dinero fácilmente
    public static Money operator +(Money a, Money b) => Create(a.Amount + b.Amount, a.Currency);
    public static Money operator -(Money a, Money b) => Create(a.Amount - b.Amount, a.Currency);

    public static bool operator >(Money a, Money b) => a.Amount > b.Amount;
    public static bool operator <(Money a, Money b) => a.Amount < b.Amount;
    public static bool operator >=(Money a, Money b) => a.Amount >= b.Amount;
    public static bool operator <=(Money a, Money b) => a.Amount <= b.Amount;
}