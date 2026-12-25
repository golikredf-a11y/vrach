using System.ComponentModel.DataAnnotations;

namespace EmailSendings;

public record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email is required");

        if (!new EmailAddressAttribute().IsValid(value))
            throw new ArgumentException("Invalid email");

        Value = value.Trim();
    }

    public override string ToString() => Value;
}