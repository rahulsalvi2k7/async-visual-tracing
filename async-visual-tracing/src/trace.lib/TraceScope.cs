namespace trace.lib
{
    public sealed class TraceScope : IAsyncDisposable
    {
        private readonly TraceNode _node;

        private Exception? _exception;

        public TraceScope(string name)
        {
            _node = TraceStore.Start(name);
        }

        public async ValueTask DisposeAsync()
        {
            TraceStore.Complete(_node, _exception);

            await ValueTask.CompletedTask;
        }

        public void Fail(Exception ex) => _exception = ex;
    }
}
