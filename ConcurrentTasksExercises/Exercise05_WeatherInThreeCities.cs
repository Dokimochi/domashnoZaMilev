using System;
using System.Diagnostics; // Stopwatch
using System.Threading.Tasks;

namespace Exercise05
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            // Start all three requests first...
            Task<int> sofiaTask = GetTemperatureAsync("Sofia");
            Task<int> pernikTask = GetTemperatureAsync("Pernik");
            Task<int> varnaTask = GetTemperatureAsync("Varna");

            // ...then wait for all of them at once
            int[] temps = await Task.WhenAll(sofiaTask, pernikTask, varnaTask);

            stopwatch.Stop();

            Console.WriteLine($"Sofia: {temps[0]}°C");
            Console.WriteLine($"Pernik: {temps[1]}°C");
            Console.WriteLine($"Varna: {temps[2]}°C");
            Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<int> GetTemperatureAsync(string city)
        {
            await Task.Delay(1000);
            switch (city)
            {
                case "Sofia": return 12;
                case "Pernik": return 9;
                case "Varna": return 17;
                default: return 0;
            }
        }
    }
}
