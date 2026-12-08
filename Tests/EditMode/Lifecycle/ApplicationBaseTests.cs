using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using TableTop.Unity.Core.Lifecycle;

namespace TableTop.Unity.Tests.Lifecycle
{
    public sealed class ApplicationBaseTests
    {
        private sealed class TestApplication : ApplicationBase
        {
            public int InitializeCount { get; private set; }

            public int ShutdownCount { get; private set; }

            public int DisposeCount { get; private set; }

            public bool FailInitialization { get; set; }

            protected override Task OnInitializeAsync(
                CancellationToken cancellationToken)
            {
                InitializeCount++;

                if (FailInitialization)
                {
                    throw new InvalidOperationException(
                        "Initialization failed.");
                }

                return Task.CompletedTask;
            }

            protected override Task OnShutdownAsync(
                CancellationToken cancellationToken)
            {
                ShutdownCount++;

                return Task.CompletedTask;
            }

            protected override void OnDispose()
            {
                DisposeCount++;
            }
        }

        [Test]
        public void Constructor_StartsInCreatedState()
        {
            using var application = new TestApplication();

            Assert.That(
                application.State,
                Is.EqualTo(ApplicationState.Created));
        }

        [Test]
        public async Task InitializeAsync_TransitionsToRunning()
        {
            using var application = new TestApplication();

            var states = new List<ApplicationState>();

            application.StateChanged += states.Add;

            await application.InitializeAsync(
                CancellationToken.None);

            Assert.That(
                application.State,
                Is.EqualTo(ApplicationState.Running));

            Assert.That(application.InitializeCount, Is.EqualTo(1));

            Assert.That(states, Is.EqualTo(new[]
            {
                ApplicationState.Initializing,
                ApplicationState.Running
            }));
        }

        [Test]
        public async Task InitializeAsync_CannotInitializeTwice()
        {
            using var application = new TestApplication();

            await application.InitializeAsync(
                CancellationToken.None);

            Assert.ThrowsAsync<InvalidOperationException>(
                () => application.InitializeAsync(
                    CancellationToken.None));

            Assert.That(application.InitializeCount, Is.EqualTo(1));
        }

        [Test]
        public void InitializeAsync_FailureTransitionsToFaulted()
        {
            using var application = new TestApplication
            {
                FailInitialization = true
            };

            Assert.ThrowsAsync<InvalidOperationException>(
                () => application.InitializeAsync(
                    CancellationToken.None));

            Assert.That(
                application.State,
                Is.EqualTo(ApplicationState.Faulted));
        }

        [Test]
        public void InitializeAsync_CancelledBeforeInitialization()
        {
            using var application = new TestApplication();

            using var cancellation = new CancellationTokenSource();

            cancellation.Cancel();

            Assert.CatchAsync<OperationCanceledException>(
                () => application.InitializeAsync(
                    cancellation.Token));

            Assert.That(application.InitializeCount, Is.Zero);

            Assert.That(
                application.State,
                Is.EqualTo(ApplicationState.Faulted));
        }

        [Test]
        public async Task ShutdownAsync_DisposesApplication()
        {
            using var application = new TestApplication();

            await application.InitializeAsync(
                CancellationToken.None);

            var states = new List<ApplicationState>();

            application.StateChanged += states.Add;

            await application.ShutdownAsync(
                CancellationToken.None);

            Assert.That(
                application.State,
                Is.EqualTo(ApplicationState.Disposed));

            Assert.That(application.ShutdownCount, Is.EqualTo(1));
            Assert.That(application.DisposeCount, Is.EqualTo(1));

            Assert.That(states, Is.EqualTo(new[]
            {
                ApplicationState.ShuttingDown,
                ApplicationState.Disposed
            }));
        }

        [Test]
        public async Task ShutdownAsync_RepeatedCallsAreSafe()
        {
            using var application = new TestApplication();

            await application.InitializeAsync(
                CancellationToken.None);

            await application.ShutdownAsync(
                CancellationToken.None);

            await application.ShutdownAsync(
                CancellationToken.None);

            Assert.That(application.ShutdownCount, Is.EqualTo(1));
            Assert.That(application.DisposeCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_RepeatedCallsAreSafe()
        {
            var application = new TestApplication();

            application.Dispose();
            application.Dispose();

            Assert.That(application.DisposeCount, Is.EqualTo(1));

            Assert.That(
                application.State,
                Is.EqualTo(ApplicationState.Disposed));
        }
    }
}