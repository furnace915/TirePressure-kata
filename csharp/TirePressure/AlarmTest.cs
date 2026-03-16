using System;
using Moq;
using Xunit;

namespace TirePressure;

public class AlarmTest
{
    private readonly Mock<ISensor> _sensorMock;
    
    public AlarmTest()
    {
        _sensorMock = new Mock<ISensor>();
    }
    
    [Fact]
    public void AlarmIsOffByDefault()
    {
        var sensor = new Sensor();
        var alarm = new Alarm(sensor, new PressureBoundary(2d, 4d));
        Assert.False(alarm.AlarmOn);
    }
    
    [Fact]
    public void AlarmIsOffWhenPressureReadingWithinBoundaries()
    {
        MockPopNextPressurePsiValueFromSensor(3d);

        var alarm = new Alarm(_sensorMock.Object, new PressureBoundary(2d, 4d));
        alarm.Check();
        
        Assert.False(alarm.AlarmOn);
        _sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);

    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooLow()
    {
       MockPopNextPressurePsiValueFromSensor(16d);
        var pressureBoundaries = new PressureBoundary(17d, 19d);
        var alarm = new Alarm(_sensorMock.Object, pressureBoundaries);
        alarm.Check();
        
        Assert.True(alarm.AlarmOn);
        _sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);

    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooHigh()
    {
       MockPopNextPressurePsiValueFromSensor(22d);

        var alarm = new Alarm(_sensorMock.Object, new PressureBoundary(17d, 21d));
        alarm.Check();
        
        Assert.True(alarm.AlarmOn);
        _sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }
    
    private void MockPopNextPressurePsiValueFromSensor(double mockedReturnValue)
    {
        _sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(mockedReturnValue);
    }
}