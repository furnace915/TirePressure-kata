namespace TirePressure;

public class Alarm(ISensor sensor, PressureBoundary range)
{
    bool _alarmOn;
    private long _alarmCount;

    public void Check()
    {
        var psiPressureValue = sensor.PopNextPressurePsiValue();
        
        if (range.IsWithinTolerance(psiPressureValue)) return;
        
        _alarmOn = true;
        _alarmCount += 1;
    }
    
    public bool AlarmOn => _alarmOn;
    public long AlarmCount => _alarmCount;
}