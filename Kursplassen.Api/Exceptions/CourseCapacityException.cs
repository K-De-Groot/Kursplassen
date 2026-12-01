namespace Kursplassen.Api.Exceptions;

public class CourseCapacityException : Exception
{
    public CourseCapacityException(string message) : base(message)
    {
        
    }
}