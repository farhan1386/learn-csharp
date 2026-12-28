using System;
using System.Threading.Tasks;

namespace Advanced._08_MemoryAndPerformance
{
    public class SpanAndMemory
    {
        public static void Run()
        {
            const string csvRecord = "ORD-9042,2026-12-22,14999.50,COMPLETED";
            ParseOrderZeroAlloc(csvRecord.AsSpan());

            Span<int> stackNumbers = stackalloc int[5] { 10, 20, 30, 40, 50 };
            Span<int> middleSlice = stackNumbers.Slice(1, 3);
            for (int i = 0; i < middleSlice.Length; i++)
            {
                middleSlice[i] *= 2;
            }
            Console.WriteLine($"Stackalloc modified slice: {string.Join(", ", stackNumbers.ToArray())}");

            int[] heapBuffer = { 1, 2, 3, 4, 5, 6 };
            Memory<int> memoryWindow = heapBuffer.AsMemory(2, 3);
            ProcessMemoryAsync(memoryWindow).GetAwaiter().GetResult();
        }

        private static void ParseOrderZeroAlloc(ReadOnlySpan<char> line)
        {
            int firstComma = line.IndexOf(',');
            ReadOnlySpan<char> orderId = line[..firstComma];

            ReadOnlySpan<char> rest = line[(firstComma + 1)..];
            int secondComma = rest.IndexOf(',');
            ReadOnlySpan<char> datePart = rest[..secondComma];

            rest = rest[(secondComma + 1)..];
            int thirdComma = rest.IndexOf(',');
            ReadOnlySpan<char> amountPart = rest[..thirdComma];
            ReadOnlySpan<char> statusPart = rest[(thirdComma + 1)..];

            decimal amount = decimal.Parse(amountPart);
            Console.WriteLine($"Parsed -> ID: {orderId} | Date: {datePart} | Amount: {amount:N2} | Status: {statusPart}");
        }

        private static async Task ProcessMemoryAsync(Memory<int> segment)
        {
            await Task.Delay(10);
            int sum = 0;
            foreach (int item in segment.Span)
            {
                sum += item;
            }
            Console.WriteLine($"Async Memory<T> slice sum: {sum}");
        }
    }
}