using System;
using System.Threading.Tasks;

namespace Exercise15
{
    class Program
    {
        static async Task Main()
        {
            Task photos = LoadAsync("photos", 1000);
            Task music = LoadAsync("music", 500);
            Task videos = LoadAsync("videos", 1500);

            try
            {
                // WhenAll waits for ALL tasks (even after music fails), then throws the exception
                await Task.WhenAll(photos, music, videos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            string[] folders = { "photos", "music", "videos" };
            Task[] tasks = { photos, music, videos };

            for (int i = 0; i < tasks.Length; i++)
            {
                Console.WriteLine($"{folders[i]}: {(tasks[i].IsFaulted ? "FAILED" : "OK")}");
            }
        }

        static async Task LoadAsync(string folder, int ms)
        {
            await Task.Delay(ms);

            if (folder == "music")
            {
                throw new Exception("music folder is corrupted");
            }

            Console.WriteLine($"{folder} loaded");
        }
    }
}
