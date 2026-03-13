namespace TirePressure;

public class Alarm(ISensor sensor, double minValue, double maxValue)
{
    bool _alarmOn;
    private long _alarmCount;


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