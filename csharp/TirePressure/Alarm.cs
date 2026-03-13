namespace TirePressure;

public class Alarm
{
    private readonly double _lowPressureThreshold;
    private readonly double _highPressureThreshold;

    private readonly ISensor _sensor;

    bool _alarmOn = false;
    private long _alarmCount = 0;
    
    public Alarm(ISensor sensor, double minValue, double maxValue)
    {
        _sensor = sensor;
        _lowPressureThreshold =  minValue;
        _highPressureThreshold = maxValue;
        
    }


    public void Check()
    {
        var psiPressureValue = _sensor.PopNextPressurePsiValue();
        if (psiPressureValue < _lowPressureThreshold || _highPressureThreshold < psiPressureValue)
        {
            _alarmOn = true;
            _alarmCount += 1;
        }
    }

    public bool AlarmOn
    {
        get { return _alarmOn; }
    }
}