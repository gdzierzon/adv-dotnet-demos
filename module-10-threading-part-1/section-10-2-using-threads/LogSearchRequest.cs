namespace UsingThreadsDemo
{
    // State object passed through ParameterizedThreadStart when a worker needs
    // both input data and a callback delegate.
    class LogSearchRequest
    {
        public string Keyword { get; set; } = string.Empty;
        public SearchCompletedCallback? CallWhenDone { get; set; }
    }
}
