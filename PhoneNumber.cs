namespace EmailSendings;

public record PhoneNumber
{
    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone is required");

        Value = value.Trim();
    }

    public override string ToString() => Value;
}