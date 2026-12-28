using System;
using System.Collections.Generic;

namespace Advanced._03_GenericsAndLinearStructures
{
    public class PriorityQueueAndLinkedList
    {
        public static void Run()
        {
            Console.WriteLine("--- PriorityQueue (Min-Heap) Demo ---");
            var triageQueue = new PriorityQueue<string, int>();

            triageQueue.Enqueue("Routine Checkup", priority: 3);
            triageQueue.Enqueue("Critical Trauma", priority: 1);
            triageQueue.Enqueue("Fractured Wrist", priority: 2);

            while (triageQueue.TryDequeue(out string? patient, out int priority))
            {
                Console.WriteLine($" [Priority {priority}] Treating: {patient}");
            }

            Console.WriteLine("\n--- LinkedList (Doubly-Linked) Demo ---");
            var playlist = new LinkedList<string>();
            var first = playlist.AddFirst("Track 1: Intro");
            var third = playlist.AddLast("Track 3: Finale");
            playlist.AddBefore(third, "Track 2: Main Theme");
            playlist.AddAfter(first, "Track 1.5: Interlude");

            foreach (string track in playlist)
            {
                Console.WriteLine($" -> {track}");
            }
        }
    }
}
