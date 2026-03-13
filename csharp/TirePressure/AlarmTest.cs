using System;
using Moq;
using Xunit;

namespace TirePressure;

public class AlarmTest
{

    [Fact]
    public void AlarmIsOffByDefault()
    {
        ISensor sensor = new Sensor();
        Alarm alarm = new Alarm(sensor, 2d, 4d);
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