using UnityEngine;

public static class LevelProgressManager
{
    private const string UnlockedLevelKey = "ColorQuest_UnlockedLevel";
    private const string LevelStarsKeyPrefix = "ColorQuest_LevelStars_";

    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(UnlockedLevelKey, 1);
    }

    public static bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber <= GetUnlockedLevel();
    }

    public static int GetLevelStars(int levelNumber)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(LevelStarsKeyPrefix + levelNumber, 0), 0, 3);
    }

    public static void SetLevelStars(int levelNumber, int stars)
    {
        int clamped = Mathf.Clamp(stars, 0, 3);
        int currentBest = GetLevelStars(levelNumber);
        if (clamped > currentBest)
        {
            PlayerPrefs.SetInt(LevelStarsKeyPrefix + levelNumber, clamped);
            PlayerPrefs.Save();
            Debug.Log($"LevelProgressManager: Level {levelNumber} earned {clamped} star(s)!");
        }
    }

    public static int GetTotalStars()
    {
        int total = 0;
        for (int i = 1; i <= LevelData.TotalLevels; i++)
        {
            total += GetLevelStars(i);
        }
        return total;
    }

    public static void UnlockNextLevel(int completedLevelNumber)
    {
        int nextLevel = completedLevelNumber + 1;
        int currentUnlocked = GetUnlockedLevel();

        if (nextLevel <= LevelData.TotalLevels && nextLevel > currentUnlocked)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, nextLevel);
            PlayerPrefs.Save();
            Debug.Log($"LevelProgressManager: Unlocked Level {nextLevel}!");
        }
    }

    public static void ResetProgress()
    {
        PlayerPrefs.SetInt(UnlockedLevelKey, 1);
        for (int i = 1; i <= LevelData.TotalLevels; i++)
        {
            PlayerPrefs.DeleteKey(LevelStarsKeyPrefix + i);
        }
        PlayerPrefs.Save();
        Debug.Log("LevelProgressManager: Progress and stars reset to Level 1.");
    }
}
