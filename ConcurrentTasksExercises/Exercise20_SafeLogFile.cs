using System;
using System.IO;
using System.Threading; // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise20
{
    class Program
    {
        static SemaphoreSlim fileGate = new SemaphoreSlim(1, 1); // only 1 task writes to the file at a time

        static async Task Main()
        {
            await File.WriteAllTextAsync("log.txt", ""); // clear the file

            await Task.WhenAll(WorkAsync(1), WorkAsync(2), WorkAsync(3), WorkAsync(4), WorkAsync(5));

            string[] lines = await File.ReadAllLinesAsync("log.txt");
            Console.WriteLine($"Lines in log: {lines.Length}");
        }

        static async Task WorkAsync(int id)
        {
            await Task.Delay(500); // the work itself - outside the semaphore, so all tasks work at the same time

            await fileGate.WaitAsync();
            try
            {
                await File.AppendAllTextAsync("log.txt", $"Task {id} finished" + Environment.NewLine);
            }
            finally
            {
                fileGate.Release();
            }
        }
    }
}
