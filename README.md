# CUAVs-Coding-Challenge

Challenge Overview:

At Canadian UAVs, we handle large amounts of geospatial data, which is the focus of this challenge. The task involves correlating data from two sensors that detect anomalies. However, the sensors are not highly accurate, resulting in false positives and variations in their location readings. Your challenge is to associate the sensor readings based on their coordinates to identify common signals that may have been detected by both sensors. This correlation increases the likelihood that the signal is a genuine detection rather than a false positive.

Input Data:

The two sensors provide different output formats: one sensor outputs data in CSV format, and the other outputs data in JSON format. Please refer to the sample data for the exact format of each sensor's output. Both sensors assign a unique ID to each reading, but note that different sensors may use the same IDs. The sensor readings include location coordinates in decimal degrees, using the WGS 84 format, representing where the anomaly was detected. The sensors have an accuracy of 100 meters, meaning that the reported location is within 100 meters of the actual anomaly location.

Output:

The output should consist of pairs of IDs, where one ID is from the first sensor, and the second ID is from the second sensor.

---

## Solution: `CommonSignalFinder`

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- `GeographicLib.NET` (v2.3.2) is restored automatically by NuGet on build/run.

### Project Structure
```text
Intern-Coding-Challenge-2027/
├── CommonSignalFinder.slnx
├── CommonSignalFinder/
│   ├── Program.cs                        # CLI entry point (accepts 0 or 2 file paths)
│   ├── Models/SignalReading.cs           # Required Id, Latitude, Longitude model
│   ├── Parsers/
│   │   ├── ISignalParser.cs              # Shared parser interface
│   │   ├── CSVSignalParser.cs            # Parses CSV & skips invalid/out-of-range rows
│   │   └── JSONSignalParser.cs           # Parses JSON & filters out-of-range coordinates
│   └── Services/
│       ├── DistanceCalculator.cs         # WGS 84 geodesic distance (GeographicLib.NET)
│       └── SignalCorrelator.cs           # Correlates closest matching IDs within 200 m
└── CommonSignalFinder.Tests/
    ├── DistanceCalculatorTests.cs
    ├── ParserTests.cs
    └── SignalCorrelatorTests.cs
```

### Build & Run

From the repository root (`Intern-Coding-Challenge-2027/`):

```powershell
# Restore & build the solution
dotnet build CommonSignalFinder.slnx

# Run with explicit CSV and JSON paths (in either order)
dotnet run --project CommonSignalFinder -- SensorData1.csv SensorData2.json

# Run with the provided sample files
dotnet run --project CommonSignalFinder -- Samples/SampleData1.csv Samples/SampleData2.json
```

If you run from inside `CommonSignalFinder/` with no arguments, it defaults to `../SensorData1.csv` and `../SensorData2.json`:

```powershell
cd CommonSignalFinder
dotnet run
```

### Run Unit Tests

```powershell
dotnet test CommonSignalFinder.slnx
```

All 9 xUnit tests cover:
- Zero distance for identical points and known-distance check against the sample pair (`56` ↔ `46`, ~41 m)
- CSV and JSON coordinate bounds validation (`lat` in `[-90, 90]`, `lon` in `[-180, 180]`)
- CSV skipping blank and malformed rows
- JSON throwing `JsonException` on missing required fields or wrong field types
- End-to-end correlation matching `Samples/SampleOutput.json`
- Closest-match selection (including `Id == 0`) and empty output (`{}`) when no pairs match

### Output Format & Key Assumptions
- **Distance calculation:** Uses `GeographicLib.NET` (`Geodesic.WGS84.Inverse(...).Distance`) for accurate ellipsoidal WGS 84 distance in meters rather than flat 2D coordinate math.
- **200 m correlation threshold:** Because each sensor is accurate within 100 m of the true anomaly, two readings of the same anomaly can be up to 200 m apart (100 m + 100 m).
- **One-to-one closest match (per CSV reading):** When multiple JSON readings fall within 200 m, the closest reading is chosen. In `SensorData2.json`, IDs `29` and `39` share identical coordinates (both ~139.18 m from CSV ID `21`), so the first encountered (`29`) is selected.
- **Input validation:**
  - Invalid WGS 84 coordinates (`|lat| > 90` or `|lon| > 180`) are filtered out in both parsers (both `SensorData1.csv` and `SensorData2.json` contain 10 out-of-range rows each).
  - CSV skips blank/malformed lines; JSON requires `id`, `latitude`, and `longitude` (`required` properties) and throws `JsonException` on missing fields or invalid types instead of silently defaulting to `0.0, 0.0`.
- **Output format:** Pretty-printed JSON object mapping `"sensor1CsvId": sensor2JsonId`, matching `Samples/SampleOutput.json`.

### Sample Output
```json
{
  "56": 46,
  "24": 74
}
```

### AI Usage
I used an AI assistant as a learning and review tool to understand WGS 84 / geodesic distance concepts, discuss .NET design trade-offs (e.g., `GeographicLib.NET`, `required` properties, and `InvariantCulture`), review edge cases, scaffold `ParserTests` and `SignalCorrelatorTests`, and draft this README. The core application design and implementation were written and verified by me.
