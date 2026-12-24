if(args.Length != 0 && args.Length != 2)
{
    Console.Error.WriteLine("Expected 0 or 2 file path arguments (<sensor1.csv> <sensor2.json>).");
    return 1;
}

var csvFilePath = args.Length == 2 ? args.FirstOrDefault(x=> Path.GetExtension(x).Equals(".csv", StringComparison.OrdinalIgnoreCase)) : Path.Combine("..", "SensorData1.csv");
var jsonFilePath = args.Length == 2 ? args.FirstOrDefault(x=> Path.GetExtension(x).Equals(".json", StringComparison.OrdinalIgnoreCase)) : Path.Combine("..", "SensorData2.json");

if(csvFilePath is null || jsonFilePath is null)
{
    Console.Error.WriteLine("Expected one .csv file and one .json file.");
    return 1;
}

Console.WriteLine(SignalCorrelator.Find(csvFilePath, jsonFilePath));
return 0;