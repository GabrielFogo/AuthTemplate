namespace AuthTemplate.Domain.Exceptions;

public sealed class InvalidEmailException : DomainException
{
    public InvalidEmailException(string value)
        : base($"The value '{value}' is not a valid email address.")
    {
    }
}
