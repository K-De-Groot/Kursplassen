using Kursplassen.Api.Exceptions;
using Kursplassen.Api.Validation;

namespace Kursplassen.Tests;

public class CourseRulesTests
{
    [Fact]
    public void ValidateCapacity_CapacityBelowActiveRegistrations_ThrowsException()
    {
        int activeRegistrations = 15;
        uint newCapacity = 10;

        Assert.Throws<CourseCapacityException>(() => 
            CourseRules.ValidateCapacity(activeRegistrations, newCapacity));
    }

    [Fact]
    public void ValidateOwnership_DifferentInstructor_ThrowsException()
    {
        Guid ownerUserId = Guid.NewGuid();
        Guid instructorUserId = Guid.NewGuid();
     
        Assert.Throws<CourseForbiddenException>(() => 
            CourseRules.ValidateOwnership(ownerUserId, instructorUserId));
    }
}