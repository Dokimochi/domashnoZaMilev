using System;
using System.Diagnostics; // Stopwatch
using System.Threading.Tasks;

namespace Exercise01
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            Task espresso = MakeCoffeeAsync("Espresso", 2000); // starts now
            Task latte = MakeCoffeeAsync("Latte", 3000);       // starts now too

            await Task.WhenAll(espresso, latte);               // wait for both

            stopwatch.Stop();
            Console.WriteLine($"Both coffees ready in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task MakeCoffeeAsync(string name, int ms)
        {
            Console.WriteLine($"Making {name}...");
            await Task.Delay(ms);
            Console.WriteLine($"{name} is ready");
        }
    }
}
