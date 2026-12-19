namespace TVETLicensing.Application.Exceptions;

/// <summary>Business-rule conflict (duplicate data, referenced record, expired license, ...). Mapped to HTTP 409.</summary>
public sealed class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
