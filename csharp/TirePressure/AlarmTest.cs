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
        _sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(2d);

        var alarm = new Alarm(_sensorMock.Object, new PressureBoundary(2d, 4d));
        alarm.Check();
        
        Assert.False(alarm.AlarmOn);
        _sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);

    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooLow()
    {
        _sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(16d);
        var pressureBoundaries = new PressureBoundary(17d, 19d);
        var alarm = new Alarm(_sensorMock.Object, pressureBoundaries);
        alarm.Check();
        
        Assert.True(alarm.AlarmOn);
        _sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);

    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooHigh()
    {
        _sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(22d);

        var alarm = new Alarm(_sensorMock.Object, new PressureBoundary(17d, 21d));
        alarm.Check();
        
        Assert.True(alarm.AlarmOn);
        _sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }
}