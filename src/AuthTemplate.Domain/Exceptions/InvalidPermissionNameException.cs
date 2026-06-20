namespace AuthTemplate.Domain.Exceptions;

public sealed class InvalidPermissionNameException : DomainException
{
    public InvalidPermissionNameException(string value)
        : base($"The value '{value}' is not a valid permission name. Expected the format 'Resource.Action'.")
    {
    }
}
