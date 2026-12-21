using System;
using System.Threading.Tasks;

namespace Exercise14
{
    class Program
    {
        static async Task Main()
        {
            try
            {
                // Bug: the call had no "await" (warning CS4014), so the exception stayed inside the task and nobody saw it.
                // Fix: await the call - now the exception comes out here and the catch shows it.
                await SaveGameAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("Program finished.");
        }

        static async Task SaveGameAsync()
        {
            await Task.Delay(500);
            throw new InvalidOperationException("Disk is full");
        }
    }
}
