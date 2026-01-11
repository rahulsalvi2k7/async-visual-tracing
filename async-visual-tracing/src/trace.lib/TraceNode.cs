namespace trace.lib
{
    public sealed class TraceNode
    {
        public string Id { get; init; } = Guid.NewGuid().ToString("N");

        public string Name { get; init; } = default!;

        public string? ParentId { get; init; }

        public DateTimeOffset Start { get; init; }

        public DateTimeOffset? End { get; set; }

        public TraceStatus Status { get; set; }

        public double DurationMs =>
            End.HasValue
                ? (End.Value - Start).TotalMilliseconds
                : 0;
    }
}
