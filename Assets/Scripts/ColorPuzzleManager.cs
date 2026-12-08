using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ColorPuzzleManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int rows = 6;
    public int columns = 6;

    [Header("Tile Prefab")]
    public GameObject tilePrefab;

    [Header("Color Buttons (Order: Red, Blue, Green, Yellow, Purple)")]
    public Button[] colorButtons;

    [Header("Available Colors")]
    public Color[] tileColors =
    {
        Color.red,                      // 0 = Red
        Color.blue,                     // 1 = Blue
        Color.green,                    // 2 = Green
        Color.yellow,                   // 3 = Yellow
        new Color(0.6f, 0.2f, 0.9f)     // 4 = Purple
    };

    [Header("Puzzle Settings")]
    public int maxMoves = 5;
    public int targetColorIndex = 3;

    [Header("UI References")]
    public TMP_Text movesText;
    public TMP_Text targetColorText;
    public TMP_Text resultText;
    public Button restartButton;
    public Button backButton;
    public Button nextLevelButton;
    public UIManager uiManager;

    private Image[,] tileImages;
    private int[,] tileColorIndices;
    private int selectedColorIndex = -1;
    private int movesLeft;
    private int currentLevelIndex = 0;
    private bool gameOver;
    private bool buttonsInitialized;
    private bool levelLoaded;

    // Auto-progression variables
    private Coroutine autoProgressionCoroutine;
    private const float VICTORY_DELAY = 2f;  // 2-second delay before auto-loading next level

    private readonly string[] colorNames =
    {
        "RED", "BLUE", "GREEN", "YELLOW", "PURPLE"
    };

    void Start()
    {
        SetupButtonsOnce();

        if (!levelLoaded)
        {
            LoadLevel(0);
        }
    }

    public void LoadLevel1()
    {
        LoadLevel(0);
    }

    public void LoadLevel(int levelIndex)
    {
        // Stop any ongoing auto-progression from previous level
        if (autoProgressionCoroutine != null)
        {
            StopCoroutine(autoProgressionCoroutine);
            autoProgressionCoroutine = null;
        }

        SetupButtonsOnce();

        LevelData level = LevelData.GetLevel(levelIndex);
        currentLevelIndex = level.LevelNumber - 1;

        levelLoaded = true;
        gameOver = false;
        selectedColorIndex = -1;
        maxMoves = level.MaxMoves;
        targetColorIndex = level.TargetColorIndex;
        movesLeft = maxMoves;

        GenerateGrid(level.Layout);
        UpdateColorButtonHighlights();
        UpdateUI();

        if (resultText != null)
        {
            resultText.text = "";
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(false);
        }
    }

    public void RestartLevel()
    {
        LoadLevel(currentLevelIndex);
    }

    public void LoadNextLevel()
    {
        int nextIndex = currentLevelIndex + 1;
        if (nextIndex < LevelData.TotalLevels)
        {
            LoadLevel(nextIndex);
        }
    }

    /// <summary>
    /// Automatically progresses to the next level after a delay to allow victory message to display.
    /// </summary>
    /// <param name="completedLevel">The level number (1-indexed) that was just completed.</param>
    private IEnumerator AutoProgressToNextLevel(int completedLevel)
    {
        // Wait 2 seconds to let victory message display
        yield return new WaitForSeconds(VICTORY_DELAY);

        // Check if there's a next level to load
        if (completedLevel < LevelData.TotalLevels)
        {
            // Load the next level
            // completedLevel is 1-indexed, LoadLevel expects 0-indexed
            int nextLevelIndex = completedLevel;
            LoadLevel(nextLevelIndex);
        }
        else
        {
            // Final level completed - show completion screen
            // Victory message already displays "CONGRATULATIONS! ALL LEVELS COMPLETED!"
            Debug.Log("ColorPuzzleManager: All levels completed!");
        }
    }

    private void SetupButtonsOnce()
    {
        if (buttonsInitialized)
            return;

        if (colorButtons != null)
        {
            for (int i = 0; i < colorButtons.Length; i++)
            {
                if (colorButtons[i] == null)
                    continue;

                int index = i;
                colorButtons[i].onClick.AddListener(() => SelectColor(index));
            }
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartLevel);
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackClicked);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(LoadNextLevel);
        }

        buttonsInitialized = true;
    }

    private void OnBackClicked()
    {
        if (uiManager != null)
        {
            uiManager.ShowLevelSelection();
        }
        else
        {
            Debug.LogWarning("ColorPuzzleManager: UIManager reference is not assigned!");
        }
    }

    private void ClearGrid()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    private void GenerateGrid(int[,] layout)
    {
        if (tilePrefab == null)
        {
            Debug.LogError("ColorPuzzleManager: Please assign the Tile Prefab in the Inspector!");
            return;
        }

        ClearGrid();

        tileImages = new Image[rows, columns];
        tileColorIndices = new int[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GameObject newTile = Instantiate(tilePrefab, transform);
                newTile.name = $"Tile_{row}_{column}";

                Image tileImage = newTile.GetComponent<Image>();
                if (tileImage == null)
                {
                    tileImage = newTile.AddComponent<Image>();
                }

                tileImage.raycastTarget = true;

                int colorIndex = Mathf.Clamp(layout[row, column], 0, tileColors.Length - 1);
                tileColorIndices[row, column] = colorIndex;
                tileImage.color = tileColors[colorIndex];
                tileImages[row, column] = tileImage;

                Button tileButton = newTile.GetComponent<Button>();
                if (tileButton == null)
                {
                    tileButton = newTile.AddComponent<Button>();
                }

                tileButton.targetGraphic = tileImage;
                tileButton.transition = Selectable.Transition.None;
                tileButton.onClick.RemoveAllListeners();

                int r = row;
                int c = column;
                tileButton.onClick.AddListener(() => OnTileClicked(r, c));
            }
        }
    }

    public void SelectColor(int colorIndex)
    {
        if (gameOver)
            return;

        if (colorIndex < 0 || colorIndex >= tileColors.Length)
            return;

        selectedColorIndex = colorIndex;
        UpdateColorButtonHighlights();
    }

    private void UpdateColorButtonHighlights()
    {
        if (colorButtons == null)
            return;

        for (int i = 0; i < colorButtons.Length; i++)
        {
            if (colorButtons[i] == null)
                continue;

            float scale = (i == selectedColorIndex) ? 1.15f : 1.0f;
            colorButtons[i].transform.localScale = new Vector3(scale, scale, 1f);
        }
    }

    private void OnTileClicked(int row, int column)
    {
        if (gameOver || selectedColorIndex < 0)
            return;

        int oldColorIndex = tileColorIndices[row, column];

        if (oldColorIndex == selectedColorIndex)
            return;

        FloodFill(row, column, oldColorIndex, selectedColorIndex);

        movesLeft--;
        UpdateUI();

        if (CheckWin())
        {
            gameOver = true;
            int completedLevel = currentLevelIndex + 1;
            LevelProgressManager.UnlockNextLevel(completedLevel);

            if (resultText != null)
            {
                if (completedLevel >= LevelData.TotalLevels)
                {
                    resultText.text = "CONGRATULATIONS! ALL LEVELS COMPLETED!";
                }
                else
                {
                    resultText.text = $"VICTORY! LEVEL {completedLevel} COMPLETE!";
                }
            }

            // Hide Next Level button - auto-progression will handle level loading
            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(false);
            }

            // Start automatic progression after 2-second delay
            if (autoProgressionCoroutine != null)
            {
                StopCoroutine(autoProgressionCoroutine);
            }
            autoProgressionCoroutine = StartCoroutine(AutoProgressToNextLevel(completedLevel));
        }
        else if (movesLeft <= 0)
        {
            gameOver = true;
            if (resultText != null)
            {
                resultText.text = "GAME OVER! OUT OF MOVES";
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(false);
            }
        }
    }

    private void FloodFill(int startRow, int startColumn, int oldColorIndex, int newColorIndex)
    {
        bool[,] visited = new bool[rows, columns];
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        stack.Push(new Vector2Int(startRow, startColumn));

        while (stack.Count > 0)
        {
            Vector2Int pos = stack.Pop();
            int row = pos.x;
            int col = pos.y;

            if (row < 0 || row >= rows || col < 0 || col >= columns)
                continue;

            if (visited[row, col])
                continue;

            if (tileColorIndices[row, col] != oldColorIndex)
                continue;

            visited[row, col] = true;
            tileColorIndices[row, col] = newColorIndex;
            tileImages[row, col].color = tileColors[newColorIndex];

            stack.Push(new Vector2Int(row - 1, col));
            stack.Push(new Vector2Int(row + 1, col));
            stack.Push(new Vector2Int(row, col - 1));
            stack.Push(new Vector2Int(row, col + 1));
        }
    }

    private bool CheckWin()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                if (tileColorIndices[row, col] != targetColorIndex)
                    return false;
            }
        }

        return true;
    }

    private void UpdateUI()
    {
        if (movesText != null)
        {
            movesText.text = "MOVES LEFT: " + movesLeft;
        }

        if (targetColorText != null && targetColorIndex >= 0 && targetColorIndex < colorNames.Length)
        {
            targetColorText.text = "TARGET: " + colorNames[targetColorIndex];
        }
    }
}
