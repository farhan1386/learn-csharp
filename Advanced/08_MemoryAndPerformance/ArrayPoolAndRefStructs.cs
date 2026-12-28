using System;
using System.Buffers;

namespace Advanced._08_MemoryAndPerformance
{
    public class ArrayPoolAndRefStructs
    {
        public static void Run()
        {
            int[] rented = ArrayPool<int>.Shared.Rent(minimumLength: 100);
            try
            {
                for (int i = 0; i < 10; i++)
                {
                    rented[i] = (i + 1) * 5;
                }

                var accumulator = new StackOnlyAccumulator(rented.AsSpan(0, 10));
                Console.WriteLine($"Pooled buffer sum: {accumulator.Sum()}");
            }
            finally
            {
                ArrayPool<int>.Shared.Return(rented, clearArray: true);
                Console.WriteLine("Rented array returned to ArrayPool.");
            }

            int[] scores = { 45, 88, 72, 95, 60 };
            ref int highest = ref FindMaxRef(scores);
            highest = 100;
            Console.WriteLine($"Updated scores via ref return: {string.Join(", ", scores)}");
        }

        private ref struct StackOnlyAccumulator
        {
            private readonly ReadOnlySpan<int> _data;

            public StackOnlyAccumulator(ReadOnlySpan<int> data) => _data = data;

            public int Sum()
            {
                int total = 0;
                foreach (int value in _data)
                {
                    total += value;
                }
                return total;
            }
        }

        private static ref int FindMaxRef(int[] values)
        {
            if (values.Length == 0) throw new ArgumentException("Array cannot be empty.");

            int maxIndex = 0;
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] > values[maxIndex])
                {
                    maxIndex = i;
                }
            }

            return ref values[maxIndex];
        }
    }
}