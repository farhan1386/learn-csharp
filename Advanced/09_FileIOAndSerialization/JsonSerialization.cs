using System.Text.Json;
using System.Text.Json.Serialization;

namespace Advanced._09_FileIOAndSerialization
{
    public class JsonSerialization
    {
        public static void Run()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var report = new AuditReport(
                ReportId: Guid.NewGuid(),
                Environment: "Production",
                GeneratedAt: DateTime.UtcNow,
                Notes: null,
                Services: new List<ServiceStatus>
                {
                    new("AuthApi", IsHealthy: true, LatencyMs: 14),
                    new("BillingWorker", IsHealthy: false, LatencyMs: 420)
                });

            string json = JsonSerializer.Serialize(report, options);
            Console.WriteLine("Serialized JSON:");
            Console.WriteLine(json);

            AuditReport? restored = JsonSerializer.Deserialize<AuditReport>(json, options);
            Console.WriteLine($"\nDeserialized Environment: {restored?.Environment}, Services Count: {restored?.Services.Count}");

            using JsonDocument doc = JsonDocument.Parse(json);
            int firstLatency = doc.RootElement
                .GetProperty("services")[0]
                .GetProperty("latencyMs")
                .GetInt32();

            Console.WriteLine($"First Service Latency (via JsonDocument): {firstLatency}ms");
        }

        private record AuditReport(
            [property: JsonPropertyName("id")] Guid ReportId,
            string Environment,
            DateTime GeneratedAt,
            string? Notes,
            List<ServiceStatus> Services);

        private record ServiceStatus(string Name, bool IsHealthy, int LatencyMs);
    }
}
