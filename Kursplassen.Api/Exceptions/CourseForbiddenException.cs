namespace Kursplassen.Api.Exceptions;

public class CourseForbiddenException : Exception
{
    public CourseForbiddenException(string message) : base(message)
    {
        
    }
}