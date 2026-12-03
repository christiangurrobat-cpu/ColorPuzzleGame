using UnityEngine;

public class LevelData
{
    public int LevelNumber { get; }
    public int MaxMoves { get; }
    public int TargetColorIndex { get; }
    public int[,] Layout { get; }

    public const int TotalLevels = 4;

    public LevelData(int levelNumber, int maxMoves, int targetColorIndex, int[,] layout)
    {
        LevelNumber = levelNumber;
        MaxMoves = maxMoves;
        TargetColorIndex = targetColorIndex;
        Layout = layout;
    }

    // Color indices:
    // 0 = Red, 1 = Blue, 2 = Green, 3 = Yellow, 4 = Purple
    public static LevelData GetLevel(int levelIndex)
    {
        switch (levelIndex)
        {
            // Level 1 (Tutorial): Target = Yellow (3), Solvable in 2 moves, Max Moves = 5
            case 0:
                return new LevelData(
                    levelNumber: 1,
                    maxMoves: 5,
                    targetColorIndex: 3,
                    layout: new int[6, 6]
                    {
                        { 3, 3, 3, 3, 3, 3 },
                        { 3, 1, 1, 1, 1, 3 },
                        { 3, 1, 0, 0, 1, 3 },
                        { 3, 1, 0, 0, 1, 3 },
                        { 3, 1, 1, 1, 1, 3 },
                        { 3, 3, 3, 3, 3, 3 }
                    }
                );

            // Level 2 (Easy-Medium): Target = Blue (1), Solvable in 3 moves, Max Moves = 5
            case 1:
                return new LevelData(
                    levelNumber: 2,
                    maxMoves: 5,
                    targetColorIndex: 1,
                    layout: new int[6, 6]
                    {
                        { 1, 1, 1, 2, 2, 2 },
                        { 1, 0, 1, 2, 3, 2 },
                        { 1, 0, 0, 2, 3, 2 },
                        { 1, 1, 0, 2, 2, 2 },
                        { 1, 1, 1, 1, 2, 2 },
                        { 1, 1, 1, 1, 1, 1 }
                    }
                );

            // Level 3 (Medium-Hard): Target = Green (2), Solvable in 4 moves, Max Moves = 5
            case 2:
                return new LevelData(
                    levelNumber: 3,
                    maxMoves: 5,
                    targetColorIndex: 2,
                    layout: new int[6, 6]
                    {
                        { 2, 2, 0, 0, 1, 1 },
                        { 2, 4, 4, 0, 1, 1 },
                        { 2, 4, 3, 3, 1, 2 },
                        { 2, 4, 3, 3, 2, 2 },
                        { 2, 2, 2, 2, 2, 2 },
                        { 2, 2, 2, 2, 2, 2 }
                    }
                );

            // Level 4 (Challenging): Target = Purple (4), Solvable in 5 moves, Max Moves = 5
            case 3:
                return new LevelData(
                    levelNumber: 4,
                    maxMoves: 5,
                    targetColorIndex: 4,
                    layout: new int[6, 6]
                    {
                        { 4, 4, 1, 1, 0, 0 },
                        { 4, 2, 2, 1, 0, 3 },
                        { 4, 2, 0, 0, 3, 3 },
                        { 1, 1, 0, 2, 2, 4 },
                        { 1, 3, 3, 2, 4, 4 },
                        { 4, 4, 3, 4, 4, 4 }
                    }
                );

            default:
                Debug.LogWarning($"LevelData: Invalid levelIndex {levelIndex}. Falling back to Level 1.");
                return GetLevel(0);
        }
    }
}
