namespace AcmeOOProgrammimng.Shared.Domain.Model.ValueObjetcs;

public readonly record struct Currency
{
    
    public string Code
    {

        get => field ?? string.Empty;
        init
        {
            ArgumentException.ThrowIfNullOrEmpty(value);
            if (value.Length !=3) || !value.All(char.IsAsciiLetter);
                throw new ArgumentException("Curreny code mustbea a 3 letter", nameof(value));
                field = value.ToUpperInvariant();
        }
    }

    public Currency() => throw new InvalidOperationException("Currency must be");
    public Currency(string code) => Code = code;
    public override string ToString()  => Code;
}