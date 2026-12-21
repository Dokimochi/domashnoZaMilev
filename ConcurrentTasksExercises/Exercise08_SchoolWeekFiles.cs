using System;
using System.IO;
using System.Threading.Tasks;

namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            // Write the three files at the same time
            Task monday = File.WriteAllTextAsync("monday.txt", "Math, Programming");
            Task tuesday = File.WriteAllTextAsync("tuesday.txt", "English, History");
            Task wednesday = File.WriteAllTextAsync("wednesday.txt", "PE, Physics");

            await Task.WhenAll(monday, tuesday, wednesday);
            Console.WriteLine("3 files saved.");

            // Read the three files at the same time
            Task<string> readMonday = File.ReadAllTextAsync("monday.txt");
            Task<string> readTuesday = File.ReadAllTextAsync("tuesday.txt");
            Task<string> readWednesday = File.ReadAllTextAsync("wednesday.txt");

            string[] days = await Task.WhenAll(readMonday, readTuesday, readWednesday);

            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}
