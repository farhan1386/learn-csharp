using System;
using System.Collections.Generic;
using System.Linq;

namespace Advanced._06_Linq
{
    public class DeferredVsImmediateExecution
    {
        public static void Run()
        {
            Console.WriteLine("--- Deferred vs. Immediate Execution Demo ---\n");

            var scores = new List<int> { 45, 82, 91, 60 };

            IEnumerable<int> deferredQuery = scores
                .Where(s =>
                {
                    Console.WriteLine($"  [Evaluating] {s}");
                    return s >= 80;
                });

            Console.WriteLine("1. Query defined (nothing evaluated yet).");

            scores.Add(95);

            Console.WriteLine("\n2. First enumeration (sees newly added 95):");
            foreach (int score in deferredQuery)
            {
                Console.WriteLine($"  Result: {score}");
            }

            Console.WriteLine("\n3. Second enumeration (re-evaluates entire source again):");
            Console.WriteLine($"  Count: {deferredQuery.Count()}");

            Console.WriteLine("\n4. Materializing with .ToList() (executes once and caches snapshot):");
            List<int> immediateSnapshot = deferredQuery.ToList();

            scores.Add(100);

            Console.WriteLine($"  Snapshot count (ignores 100): {immediateSnapshot.Count}");
            Console.WriteLine($"  Snapshot values: {string.Join(", ", immediateSnapshot)}");
        }
    }
}