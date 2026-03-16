namespace TirePressure;

public class Alarm(ISensor sensor, double minValue, double maxValue)
{
    bool _alarmOn;
    private long _alarmCount;

    public Alarm(ISensor sensor, PressureBoundary range) : this(sensor, range.MinPressure, range.MaxPressure)
    {
    }


    public void Check()
    {
        var psiPressureValue = sensor.PopNextPressurePsiValue();
        if (psiPressureValue < minValue || maxValue < psiPressureValue)
        {
            _alarmOn = true;
            _alarmCount += 1;
        }
    }

    public bool AlarmOn => _alarmOn;
}