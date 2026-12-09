using UnityEngine;

public class LevelData
{
    public int LevelNumber { get; }
    public int MaxMoves { get; }
    public int TargetColorIndex { get; }
    public int[,] Layout { get; }

    public const int TotalLevels = 10;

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
            // Level 1 (Tutorial): 8x8, Target = Yellow (3), Exact Moves = 2
            case 0:
                return new LevelData(
                    levelNumber: 1,
                    maxMoves: 2,
                    targetColorIndex: 3,
                    layout: new int[8, 8]
                    {
                        { 3, 3, 3, 3, 3, 3, 3, 3 },
                        { 3, 3, 3, 3, 3, 3, 3, 3 },
                        { 3, 3, 1, 1, 1, 1, 3, 3 },
                        { 3, 3, 1, 0, 0, 1, 3, 3 },
                        { 3, 3, 1, 0, 0, 1, 3, 3 },
                        { 3, 3, 1, 1, 1, 1, 3, 3 },
                        { 3, 3, 3, 3, 3, 3, 3, 3 },
                        { 3, 3, 3, 3, 3, 3, 3, 3 }
                    }
                );

            // Level 2 (Easy): 8x8, Target = Blue (1), Exact Moves = 3
            case 1:
                return new LevelData(
                    levelNumber: 2,
                    maxMoves: 3,
                    targetColorIndex: 1,
                    layout: new int[8, 8]
                    {
                        { 1, 1, 1, 1, 2, 2, 2, 2 },
                        { 1, 1, 1, 2, 2, 3, 3, 2 },
                        { 1, 0, 0, 2, 3, 3, 3, 2 },
                        { 1, 0, 0, 2, 3, 3, 2, 2 },
                        { 1, 0, 0, 2, 2, 2, 2, 1 },
                        { 1, 1, 0, 2, 2, 1, 1, 1 },
                        { 1, 1, 1, 1, 1, 1, 1, 1 },
                        { 1, 1, 1, 1, 1, 1, 1, 1 }
                    }
                );

            // Level 3 (Easy-Medium): 8x8, Target = Green (2), Exact Moves = 3
            case 2:
                return new LevelData(
                    levelNumber: 3,
                    maxMoves: 3,
                    targetColorIndex: 2,
                    layout: new int[8, 8]
                    {
                        { 2, 2, 0, 0, 0, 1, 1, 1 },
                        { 2, 2, 0, 0, 0, 1, 1, 1 },
                        { 2, 4, 4, 0, 1, 1, 1, 2 },
                        { 2, 4, 4, 4, 1, 1, 2, 2 },
                        { 2, 4, 4, 4, 4, 2, 2, 2 },
                        { 2, 2, 4, 4, 2, 2, 2, 2 },
                        { 2, 2, 2, 2, 2, 2, 2, 2 },
                        { 2, 2, 2, 2, 2, 2, 2, 2 }
                    }
                );

            // Level 4 (Medium): 8x8, Target = Purple (4), Exact Moves = 4
            case 3:
                return new LevelData(
                    levelNumber: 4,
                    maxMoves: 4,
                    targetColorIndex: 4,
                    layout: new int[8, 8]
                    {
                        { 4, 4, 4, 1, 1, 0, 0, 0 },
                        { 4, 4, 1, 1, 1, 0, 0, 3 },
                        { 4, 2, 2, 1, 0, 0, 3, 3 },
                        { 4, 2, 2, 2, 0, 3, 3, 4 },
                        { 4, 2, 2, 2, 3, 3, 4, 4 },
                        { 4, 4, 2, 3, 3, 4, 4, 4 },
                        { 4, 4, 4, 4, 4, 4, 4, 4 },
                        { 4, 4, 4, 4, 4, 4, 4, 4 }
                    }
                );

            // Level 5 (Medium): 8x8, Target = Red (0), Exact Moves = 4
            case 4:
                return new LevelData(
                    levelNumber: 5,
                    maxMoves: 4,
                    targetColorIndex: 0,
                    layout: new int[8, 8]
                    {
                        { 0, 0, 1, 1, 1, 1, 0, 0 },
                        { 0, 1, 1, 2, 2, 1, 1, 0 },
                        { 1, 1, 2, 2, 2, 2, 1, 1 },
                        { 1, 2, 2, 4, 4, 2, 2, 1 },
                        { 1, 2, 2, 4, 4, 2, 2, 1 },
                        { 1, 1, 2, 3, 3, 2, 1, 1 },
                        { 0, 1, 1, 3, 3, 1, 1, 0 },
                        { 0, 0, 1, 1, 1, 1, 0, 0 }
                    }
                );

