namespace TirePressure;

public class Alarm
{
    private static double LowPressureThreshold = 17;
    private static double HighPressureThreshold = 21;

    private ISensor _sensor;

    bool _alarmOn = false;
    private long _alarmCount = 0;

    public Alarm(ISensor sensor)
    {
        _sensor = sensor;
    }

    public Alarm(ISensor sensor, double minValue, double maxValue)
    {
        _sensor = sensor;
        LowPressureThreshold =  minValue;
        HighPressureThreshold = maxValue;
        
    }


    public void Check()
    {
        double psiPressureValue = _sensor.PopNextPressurePsiValue();
        if (psiPressureValue < LowPressureThreshold || HighPressureThreshold < psiPressureValue)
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