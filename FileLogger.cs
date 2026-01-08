using System;
using System.IO;

public sealed class FileLogger : IDisposable
{
    private readonly object _lock = new();
    private readonly StreamWriter _writer;
    private int _lineCounter = 0;

    public FileLogger(string path)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            _writer = new StreamWriter(new FileStream(
                path,
                FileMode.Create,
                FileAccess.Write,
                FileShare.Read))
            {
                AutoFlush = true
            };

            WriteInternal(0);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create file: {ex.Message}");
            throw;
        }
    }

    public void Append(int threadId)
    {
        lock (_lock)
        {
            WriteInternal(threadId);
        }
    }

    private void WriteInternal(int threadId)
    {
        var ts = DateTime.Now.ToString("HH:mm:ss.fff");
        _writer.WriteLine($"{_lineCounter}, {threadId}, {ts}");
        _lineCounter++;
    }

    public void Dispose() => _writer.Dispose();
}
