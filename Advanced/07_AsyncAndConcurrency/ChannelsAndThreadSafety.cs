using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Advanced._07_AsyncAndConcurrency
{
    public class ChannelsAndThreadSafety
    {
        public static void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }

        public static async Task RunAsync()
        {
            int atomicCounter = 0;
            var metrics = new ConcurrentDictionary<string, int>();
            using var gate = new SemaphoreSlim(initialCount: 2, maxCount: 2);

            Task[] workers = Enumerable.Range(1, 5).Select(async id =>
            {
                await gate.WaitAsync();
                try
                {
                    await Task.Delay(80);
                    Interlocked.Increment(ref atomicCounter);
                    metrics.AddOrUpdate("CompletedJobs", 1, (_, current) => current + 1);
                }
                finally
                {
                    gate.Release();
                }
            }).ToArray();

            await Task.WhenAll(workers);
            Console.WriteLine($"Interlocked count: {atomicCounter} | ConcurrentDictionary: {metrics["CompletedJobs"]}");

            var channel = Channel.CreateBounded<string>(new BoundedChannelOptions(capacity: 3)
            {
                FullMode = BoundedChannelFullMode.Wait
            });

            Task producer = Task.Run(async () =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    await channel.Writer.WriteAsync($"Job-{i}");
                    Console.WriteLine($"[Producer] Queued Job-{i}");
                }
                channel.Writer.Complete();
            });

            Task consumer = Task.Run(async () =>
            {
                await foreach (string job in channel.Reader.ReadAllAsync())
                {
                    await Task.Delay(60);
                    Console.WriteLine($"[Consumer] Processed {job}");
                }
            });

            await Task.WhenAll(producer, consumer);
        }
    }
}