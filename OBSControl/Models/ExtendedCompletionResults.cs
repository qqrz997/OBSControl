using System;

namespace OBSControl.Models;

internal class ExtendedCompletionResults
{
    public ExtendedCompletionResults(LevelCompletionResults results, int playCount)
    {
        PlayCount = playCount;
        MaxModifiedScore = results.score.maxModified;
        ScorePercent = results.score.maxModified == 0 ? 0 
            : (float)results.score.modified / results.score.maxModified * 100f;
        GameplayModifiers = results.gameplayModifiers;
        ModifiedScore = results.score.modified;
        RawScore = results.score.multiplied;
        Rank = results.rank;
        FullCombo = results.fullCombo;
        LevelEndStateType = results.levelEndStateType;
        LevelEndAction = results.levelEndAction;
        Energy = results.energy;
        AverageCutScore = (int)Math.Round(results.averageCutScoreForNotesWithFullScoreScoringType);
        GoodCutsCount = results.goodCutsCount;
        BadCutsCount = results.badCutsCount;
        MissedCount = results.missedCutsCount;
        MaxCombo = results.maxCombo;
        EndSongTime = results.endSongTime;
    }

    public int PlayCount { get; }
    public int MaxModifiedScore { get; }
    public float ScorePercent { get; }
    public GameplayModifiers GameplayModifiers { get; }
    public int ModifiedScore { get; }
    public int RawScore { get; }
    public RankModel.Rank Rank { get; }
    public bool FullCombo { get; }
    public LevelCompletionResults.LevelEndStateType LevelEndStateType { get; }
    public LevelCompletionResults.LevelEndAction LevelEndAction { get; }
    public float Energy { get; }
    public int AverageCutScore { get; }
    public int GoodCutsCount { get; }
    public int BadCutsCount { get; }
    public int MissedCount { get; }
    public int MaxCombo { get; }
    public float EndSongTime { get; }
}