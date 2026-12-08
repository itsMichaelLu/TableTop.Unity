using System;
using System.Threading;
using System.Threading.Tasks;

namespace TableTop.Unity.Core.Lifecycle
{
    public abstract class ApplicationBase : IApplication
    {
        public ApplicationState State { get; private set; }
            = ApplicationState.Created;

        public event Action<ApplicationState> StateChanged;

        public async Task InitializeAsync(
            CancellationToken cancellationToken)
        {
            if (State != ApplicationState.Created)
            {
                throw new InvalidOperationException(
                    $"Cannot initialize application in state {State}.");
            }

            SetState(ApplicationState.Initializing);

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                await OnInitializeAsync(cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();

                if (State == ApplicationState.Disposed)
                {
                    throw new ObjectDisposedException(
                        GetType().Name);
                }

                SetState(ApplicationState.Running);
            }
            catch
            {
                if (State != ApplicationState.Disposed)
                {
                    SetState(ApplicationState.Faulted);
                }

                throw;
            }
        }

        public async Task ShutdownAsync(
            CancellationToken cancellationToken)
        {
            if (State == ApplicationState.Disposed ||
                State == ApplicationState.ShuttingDown)
            {
                return;
            }

            if (State == ApplicationState.Initializing)
            {
                throw new InvalidOperationException(
                    "Cancel and await initialization before shutdown.");
            }

            SetState(ApplicationState.ShuttingDown);

            try
            {
                await OnShutdownAsync(cancellationToken);
            }
            finally
            {
                Dispose();
            }
        }

        protected abstract Task OnInitializeAsync(
            CancellationToken cancellationToken);

        protected virtual Task OnShutdownAsync(
            CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        protected virtual void OnDispose()
        {
        }

        private void SetState(ApplicationState state)
        {
            if (State == state)
                return;

            State = state;

            StateChanged?.Invoke(state);
        }

        public void Dispose()
        {
            if (State == ApplicationState.Disposed)
                return;

            try
            {
                OnDispose();
            }
            finally
            {
                SetState(ApplicationState.Disposed);
                StateChanged = null;
            }
        }
    }
}