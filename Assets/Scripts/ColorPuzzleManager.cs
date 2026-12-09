using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ColorPuzzleManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int rows = 8;
    public int columns = 8;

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

    [Header("Tile Visuals & Animation")]
    [Range(0f, 56f)]
    public float tileCornerRadius = 22f;
    public float colorTransitionDuration = 0.22f;
    public float rippleDelayPerStep = 0.035f;
    public float tilePopScale = 1.12f;

    [Header("Adaptive Difficulty")]
    [Tooltip("Number of retries on the same level before granting +1 extra move.")]
    public int retriesBeforeAssist = 2;
    [Tooltip("Maximum extra moves granted by adaptive difficulty.")]
    public int maxAssistBonusMoves = 3;

    private Image[,] tileImages;
    private int[,] tileColorIndices;
    private Coroutine[,] tileAnimCoroutines;
    private Sprite roundedTileSprite;
    private Texture2D roundedTileTexture;
    private int selectedColorIndex = -1;
    private int movesLeft;
    private int baseMaxMoves;
    private int movesUsed;
    private int currentLevelIndex = 0;
    private int retryCountForCurrentLevel = 0;
    private int currentAssistBonusMoves = 0;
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
        int resolvedIndex = level.LevelNumber - 1;
        if (!levelLoaded || resolvedIndex != currentLevelIndex)
        {
            retryCountForCurrentLevel = 0;
        }

        currentLevelIndex = resolvedIndex;
        rows = level.Layout.GetLength(0);
        columns = level.Layout.GetLength(1);

        currentAssistBonusMoves = CalculateAssistBonusMoves();

        levelLoaded = true;
        gameOver = false;
        selectedColorIndex = -1;
        baseMaxMoves = level.MaxMoves;
        movesUsed = 0;
        maxMoves = baseMaxMoves + currentAssistBonusMoves;
        targetColorIndex = level.TargetColorIndex;
        movesLeft = maxMoves;

        GenerateGrid(level.Layout);
        UpdateColorButtonHighlights();
        UpdateUI();

        GamePanelStyler gameStyler = GetComponentInParent<GamePanelStyler>();
        if (gameStyler != null)
        {
            gameStyler.HideVictoryStars();
        }

        if (resultText != null)
        {
            resultText.text = currentAssistBonusMoves > 0
                ? $"ASSIST ACTIVE: +{currentAssistBonusMoves} EXTRA MOVE{(currentAssistBonusMoves > 1 ? "S" : "")}!"
                : "";
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(false);
        }
    }

    private int CalculateAssistBonusMoves()
    {
        if (retriesBeforeAssist <= 0 || maxAssistBonusMoves <= 0)
            return 0;

        return Mathf.Min(retryCountForCurrentLevel / retriesBeforeAssist, maxAssistBonusMoves);
    }

    public void RestartLevel()
    {
        retryCountForCurrentLevel++;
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
        if (autoProgressionCoroutine != null)
        {
            StopCoroutine(autoProgressionCoroutine);
            autoProgressionCoroutine = null;
        }

        if (uiManager != null)
        {
            uiManager.ShowLevelSelection();
        }
        else
        {
            Debug.LogWarning("ColorPuzzleManager: UIManager reference is not assigned!");
        }
    }

    private void OnDestroy()
    {
        if (roundedTileSprite != null)
        {
            Destroy(roundedTileSprite);
            roundedTileSprite = null;
        }

        if (roundedTileTexture != null)
        {
            Destroy(roundedTileTexture);
            roundedTileTexture = null;
        }
    }

    private Sprite GetRoundedTileSprite()
    {
        if (roundedTileSprite != null)
            return roundedTileSprite;

        const int size = 128;
        float radius = Mathf.Clamp(tileCornerRadius, 0f, (size * 0.5f) - 2f);

        roundedTileTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        roundedTileTexture.wrapMode = TextureWrapMode.Clamp;
        roundedTileTexture.filterMode = FilterMode.Bilinear;

        Color32[] pixels = new Color32[size * size];
        float center = (size - 1) * 0.5f;
        float halfExtent = (size - 2) * 0.5f;
        float innerHalf = Mathf.Max(0f, halfExtent - radius);

        for (int y = 0; y < size; y++)
        {
            float dy = Mathf.Abs(y - center) - innerHalf;
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - center) - innerHalf;

                float ox = Mathf.Max(dx, 0f);
                float oy = Mathf.Max(dy, 0f);
                float outsideDist = Mathf.Sqrt(ox * ox + oy * oy);
                float insideDist = Mathf.Min(Mathf.Max(dx, dy), 0f);
                float signedDist = outsideDist + insideDist - radius;

                // 1-pixel anti-aliased edge
                float alpha = Mathf.Clamp01(0.5f - signedDist);
                byte a = (byte)Mathf.RoundToInt(alpha * 255f);
                pixels[y * size + x] = new Color32(255, 255, 255, a);
            }
        }

        roundedTileTexture.SetPixels32(pixels);
        roundedTileTexture.Apply();

        roundedTileSprite = Sprite.Create(
            roundedTileTexture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f
        );

        return roundedTileSprite;
    }

    private void ConfigureGridLayout()
    {
        GridLayoutGroup grid = GetComponent<GridLayoutGroup>();
        if (grid == null)
            return;

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.spacing = new Vector2(6f, 6f);

        RectTransform rt = GetComponent<RectTransform>();
        if (rt != null)
        {
            float width = rt.rect.width > 0f ? rt.rect.width : rt.sizeDelta.x;
            float height = rt.rect.height > 0f ? rt.rect.height : rt.sizeDelta.y;

            if (width > 0f && height > 0f)
            {
                float availW = width - grid.padding.left - grid.padding.right - grid.spacing.x * (columns - 1);
                float availH = height - grid.padding.top - grid.padding.bottom - grid.spacing.y * (rows - 1);
                float cell = Mathf.Floor(Mathf.Min(availW / columns, availH / rows));
                if (cell > 0f)
                {
                    grid.cellSize = new Vector2(cell, cell);
                }
            }
        }
    }

    private void ClearGrid()
    {
        if (tileAnimCoroutines != null)
        {
            for (int r = 0; r < tileAnimCoroutines.GetLength(0); r++)
            {
                for (int c = 0; c < tileAnimCoroutines.GetLength(1); c++)
                {
                    if (tileAnimCoroutines[r, c] != null)
                    {
                        StopCoroutine(tileAnimCoroutines[r, c]);
                        tileAnimCoroutines[r, c] = null;
                    }
                }
            }
        }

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
        ConfigureGridLayout();

        tileImages = new Image[rows, columns];
        tileColorIndices = new int[rows, columns];
        tileAnimCoroutines = new Coroutine[rows, columns];
        Sprite tileSprite = GetRoundedTileSprite();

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

                tileImage.sprite = tileSprite;
                tileImage.type = Image.Type.Simple;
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

        if (resultText != null && !string.IsNullOrEmpty(resultText.text))
        {
            resultText.text = "";
        }

        movesUsed++;
        movesLeft--;
        UpdateUI();

        if (CheckWin())
        {
            gameOver = true;
            retryCountForCurrentLevel = 0;
            int completedLevel = currentLevelIndex + 1;
            int earnedStars = CalculateEarnedStars();
            LevelProgressManager.UnlockNextLevel(completedLevel);
            LevelProgressManager.SetLevelStars(completedLevel, earnedStars);

            GamePanelStyler gameStyler = GetComponentInParent<GamePanelStyler>();
            if (gameStyler != null)
            {
                gameStyler.ShowVictoryStars(earnedStars);
            }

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
        Queue<(int row, int col, int step)> queue = new Queue<(int, int, int)>();
        queue.Enqueue((startRow, startColumn, 0));
        visited[startRow, startColumn] = true;

        Color targetColor = tileColors[newColorIndex];

        while (queue.Count > 0)
        {
            var (row, col, step) = queue.Dequeue();

            if (tileColorIndices[row, col] != oldColorIndex)
                continue;

            tileColorIndices[row, col] = newColorIndex;

            if (tileAnimCoroutines[row, col] != null)
            {
                StopCoroutine(tileAnimCoroutines[row, col]);
            }

            float delay = step * rippleDelayPerStep;
            tileAnimCoroutines[row, col] = StartCoroutine(
                AnimateTileColorChange(row, col, targetColor, delay)
            );

            TryEnqueueNeighbor(row - 1, col, step + 1, oldColorIndex, visited, queue);
            TryEnqueueNeighbor(row + 1, col, step + 1, oldColorIndex, visited, queue);
            TryEnqueueNeighbor(row, col - 1, step + 1, oldColorIndex, visited, queue);
            TryEnqueueNeighbor(row, col + 1, step + 1, oldColorIndex, visited, queue);
        }
    }

    private void TryEnqueueNeighbor(
        int row,
        int col,
        int step,
        int oldColorIndex,
        bool[,] visited,
        Queue<(int row, int col, int step)> queue)
    {
        if (row < 0 || row >= rows || col < 0 || col >= columns)
            return;

        if (visited[row, col])
            return;

        if (tileColorIndices[row, col] != oldColorIndex)
            return;

        visited[row, col] = true;
        queue.Enqueue((row, col, step));
    }

    private IEnumerator AnimateTileColorChange(int row, int col, Color targetColor, float delay)
    {
        Image tileImage = tileImages[row, col];
        if (tileImage == null)
            yield break;

        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        if (tileImage == null)
            yield break;

        Transform tileTransform = tileImage.transform;
        Color startColor = tileImage.color;
        float duration = Mathf.Max(0.01f, colorTransitionDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (tileImage == null)
                yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            tileImage.color = Color.Lerp(startColor, targetColor, smoothT);

            float scale = 1f + Mathf.Sin(t * Mathf.PI) * (tilePopScale - 1f);
            tileTransform.localScale = new Vector3(scale, scale, 1f);

            yield return null;
        }

        if (tileImage != null)
        {
            tileImage.color = targetColor;
            tileTransform.localScale = Vector3.one;
        }

        tileAnimCoroutines[row, col] = null;
    }

    private int CalculateEarnedStars()
    {
        if (movesUsed <= baseMaxMoves)
            return 3;

        if (movesUsed <= baseMaxMoves + 1)
            return 2;

        return 1;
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
            movesText.text = currentAssistBonusMoves > 0
                ? $"MOVES LEFT: {movesLeft} (+{currentAssistBonusMoves})"
                : "MOVES LEFT: " + movesLeft;
        }

        if (targetColorText != null && targetColorIndex >= 0 && targetColorIndex < colorNames.Length)
        {
            targetColorText.text = "TARGET: " + colorNames[targetColorIndex];
        }
    }
}
