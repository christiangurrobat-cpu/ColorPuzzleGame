using UnityEngine;

public static class LevelProgressManager
{
    private const string UnlockedLevelKey = "ColorQuest_UnlockedLevel";

    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(UnlockedLevelKey, 1);
    }

    public static bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber <= GetUnlockedLevel();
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
        PlayerPrefs.Save();
        Debug.Log("LevelProgressManager: Progress reset to Level 1.");
    }
}
