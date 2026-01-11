using System.Text.Json;

namespace trace.lib
{
    public static class TraceExporter
    {
        public static void ExportJson(string path)
        {
            var json = JsonSerializer.Serialize(
                TraceStore.Snapshot(),
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

            File.WriteAllText(path, json);
        }
    }
}
