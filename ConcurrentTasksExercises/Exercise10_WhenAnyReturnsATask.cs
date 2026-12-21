using System;
using System.Threading.Tasks;

namespace Exercise10
{
    class Program
    {
        static async Task Main()
        {
            Task<string> bus = ArriveAsync("Bus 12", 2000);
            Task<string> tram = ArriveAsync("Tram 5", 1000);

            // Bug (CS0029): "await Task.WhenAny(...)" gives the first finished TASK (Task<string>), not a string.
            // Fix: keep the task in a Task<string> variable and await it once more to get the string.
            Task<string> firstTask = await Task.WhenAny(bus, tram);
            string first = await firstTask;

            Console.WriteLine($"Get on the {first}!");
        }

        static async Task<string> ArriveAsync(string vehicle, int ms)
        {
            await Task.Delay(ms);
            return vehicle;
        }
    }
}
