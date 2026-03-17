namespace TirePressure;

public class Alarm(ISensor sensor, PressureBoundary range)
{
    bool _alarmOn;
    private long _alarmCount;

    public void Check()
    {
        var psiPressureValue = sensor.PopNextPressurePsiValue();
        if (PressureIsOutsideTolerance(psiPressureValue))
        {
            _alarmOn = true;
            _alarmCount += 1;
        }
    }
    
    public bool AlarmOn => _alarmOn;
    
    private bool PressureIsOutsideTolerance(double psiPressureValue)
    {
        return psiPressureValue < range.MinPressure || range.MaxPressure< psiPressureValue;
    }
}