            // Level 6 (Medium-Hard): 8x8, Target = Green (2), Exact Moves = 4
            case 5:
                return new LevelData(
                    levelNumber: 6,
                    maxMoves: 4,
                    targetColorIndex: 2,
                    layout: new int[8, 8]
                    {
                        { 2, 2, 3, 3, 3, 4, 4, 4 },
                        { 2, 1, 1, 3, 3, 0, 0, 4 },
                        { 2, 1, 1, 0, 0, 0, 4, 4 },
                        { 2, 1, 0, 0, 0, 4, 4, 2 },
                        { 2, 1, 1, 0, 3, 3, 2, 2 },
                        { 2, 2, 1, 3, 3, 2, 2, 2 },
                        { 2, 2, 2, 3, 2, 2, 2, 2 },
                        { 2, 2, 2, 2, 2, 2, 2, 2 }
                    }
                );

            // Level 7 (Hard): 8x8, Target = Yellow (3), Exact Moves = 4
            case 6:
                return new LevelData(
                    levelNumber: 7,
                    maxMoves: 4,
                    targetColorIndex: 3,
                    layout: new int[8, 8]
                    {
                        { 3, 3, 0, 0, 0, 1, 1, 1 },
                        { 3, 2, 2, 0, 0, 1, 4, 4 },
                        { 3, 2, 2, 4, 4, 1, 4, 4 },
                        { 3, 2, 4, 4, 1, 1, 1, 3 },
                        { 3, 2, 4, 1, 1, 0, 0, 3 },
                        { 3, 3, 2, 2, 0, 0, 0, 3 },
                        { 3, 3, 3, 2, 0, 0, 3, 3 },
                        { 3, 3, 3, 3, 3, 3, 3, 3 }
                    }
                );

            // Level 8 (Hard): 8x8, Target = Blue (1), Exact Moves = 4
            case 7:
                return new LevelData(
                    levelNumber: 8,
                    maxMoves: 4,
                    targetColorIndex: 1,
                    layout: new int[8, 8]
                    {
                        { 1, 1, 2, 2, 2, 3, 3, 1 },
                        { 1, 0, 2, 2, 3, 3, 3, 1 },
                        { 0, 0, 0, 2, 2, 3, 4, 4 },
                        { 0, 0, 4, 4, 2, 4, 4, 4 },
                        { 1, 4, 4, 4, 4, 4, 2, 1 },
                        { 1, 4, 4, 0, 0, 2, 2, 1 },
                        { 1, 1, 0, 0, 0, 2, 1, 1 },
                        { 1, 1, 1, 1, 1, 1, 1, 1 }
                    }
                );

            // Level 9 (Very Hard): 8x8, Target = Purple (4), Exact Moves = 5
            case 8:
                return new LevelData(
                    levelNumber: 9,
                    maxMoves: 5,
                    targetColorIndex: 4,
                    layout: new int[8, 8]
                    {
                        { 4, 4, 0, 0, 1, 1, 2, 2 },
                        { 4, 3, 3, 0, 1, 1, 2, 2 },
                        { 4, 3, 3, 2, 2, 1, 1, 4 },
                        { 4, 3, 2, 2, 2, 1, 0, 0 },
                        { 4, 3, 2, 1, 1, 0, 0, 3 },
                        { 4, 4, 3, 1, 0, 0, 3, 3 },
                        { 4, 4, 3, 3, 0, 3, 3, 4 },
                        { 4, 4, 4, 4, 4, 4, 4, 4 }
                    }
                );

            // Level 10 (Ultimate): 8x8, Target = Red (0), Exact Moves = 5
            case 9:
                return new LevelData(
                    levelNumber: 10,
                    maxMoves: 5,
                    targetColorIndex: 0,
                    layout: new int[8, 8]
                    {
                        { 0, 1, 1, 2, 2, 3, 3, 0 },
                        { 1, 1, 2, 2, 3, 3, 4, 4 },
                        { 1, 3, 3, 4, 4, 4, 4, 2 },
                        { 3, 3, 4, 4, 1, 1, 2, 2 },
                        { 3, 2, 2, 1, 1, 1, 2, 0 },
                        { 2, 2, 1, 1, 3, 3, 0, 0 },
                        { 0, 2, 2, 3, 3, 4, 4, 0 },
                        { 0, 0, 0, 0, 4, 4, 0, 0 }
                    }
                );

            default:
                Debug.LogWarning($"LevelData: Invalid levelIndex {levelIndex}. Falling back to Level 1.");
                return GetLevel(0);
        }
    }
}
