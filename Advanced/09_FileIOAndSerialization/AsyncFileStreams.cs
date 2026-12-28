using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Advanced._09_FileIOAndSerialization
{
    public class AsyncFileStreams
    {
        public static void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }

        public static async Task RunAsync()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"stream_demo_{Guid.NewGuid():N}.log");

            try
            {
                await WriteLogEntriesAsync(tempFile);
                await ReadLogEntriesAsync(tempFile);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        private static async Task WriteLogEntriesAsync(string filePath)
        {
            await using var stream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true);

            await using var writer = new StreamWriter(stream, Encoding.UTF8);

            await writer.WriteLineAsync("[INFO] Application initialized.");
            await writer.WriteLineAsync("[WARN] Cache miss threshold exceeded.");
            await writer.WriteLineAsync("[INFO] Background sync completed.");
            await writer.FlushAsync();

            Console.WriteLine($"Written async file: {Path.GetFileName(filePath)}");
        }

        private static async Task ReadLogEntriesAsync(string filePath)
        {
            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            using var reader = new StreamReader(stream, Encoding.UTF8);

            Console.WriteLine("\nStreaming lines asynchronously:");
            string? line;
            while ((line = await reader.ReadLineAsync()) is not null)
            {
                Console.WriteLine($"  {line}");
            }
        }
    }
}