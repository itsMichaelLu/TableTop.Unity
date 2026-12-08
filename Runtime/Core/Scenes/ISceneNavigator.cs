using System.Threading;
using System.Threading.Tasks;

namespace TableTop.Unity.Core.Scenes
{
    public interface ISceneNavigator
    {
        string CurrentScenePath { get; }

        bool IsTransitioning { get; }

        Task LoadAsync(
            string scenePath,
            CancellationToken cancellationToken = default);
    }
}