using System;
using System.Diagnostics; // Stopwatch
using System.Threading; // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise18
{
    class Program
    {
        static SemaphoreSlim room = new SemaphoreSlim(2); // up to 2 people at a time

        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            await Task.WhenAll(
                TryOnAsync("Ana"),
                TryOnAsync("Boris"),
                TryOnAsync("Maria"),
                TryOnAsync("Petar"),
                TryOnAsync("Vlad"));

            stopwatch.Stop();
            Console.WriteLine($"All done in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task TryOnAsync(string name)
        {
            await room.WaitAsync(); // wait for a free place in the fitting room
            try
            {
                Console.WriteLine($"{name} enters the fitting room");
                await Task.Delay(1000);
                Console.WriteLine($"{name} leaves");
            }
            finally
            {
                room.Release(); // always free the place
            }
        }
    }
}
