using System;
using System.Collections.Generic;

namespace Advanced._02_CollectionsAndInterfaces
{
    public class HashSetCollection
    {
        public static void Run()
        {
            var backendSkills = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "C#", "SQL", "Docker", "C#"
            };

            var cloudSkills = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Docker", "Kubernetes", "Azure"
            };

            Console.WriteLine($"Unique Backend Skills ({backendSkills.Count}): {string.Join(", ", backendSkills)}");

            var shared = new HashSet<string>(backendSkills, StringComparer.OrdinalIgnoreCase);
            shared.IntersectWith(cloudSkills);
            Console.WriteLine($"Shared Skills (Intersect): {string.Join(", ", shared)}");

            var allSkills = new HashSet<string>(backendSkills, StringComparer.OrdinalIgnoreCase);
            allSkills.UnionWith(cloudSkills);
            Console.WriteLine($"All Skills (Union): {string.Join(", ", allSkills)}");

            var backendOnly = new HashSet<string>(backendSkills, StringComparer.OrdinalIgnoreCase);
            backendOnly.ExceptWith(cloudSkills);
            Console.WriteLine($"Backend Only (Except): {string.Join(", ", backendOnly)}");
        }
    }
}