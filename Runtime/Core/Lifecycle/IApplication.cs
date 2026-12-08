using System;
using System.Threading;
using System.Threading.Tasks;

namespace TableTop.Unity.Core.Lifecycle
{
    public interface IApplication : IDisposable
    {
        ApplicationState State { get; }

        event Action<ApplicationState> StateChanged;

        Task InitializeAsync(
            CancellationToken cancellationToken);

        Task ShutdownAsync(
            CancellationToken cancellationToken);
    }
}