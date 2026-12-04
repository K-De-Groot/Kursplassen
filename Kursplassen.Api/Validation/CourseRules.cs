namespace Kursplassen.Api.Validation;
using Kursplassen.Api.Exceptions;

public static class CourseRules
{
    public static void ValidateCapacity(int activeRegistrations, uint newCapacity)
    {
        if (activeRegistrations > newCapacity)
        {
            throw new CourseCapacityException(
                "Invalid capacity. Capacity cannot be less than number of active participants.");
        }
    }

    public static void ValidateOwnership(Guid ownerUserId, Guid instructorUserId)
    {
        if (ownerUserId != instructorUserId)
        {
            throw new CourseForbiddenException("Only the instructor who owns the course can modify it.");
        }
    }
}