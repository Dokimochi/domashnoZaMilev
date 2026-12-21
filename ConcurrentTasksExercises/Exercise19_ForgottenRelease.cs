using System;
using System.Threading; // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise19
{
    class Program
    {
        static SemaphoreSlim printer = new SemaphoreSlim(1, 1);

        static async Task Main()
        {
            await Task.WhenAll(PrintAsync("Ana"), PrintAsync("Boris"), PrintAsync("Maria"));
            Console.WriteLine("All pages printed.");
        }

        static async Task PrintAsync(string name)
        {
            await printer.WaitAsync();

            // Bug: there was no Release(), so the printer stayed taken after Ana and the others waited forever.
            // Fix: every WaitAsync() gets exactly one Release() - in finally, so it runs even after an exception.
            try
            {
                await Task.Delay(500);
                Console.WriteLine($"{name}'s page printed");
            }
            finally
            {
                printer.Release();
            }
        }
    }
}
