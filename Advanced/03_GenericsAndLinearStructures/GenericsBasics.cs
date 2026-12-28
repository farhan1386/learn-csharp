using System;
using System.Collections.Generic;

namespace Advanced._03_GenericsAndLinearStructures
{
    public class GenericsBasics
    {
        public static void Run()
        {
            var cache = new CacheManager();

            cache.Save<string>("SessionToken", "987abc");
            cache.Save<int>("LoginAttempts", 3);

            string token = cache.Fetch<string>("SessionToken");
            int attempts = cache.Fetch<int>("LoginAttempts");

            Console.WriteLine($"Token: {token}, Attempts: {attempts}");
        }
    }

    public class CacheManager
    {
        private readonly Dictionary<string, object> _storage = new();
        public void Save<T>(string key, T value) where T : notnull => _storage[key] = value;

        public T Fetch<T>(string key) where T : notnull
        {
            if (!_storage.TryGetValue(key, out var val))
                throw new KeyNotFoundException($"Key '{key}' not found in cache.");

            if (val is not T typed)
                throw new InvalidCastException($"Key '{key}' stores {val.GetType().Name}, not {typeof(T).Name}.");

            return typed;
        }
    }
}
