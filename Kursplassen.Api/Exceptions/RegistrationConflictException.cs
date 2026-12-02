namespace Kursplassen.Api.Exceptions;

public class RegistrationConflictException : Exception
{
    public RegistrationConflictException(string message) : base(message)
    {
        
    }
}