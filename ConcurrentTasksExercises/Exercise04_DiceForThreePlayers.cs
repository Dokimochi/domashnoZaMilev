using System;
using System.Diagnostics; // Stopwatch
using System.Threading.Tasks;

namespace Exercise04
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            Task<int> player1 = RollDiceAsync();
            Task<int> player2 = RollDiceAsync();
            Task<int> player3 = RollDiceAsync();

            // rolls[0] is always player 1 - WhenAll keeps the order in which we passed the tasks
            int[] rolls = await Task.WhenAll(player1, player2, player3);

            stopwatch.Stop();

            int total = 0;
            for (int i = 0; i < rolls.Length; i++)
            {
                Console.WriteLine($"Player {i + 1}: {rolls[i]}");
                total += rolls[i];
            }

            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<int> RollDiceAsync()
        {
            await Task.Delay(1000);
            return new Random().Next(1, 7); // 1 to 6
        }
    }
}
