using System;
using System.Threading.Tasks;

public class Worker
{
    private readonly FileLogger _logger;
    private readonly int _threadId;

    public Worker(FileLogger logger, int threadId)
    {
        _logger = logger;
        _threadId = threadId;
    }

    public Task RunAsync()
    {
        return Task.Run(() =>
        {
            try
            {
                for (int i = 0; i < 10; i++)
                {
                    _logger.Append(_threadId);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Thread {_threadId} failed: {ex.Message}");
                throw;
            }
        });
    }
}
