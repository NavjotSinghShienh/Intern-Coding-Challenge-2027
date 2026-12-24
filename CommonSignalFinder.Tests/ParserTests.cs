using System.Text.Json;

namespace CommonSignalFinder.Tests;

public class ParserTests
{
    [Fact]
    public void CsvParser_ValidAndInvalidRows_ReturnsOnlyValidReadings()
    {
        // Arrange
        string tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tempFile, """
                id,latitude,longitude
                1,51.55,-114.39
                2,95.00,-114.39
                3,51.55,185.00
                4,-95.00,10.00
                5,51.55,-185.00
                bad,line

                6,10.0,20.0
                """);

            // Act
            var readings = new CSVSignalParser().Parse(tempFile);

            // Assert
            Assert.Equal(2, readings.Count);
            Assert.Equal([1, 6], readings.Select(r => r.Id));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void JsonParser_OutOfRangeCoordinates_ReturnsOnlyValidReadings()
    {
        // Arrange
        string tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tempFile, """
                [
                  { "id": 1, "latitude": 51.55, "longitude": -114.39 },
                  { "id": 2, "latitude": 95.00, "longitude": -114.39 },
                  { "id": 3, "latitude": 51.55, "longitude": 185.00 },
                  { "id": 4, "latitude": -95.00, "longitude": 10.00 },
                  { "id": 5, "latitude": 51.55, "longitude": -185.00 },
                  { "id": 6, "latitude": 10.0, "longitude": 20.0 }
                ]
                """);

            // Act
            var readings = new JSONSignalParser().Parse(tempFile);

            // Assert
            Assert.Equal(2, readings.Count);
            Assert.Equal([1, 6], readings.Select(r => r.Id));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Theory]
    [InlineData("""[ { "id": 1 } ]""")]
    [InlineData("""[ { "id": 1, "latitude": "bad", "longitude": -114.39 } ]""")]
    public void JsonParser_MissingFieldsOrWrongType_ThrowsJsonException(string invalidJson)
    {
        // Arrange
        string tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tempFile, invalidJson);
            var parser = new JSONSignalParser();

            // Act and Assert
            Assert.Throws<JsonException>(() => parser.Parse(tempFile));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}
