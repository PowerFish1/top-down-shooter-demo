using System;

namespace Powerfish.MergeSystem
{
    /// <summary>
    /// Interface for mergeable entities (optional - use MergeRegistrar core component instead)
    /// This interface is kept for backward compatibility but MergeRegistrar is the preferred approach
    /// </summary>
    public interface IMergeable
    {
        int StarLevel { get; }

        // Events
        event Action<IMergeable> OnStarLevelChanged;
        event Action<IMergeable> OnBoardStateChanged;

        void IncreaseStarLevel();
        void RegisterToMerge();
        void UnregisterFromMerge();
    }
}
