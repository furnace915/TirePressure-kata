using Moq;
using Xunit;

namespace TirePressure;

public class AlarmTest
{
    private readonly Mock<ISensor> _sensorMock;
    private readonly PressureBoundary _pressureBoundary;
    private readonly Alarm _alarm;

    public AlarmTest()
    {
        _sensorMock = new Mock<ISensor>();
        _pressureBoundary = new PressureBoundary(2d, 4d);
        _alarm = new Alarm(_sensorMock.Object, _pressureBoundary);
    }
    
    [Fact]
    public void AlarmIsOffByDefault()
    {
        var alarm = new Alarm(new Sensor(), _pressureBoundary);
        Assert.False(alarm.AlarmOn);
    }
    
    [Fact]
    public void AlarmCountZeroByDefault()
    {
        var alarm = new Alarm(new Sensor(), _pressureBoundary);
        Assert.Equal(0, alarm.AlarmCount);
    }
    
    [Fact]
    public void AlarmIsOffWhenPressureReadingWithinBoundaries()
    {
        MockPopNextPressurePsiValueFromSensor(3d);

        _alarm.Check();
        
        Assert.False(_alarm.AlarmOn);
        VerifySensorCalledOnce();

    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooLow()
    {
        MockPopNextPressurePsiValueFromSensor(1d);
        
        _alarm.Check();
        
        Assert.True(_alarm.AlarmOn);
        VerifySensorCalledOnce();

    }
    
    [Fact]
    public void AlarmTriggeredWhenPressureReadingTooHigh()
    { 
        MockPopNextPressurePsiValueFromSensor(5d);
       
        _alarm.Check();
        
        Assert.True(_alarm.AlarmOn);
        VerifySensorCalledOnce();
    }
    
    [Fact]
    public void AlarmCountIs1WhenPressureReadingTooHigh()
    { 
        MockPopNextPressurePsiValueFromSensor(5d);
       
        _alarm.Check();
        
        Assert.Equal(1,_alarm.AlarmCount);

    }
    
    private void MockPopNextPressurePsiValueFromSensor(double mockedReturnValue)
    {
        _sensorMock.Setup(s => s.PopNextPressurePsiValue())
            .Returns(mockedReturnValue);
    }
    
    private void VerifySensorCalledOnce()
    {
        _sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
    }
}