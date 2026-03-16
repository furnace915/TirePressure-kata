using System;
using Moq;
using Xunit;

namespace TirePressure;

public class AlarmTest
{

    [Fact]
    public void AlarmIsOffByDefault()
    {
        var sensor = new Sensor();
        var alarm = new Alarm(sensor, 2d, 4d);
        Assert.False(alarm.AlarmOn);
    }
    
    [Fact]
    public void AlarmIsOffByDefaultWithDefinedPressureBoundaries()
    {
        var sensor = new Sensor();
        var alarm = new Alarm(sensor, new PressureBoundary(2d, 4d));
        Assert.False(alarm.AlarmOn);
    }
    
    [Fact]
    public void AlarmIsOffWhenPressureReadingWithinBoundaries()
    {
        var sensorMock = new Mock<ISensor>();

        sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(3d);
        var pressureBoundaries = new PressureBoundary(2d, 4d);
        var alarm = new Alarm(sensorMock.Object, pressureBoundaries);
        alarm.Check();
        Assert.False(alarm.AlarmOn);
    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooLow()
    {
        var sensorMock = new Mock<ISensor>();

        sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(16d);
        var pressureBoundaries = new PressureBoundary(17d, 21d);
        var alarm = new Alarm(sensorMock.Object, pressureBoundaries);
        alarm.Check();
        Assert.True(alarm.AlarmOn);
    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureTooLow()
    {
        var sensorMock = new Mock<ISensor>();

        sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(16d);

        var alarm = new Alarm(sensorMock.Object, 17d, 21d);
        alarm.Check();
        Assert.True(alarm.AlarmOn);
        sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }

    [Fact]
    public void AlarmTriggeredWhenPressureTooHigh()
    {
        var sensorMock = new Mock<ISensor>();

        sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(22d);

        var alarm = new Alarm(sensorMock.Object, 17d, 21d);
        alarm.Check();
        Assert.True(alarm.AlarmOn);
        sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooHigh()
    {
        var sensorMock = new Mock<ISensor>();

        sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(22d);

        var alarm = new Alarm(sensorMock.Object, new PressureBoundary(17d, 21d));
        alarm.Check();
        Assert.True(alarm.AlarmOn);
        sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }
}