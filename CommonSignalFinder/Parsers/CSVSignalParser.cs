using System.Globalization;

public class CSVSignalParser : ISignalParser
{
    public List<SignalReading> Parse(string filePath)
    {
        var readings = new List<SignalReading>();

        using(var file = new StreamReader(filePath))
        {
            file.ReadLine();

            string? line;
            while ((line = file.ReadLine()) != null)
            {
                if(string.IsNullOrWhiteSpace(line))
                    continue;
                
                string[] lineParts = line.Split(',');

                if(lineParts.Length < 3) continue;

                if(int.TryParse(lineParts[0].Trim(), out int id) && 
                    double.TryParse(lineParts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double latitude) && latitude >= -90.00 && latitude <= 90.00 &&
                    double.TryParse(lineParts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double longitude) && longitude >= -180.00 && longitude <= 180.00)
                {
                    readings.Add(new SignalReading
                    {
                        Id = id,
                        Latitude = latitude,
                        Longitude = longitude
                    });
                }          
            }
            return readings;
        }
    }
}