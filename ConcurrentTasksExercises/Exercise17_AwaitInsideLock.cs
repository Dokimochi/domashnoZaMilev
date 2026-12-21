using System;
using System.Threading; // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise17
{
    class Program
    {
        // Bug (CS1996): "await" is not allowed inside a "lock" block.
        // Fix: the lock is replaced by a SemaphoreSlim(1, 1) - an async "lock" that lets only 1 task in at a time.
        static readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        static int visitors = 0;

        static async Task Main()
        {
            await Task.WhenAll(AddVisitorAsync(), AddVisitorAsync(), AddVisitorAsync());
            Console.WriteLine($"Visitors: {visitors}");
        }

        static async Task AddVisitorAsync()
        {
            await gate.WaitAsync(); // wait for a free place
            try
            {
                int current = visitors;
                await Task.Delay(100); // await IS allowed here
                visitors = current + 1;
            }
            finally
            {
                gate.Release(); // always give the place back
            }
        }
    }
}
