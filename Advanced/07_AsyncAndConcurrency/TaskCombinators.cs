using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Advanced._07_AsyncAndConcurrency
{
    public class TaskCombinators
    {
        public static void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }

        public static async Task RunAsync()
        {
            var sw = Stopwatch.StartNew();

            Task<decimal> priceTask = FetchPriceAsync("SKU-101", 200);
            Task<int> stockTask = FetchStockAsync("SKU-101", 250);
            Task<double> ratingTask = FetchRatingAsync("SKU-101", 150);

            await Task.WhenAll(priceTask, stockTask, ratingTask);
            sw.Stop();

            Console.WriteLine($"Task.WhenAll finished in ~{sw.ElapsedMilliseconds}ms (parallel):");
            Console.WriteLine($" -> Price: {priceTask.Result:N2} | Stock: {stockTask.Result} | Rating: {ratingTask.Result:F1}");

            Task<string> primaryReplica = QueryReplicaAsync("Primary-US", 300);
            Task<string> secondaryReplica = QueryReplicaAsync("Secondary-IN", 100);

            Task<string> fastest = await Task.WhenAny(primaryReplica, secondaryReplica);
            Console.WriteLine($"\nTask.WhenAny winner: {await fastest}");

            int[] orderIds = Enumerable.Range(1, 6).ToArray();
            Console.WriteLine("\nParallel.ForEachAsync (MaxDegreeOfParallelism = 2):");
            await Parallel.ForEachAsync(
                orderIds,
                new ParallelOptions { MaxDegreeOfParallelism = 2 },
                async (id, ct) =>
                {
                    await Task.Delay(100, ct);
                    Console.WriteLine($" - Processed Order #{id} on Thread {Environment.CurrentManagedThreadId}");
                });
        }

        private static async Task<decimal> FetchPriceAsync(string sku, int delayMs)
        {
            await Task.Delay(delayMs);
            return 2499.00m;
        }

        private static async Task<int> FetchStockAsync(string sku, int delayMs)
        {
            await Task.Delay(delayMs);
            return 42;
        }

        private static async Task<double> FetchRatingAsync(string sku, int delayMs)
        {
            await Task.Delay(delayMs);
            return 4.8;
        }

        private static async Task<string> QueryReplicaAsync(string region, int delayMs)
        {
            await Task.Delay(delayMs);
            return $"Response from {region} ({delayMs}ms)";
        }
    }
}