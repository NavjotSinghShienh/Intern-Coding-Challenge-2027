using System.Text.Json;
public class JSONSignalParser : ISignalParser
{
    public List<SignalReading> Parse(string filePath)
    {
        var readings = new List<SignalReading>();
        using(var file = File.OpenRead(filePath))
        {
            readings = JsonSerializer.Deserialize<List<SignalReading>>(file, options: new JsonSerializerOptions(){ PropertyNameCaseInsensitive = true}) ?? new List<SignalReading>();
        }
        return readings.Where(x=>x.Latitude >= -90.00 && x.Latitude <= 90.00 && x.Longitude >= -180.00 && x.Longitude <= 180.00).ToList();
    }
}