using Powerfish.MapManagement.Data;

namespace Powerfish.DataStoringSystem
{
    public interface ISaveDataService
    {
        void SaveScoreData(ScoreData scoreData);
        ScoreData LoadScoreData(string levelId);
        void SaveAllScores(ScoreCollection collection);
        ScoreCollection LoadAllScores();
        bool HasValidSaveFile();
        void DeleteSaveFiles();
    }
}
