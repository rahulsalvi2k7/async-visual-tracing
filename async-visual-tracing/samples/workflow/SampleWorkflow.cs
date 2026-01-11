using trace.lib;

public class SampleWorkflow 
{
    public async Task ExecuteWorkflowAsync()
    {
        await using (new TraceScope("Validate"))
        {
            await Task.Delay(50);
        }

        await using (new TraceScope("Parallel Calls"))
        {
            await Task.WhenAll(
                ExecuteServiceA(),
                ExecuteServiceB()
            );
        }

        await using (new TraceScope("Finalize"))
        {
            await Task.Delay(30);
        }
    }

    private async Task ExecuteServiceA()
    {
        await using (new TraceScope("Service A"))
        {
            await Task.Delay(100);
        }
    }

    private async Task ExecuteServiceB()
    {
        await using (new TraceScope("Service B"))
        {
            await Task.Delay(200);
        }
    }
}
