namespace CommonSignalFinder.Tests;

public class DistanceCalculatorTests
{
    [Fact]
    public void Calculate_SameCoordinates_ReturnsZero()
    {
        // Arrange
        var point = new SignalReading { Id = 1, Latitude = 51.556589, Longitude = -114.395684 };

        // Act
        double distance = DistanceCalculator.Calculate(point, point);

        // Assert
        Assert.Equal(0, distance);
    }

    [Fact]
    public void Calculate_KnownSamplePair_ReturnsExpectedDistance()
    {
        // Arrange (from SampleData1 ID 56 and SampleData2 ID 46)
        var csvPoint = new SignalReading { Id = 56, Latitude = 51.5565891273184, Longitude = -114.39568421797782 };
        var jsonPoint = new SignalReading { Id = 46, Latitude = 51.55658416939388, Longitude = -114.3950877437552 };

        // Act
        double distance = DistanceCalculator.Calculate(csvPoint, jsonPoint);

        // Assert (allow ~1 m tolerance)
        Assert.InRange(distance, 40.5, 42.0);
    }
}
