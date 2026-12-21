using System;
using System.Diagnostics; // Stopwatch
using System.Threading.Tasks;

namespace Exercise03
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            // Bug: the second upload was started only AFTER "await first", so the times added up (1.5 s + 2 s).
            // Fix: moved the line that starts the second upload above "await first" - now both run together.
            Task first = UploadAsync("photo.jpg", 1500);
            Task second = UploadAsync("video.mp4", 2000);
            await first;
            await second;

            stopwatch.Stop();
            Console.WriteLine($"Uploaded in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task UploadAsync(string file, int ms)
        {
            await Task.Delay(ms);
            Console.WriteLine($"{file} uploaded");
        }
    }
}
