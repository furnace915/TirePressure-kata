
using Xunit;

namespace TirePressure;

public class PressureBoundaryTest
{

    [Fact]
    public void PressureReadingIsWithinTolerance()
    {
        var pressureBoundary =  new PressureBoundary(0.8, 1.0);
        bool actual = pressureBoundary.IsWithinTolerance(0.9);
        Assert.True(actual);
    }
    
    [Fact]
    public void PressureReadingIsTooLow()
    {
        var pressureBoundary =  new PressureBoundary(0.8, 1.0);
        bool actual = pressureBoundary.IsWithinTolerance(0.7);
        Assert.False(actual);
    }
    
    [Fact]
    public void PressureReadingIsTooHigh()
    {
        var pressureBoundary =  new PressureBoundary(8d, 10d);
        var actual = pressureBoundary.IsWithinTolerance(11d);
        Assert.False(actual);
    }
    
    [Fact]
    public void PressureReadingWithinToleranceForMaxBoundaryCondition()
    {
        var pressureBoundary =  new PressureBoundary(8d, 10d);
        var actual = pressureBoundary.IsWithinTolerance(10d);
        Assert.True(actual);
    }
    
    [Fact]
    public void PressureReadingWithinToleranceForMinBoundaryCondition()
    {
        var pressureBoundary =  new PressureBoundary(8d, 10d);
        var actual = pressureBoundary.IsWithinTolerance(8d);
        Assert.True(actual);
    }
    

}