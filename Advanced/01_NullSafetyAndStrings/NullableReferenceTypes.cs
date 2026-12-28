using System;
using System.Diagnostics.CodeAnalysis;

namespace Advanced._01_NullSafetyAndStrings
{
    public class NullableReferenceTypes
    {
        public static void Run()
        {
            string nonNullableName = "Farhan Ahmed";
            string? nullableEmail = GetUserEmail(userId: 99);

            if (nullableEmail is not null)
            {
                Console.WriteLine($"Email length: {nullableEmail.Length}");
            }

            if (TryNormalize(nullableEmail, out string? cleanEmail))
            {
                Console.WriteLine($"Normalized: {cleanEmail.ToUpper()}");
            }
            else
            {
                Console.WriteLine($"Fallback user: {nonNullableName}");
            }

            string? configValue = Environment.GetEnvironmentVariable("PATH");
            string guaranteedPath = configValue!;
            Console.WriteLine($"PATH exists: {guaranteedPath.Length > 0}");

            Console.ReadLine();
        }

        private static string? GetUserEmail(int userId)
            => userId == 1 ? "aarav@example.com" : null;

        private static bool TryNormalize(string? input, [NotNullWhen(true)] out string? result)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                result = null;
                return false;
            }

            result = input.Trim();
            return true;
        }
    }
}