using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        const string path = "/log/out.txt";

        try
        {
            using var logger = new FileLogger(path);
            var tasks = new List<Task>();

            for (int i = 1; i <= 10; i++)
            {
                var worker = new Worker(logger, i);
                tasks.Add(worker.RunAsync());
            }

            await Task.WhenAll(tasks);

            Console.WriteLine("All threads completed. Press any key to exit.");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Application failed: {ex.Message}");
        }
    }
}

