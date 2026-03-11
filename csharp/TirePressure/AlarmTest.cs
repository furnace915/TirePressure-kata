using Moq;
using Xunit;
using Xunit.Sdk;

namespace TirePressure
{
    public class AlarmTest
    {
        private ISensor _sensor;
        [Fact]
        public void AlarmIsOffByDefault()
        {
            Alarm alarm = new Alarm(_sensor);
            Assert.False(alarm.AlarmOn);
        }

        [Fact]
        public void AlarmTriggeredWhenPressureTooLow()
        {
            var sensorMock = new Mock<ISensor>();
            
            sensorMock.Setup(s => s.PopNextPressurePsiValue())
                .Returns(16d);
            
            Alarm alarm = new Alarm(sensorMock.Object);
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
            
            Alarm alarm = new Alarm(sensorMock.Object);
            alarm.Check();
            Assert.True(alarm.AlarmOn);
            sensorMock.Verify(s => s.PopNextPressurePsiValue(), Times.Once);
        }
        

        [Fact]
        public void AlarmOnWhenPressureTooLow()
        {
            var alarm = new AlarmTestDouble(16d);
            alarm.Check();
            Assert.True(alarm.AlarmOn);
        }
        
        [Fact]
        public void AlarmOnWhenPressureTooHigh()
        {
            var alarm = new AlarmTestDouble(22d);
            alarm.Check();
            Assert.True(alarm.AlarmOn);
        }
        
        private class AlarmTestDouble : Alarm
        {
            
            private readonly double samplePressure;

            public AlarmTestDouble(double samplePressure):base(new Sensor())
            {
                this.samplePressure = samplePressure;
            }

            protected override double PopNextPressurePsiValue()
            {
                return samplePressure;
            }
        }

    }
}