public interface ISignalParser
{
    //public List<SignalReading> readings { get; set; }

    List<SignalReading> Parse(string filePath);
}