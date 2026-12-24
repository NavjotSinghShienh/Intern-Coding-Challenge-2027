using System.Text.Json;

namespace CommonSignalFinder.Tests;

public class SignalCorrelatorTests
{
    [Fact]
    public void Find_SampleFiles_MatchesExpectedOutput()
    {
        // Arrange
        string samplesDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Samples");
        string csvPath = Path.Combine(samplesDir, "SampleData1.csv");
        string jsonPath = Path.Combine(samplesDir, "SampleData2.json");
        string expectedPath = Path.Combine(samplesDir, "SampleOutput.json");

        // Act
        string actualJson = SignalCorrelator.Find(csvPath, jsonPath);

        // Assert
        var actual = JsonSerializer.Deserialize<Dictionary<string, int>>(actualJson);
        var expected = JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(expectedPath));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Find_MultipleCandidatesWithin200Meters_PicksClosestMatchIncludingIdZero()
    {
        // Arrange
        string csvFile = Path.GetTempFileName();
        string jsonFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(csvFile, """
                id,latitude,longitude
                1,51.5500,-114.3900
                """);

            // ID 0 is closer (~33 m) than ID 2 (~111 m)
            File.WriteAllText(jsonFile, """
                [
                  { "id": 2, "latitude": 51.5510, "longitude": -114.3900 },
                  { "id": 0, "latitude": 51.5503, "longitude": -114.3900 }
                ]
                """);

            // Act
            string actualJson = SignalCorrelator.Find(csvFile, jsonFile);
            var actual = JsonSerializer.Deserialize<Dictionary<string, int>>(actualJson);

            // Assert
            Assert.NotNull(actual);
            Assert.Single(actual);
            Assert.Equal(0, actual["1"]);
        }
        finally
        {
            File.Delete(csvFile);
            File.Delete(jsonFile);
        }
    }

    [Fact]
    public void Find_NoCandidatesWithin200Meters_ReturnsEmptyObject()
    {
        // Arrange
        string csvFile = Path.GetTempFileName();
        string jsonFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(csvFile, """
                id,latitude,longitude
                1,51.5500,-114.3900
                """);

            File.WriteAllText(jsonFile, """
                [
                  { "id": 99, "latitude": 51.5600, "longitude": -114.3900 }
                ]
                """);

            // Act
            string actualJson = SignalCorrelator.Find(csvFile, jsonFile);
            var actual = JsonSerializer.Deserialize<Dictionary<string, int>>(actualJson);

            // Assert
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }
        finally
        {
            File.Delete(csvFile);
            File.Delete(jsonFile);
        }
    }
}
