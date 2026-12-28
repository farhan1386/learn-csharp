using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Advanced._07_AsyncAndConcurrency
{
    public class AsyncAwaitBasics
    {
        private static readonly Dictionary<int, string> Cache = new() { [1] = "Cached-Profile-Aarav" };

        public static void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }

        public static async Task RunAsync()
        {
            string cached = await GetUserProfileAsync(userId: 1);
            Console.WriteLine($"Fast path (ValueTask): {cached}");

            string fetched = await GetUserProfileAsync(userId: 2);
            Console.WriteLine($"Async I/O path (ValueTask): {fetched}");

            Console.WriteLine("\nStreaming async items (IAsyncEnumerable):");
            await foreach (int batch in StreamBatchesAsync(count: 3))
            {
                Console.WriteLine($" - Received batch #{batch}");
            }
        }

        private static ValueTask<string> GetUserProfileAsync(int userId)
        {
            if (Cache.TryGetValue(userId, out string? profile))
            {
                return ValueTask.FromResult(profile);
            }

            return new ValueTask<string>(FetchFromRemoteAsync(userId));
        }

        private static async Task<string> FetchFromRemoteAsync(int userId)
        {
            await Task.Delay(150).ConfigureAwait(false);
            string result = $"Remote-Profile-{userId}";
            Cache[userId] = result;
            return result;
        }

        private static async IAsyncEnumerable<int> StreamBatchesAsync(int count)
        {
            for (int i = 1; i <= count; i++)
            {
                await Task.Delay(100);
                yield return i;
            }
        }
    }
}