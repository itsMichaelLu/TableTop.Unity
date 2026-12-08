using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace TableTop.Unity.Core.Scenes
{
    public sealed class UnitySceneNavigator : ISceneNavigator
    {
        public string CurrentScenePath =>
            SceneManager.GetActiveScene().path;

        public bool IsTransitioning { get; private set; }

        public async Task LoadAsync(
            string scenePath,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(scenePath))
            {
                throw new ArgumentException(
                    "Scene path is required.",
                    nameof(scenePath));
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (IsTransitioning)
            {
                throw new InvalidOperationException(
                    "A scene transition is already in progress.");
            }

            if (CurrentScenePath == scenePath)
                return;

            if (!global::UnityEngine.Application
                .CanStreamedLevelBeLoaded(scenePath))
            {
                throw new InvalidOperationException(
                    $"Scene is not available: {scenePath}");
            }

            IsTransitioning = true;

            try
            {
                var operation = SceneManager.LoadSceneAsync(
                    scenePath,
                    LoadSceneMode.Single);

                if (operation == null)
                {
                    throw new InvalidOperationException(
                        $"Unable to load scene: {scenePath}");
                }

                while (!operation.isDone)
                {
                    await Task.Yield();
                }
            }
            finally
            {
                IsTransitioning = false;
            }
        }
    }
}