using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace TirePressure
{
    public class AlarmTest
    {
        [Fact]
        public void AlarmIsOffByDefault()
        {
            Alarm alarm = new Alarm();
            Assert.False(alarm.AlarmOn);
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
        
        private class AlarmTestDouble(double samplePressure) : Alarm
        {
            
            private readonly double samplePressure = samplePressure;

            protected override double PopNextPressurePsiValue()
            {
                return samplePressure;
            }
        }

    }
}