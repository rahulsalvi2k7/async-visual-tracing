using trace.lib;

public class Program
{
    public static async Task Main()
    {
        var sampleWorkflow = new SampleWorkflow();

        await sampleWorkflow.ExecuteWorkflowAsync();

        TraceExporter.ExportJson($"{DateTime.UtcNow.ToString("yyy-MM-dd")}.json");
    }
}
