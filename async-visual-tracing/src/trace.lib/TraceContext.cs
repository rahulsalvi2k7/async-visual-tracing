namespace trace.lib
{
    public static class TraceContext
    {
        private static readonly AsyncLocal<string?> _current = new();

        public static string? CurrentId
        {
            get => _current.Value;
            set => _current.Value = value;
        }
    }
}
