using System.Text.Json;

public static class SignalCorrelator
{
    const double similarity_distance = 200d;
    public static string Find(string csvFilePath, string jsonFilePath)
    {
        //var similarSignals = new Dictionary<(int, int), double>(); 
        var csvReadings = new CSVSignalParser().Parse(csvFilePath);
        var jsonReadings = new JSONSignalParser().Parse(jsonFilePath);
        var commonSignals = new Dictionary<int, int>();

        foreach(var csvReading in csvReadings)
        {
            int? closestSignal = null;
            double minimumSignalDistance = double.MaxValue;
            foreach(var jsonReading in jsonReadings)
            {
                var calculatedDistance = DistanceCalculator.Calculate(csvReading, jsonReading);
                
                if(calculatedDistance <= similarity_distance)
                {
                    if(calculatedDistance < minimumSignalDistance)
                    {
                        minimumSignalDistance = calculatedDistance;
                        closestSignal = jsonReading.Id;
                    }
                }
            }
            
            if(closestSignal.HasValue)
            {
                commonSignals.Add(csvReading.Id, closestSignal.Value);
            }
        }
        return JsonSerializer.Serialize(commonSignals, new JsonSerializerOptions{ WriteIndented = true});
    }
}