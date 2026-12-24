using GeographicLib;

public static class DistanceCalculator
{
    public static double Calculate(SignalReading reading1, SignalReading reading2)
    {
        return Geodesic.WGS84.Inverse(reading1.Latitude, reading1.Longitude, reading2.Latitude, reading2.Longitude).Distance;
    }
}