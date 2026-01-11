namespace trace.lib
{
    public static class TraceStore
    {
        private static readonly List<TraceNode> _nodes = new();
        private static readonly object _lock = new();

        public static TraceNode Start(string name)
        {
            var node = new TraceNode
            {
                Name = name,
                ParentId = TraceContext.CurrentId,
                Start = DateTimeOffset.UtcNow
            };

            lock (_lock)
                _nodes.Add(node);

            TraceContext.CurrentId = node.Id;
            return node;
        }

        public static void Complete(TraceNode node, Exception? ex = null)
        {
            node.End = DateTimeOffset.UtcNow;
            node.Status = ex == null ? TraceStatus.Completed : TraceStatus.Failed;
            TraceContext.CurrentId = node.ParentId;
        }

        public static IReadOnlyList<TraceNode> Snapshot()
        {
            lock (_lock)
                return _nodes.ToList();
        }

        public static void Clear()
        {
            lock (_lock)
                _nodes.Clear();
        }
    }
}
