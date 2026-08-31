namespace AcmeOOProgrammimng.Shared.Domain.Model.ValueObjetcs;
/// <summary>
/// Represent a monetary value with an aount and a currency
/// </summary>
public readonly record struct Money
{
    /// <summary>
    /// The underlying amount of money. Must be non-negative
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public decimal Amount
    {
        get;

        init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }
/// <summary>
/// The currency of the monetary value
/// </summary>
/// <exception cref="ArgumentNullException">Thrown if the currency is not provided</exception>
    public Currency Currency
    {
        get;
        init
        {
            if (value == default)
                throw new ArgumentNullException("Currency must be", nameof(Currency));
            field = value;
        }
    }
}