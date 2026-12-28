using System;
using System.Threading;
using System.Threading.Tasks;

namespace Advanced._07_AsyncAndConcurrency
{
    public class CancellationTokens
    {
        public static void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }

        public static async Task RunAsync()
        {
            using var userCts = new CancellationTokenSource();
            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromMilliseconds(350));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(userCts.Token, timeoutCts.Token);

            try
            {
                await ExecuteLongPipelineAsync(linkedCts.Token);
            }
            catch (OperationCanceledException)
            {
                string reason = timeoutCts.IsCancellationRequested ? "Timed out after 350ms" : "Cancelled by caller";
                Console.WriteLine($"Pipeline aborted cleanly: {reason}.");
            }
        }

        private static async Task ExecuteLongPipelineAsync(CancellationToken ct)
        {
            for (int step = 1; step <= 10; step++)
            {
                ct.ThrowIfCancellationRequested();
                Console.WriteLine($"Executing step {step}/10...");
                await Task.Delay(100, ct);
            }
        }
    }
}
