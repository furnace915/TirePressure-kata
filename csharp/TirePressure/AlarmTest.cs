using System;
using Moq;
using Xunit;

namespace TirePressure;

public class AlarmTest
{
    private ISensor _sensor;

    [Fact]
    public void AlarmIsOffByDefault()
    {
        Alarm alarm = new Alarm(_sensor, 2d, 4d);
        Assert.False(alarm.AlarmOn);
    }

    [Fact]
    public void AlarmTriggeredWhenPressureTooLow()
    {
        var sensorMock = new Mock<ISensor>();

        sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(16d);

        Alarm alarm = new Alarm(sensorMock.Object, 17d, 21d);
        alarm.Check();
        Assert.True(alarm.AlarmOn);
        sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }
    
    [Fact]
    public void AlarmTriggeredWhenCustomPressureTooLow()
    {
        var sensorMock = new Mock<ISensor>();

        sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(24d);

        Alarm alarm = new Alarm(sensorMock.Object, 25d, 27d);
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

        Alarm alarm = new Alarm(sensorMock.Object, 17d, 21d);
        alarm.Check();
        Assert.True(alarm.AlarmOn);
        sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }
}