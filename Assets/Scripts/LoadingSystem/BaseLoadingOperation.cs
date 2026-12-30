using Powerfish.MapManagement;
using Powerfish.MapManagement.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.LoadingSystem
{
    /// <summary>
    /// Base class for loading operations with common functionality
    /// </summary>
    public abstract class BaseLoadingOperation : ILoadingOperation
    {
        public string Description { get; protected set; }
        public float Progress { get; protected set; }
        public LoadingStates LoadingStatus { get; protected set; } = LoadingStates.NotStarted;

        public abstract IEnumerator Execute();

        protected IEnumerator UpdateProgressOverTime(float duration, System.Action action = null)
        {
            float startTime = Time.time;
            LoadingStatus = LoadingStates.InProgress;

            while (Time.time - startTime < duration)
            {
                Progress = (Time.time - startTime) / duration;
                yield return null;
            }

            action?.Invoke();
            Progress = 1f;
            LoadingStatus = LoadingStates.Completed;
        }
    }

    /// <summary>
    /// Loading operation that loads assets from Resources
    /// </summary>
    public class ResourcesLoader
    {
        public IEnumerator LoadAllResourcesOfType<T>(string path, System.Action<List<T>> onComplete) where T : UnityEngine.Object
        {
            List<T> loadedResources = new List<T>();
            //ResourceRequest request = Resources.LoadAsync<T[]>(path);
            ResourceRequest request = Resources.LoadAsync(path, typeof(T[]));

            while (!request.isDone)
            {
                yield return null;
            }

            T[] resources = request.asset as T[];
            if (resources != null)
            {
                loadedResources.AddRange(resources);
            }

            onComplete?.Invoke(loadedResources);
        }
    }


    /// <summary>
    /// Loading operation that initializes boundary and navigation data
    /// </summary>
    public class InitializeBoundaryOperation : BaseLoadingOperation
    {
        private readonly D_MapBoundarySettings d_BoundarySettings;
        public InitializeBoundaryOperation(D_MapBoundarySettings d_BoundarySettings)
        {
            this.d_BoundarySettings = d_BoundarySettings;
            Description = "Initializing Game Boundaries...";
        }

        public override IEnumerator Execute()
        {
            LoadingStatus = LoadingStates.InProgress;

            // Initialize boundary data, pathing grids, etc.
            yield return UpdateProgressOverTime(0.3f, () => {
                BoundaryManager.Instance.SetBoundarySettings(d_BoundarySettings);
                BoundaryManager.Instance.StartLevelBoundary();
            });

            LoadingStatus = LoadingStates.Completed;
        }
    }
}