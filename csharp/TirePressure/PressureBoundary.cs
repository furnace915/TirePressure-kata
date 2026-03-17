namespace TirePressure;

public class PressureBoundary(double minPressure, double maxPressure)
{
    public double MinPressure { get; set; } = minPressure;
    public double MaxPressure { get; set; } = maxPressure;

    public bool IsWithinTolerance(double pressureReading)
    {
        return pressureReading >= MinPressure && pressureReading <= MaxPressure;
    }
}