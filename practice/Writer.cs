// Deterministic cleanup with IDisposable + using
public class TempReportWriter : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public TempReportWriter(string path)
    {
        _writer = new StreamWriter(path);
    }

    public void WriteLine(string text) => _writer.WriteLine(text);

    public void Dispose()
    {
        if (!_disposed)
        {
            _writer.Dispose(); // Releases OS file handle immediately
            _disposed = true;
            Console.WriteLine("File handle released cleanly.");
        }
    }
}
