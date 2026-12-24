public interface ISignalParser
{
    List<SignalReading> Parse(string filePath);
}