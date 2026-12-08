namespace TableTop.Unity.Core.Lifecycle
{
    public enum ApplicationState
    {
        Created,
        Initializing,
        Running,
        Faulted,
        ShuttingDown,
        Disposed
    }
}