using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectPanel;
    public GameObject gamePanel;

    [Header("Managers")]
    public ColorPuzzleManager puzzleManager;

    [Header("Level Selection (Order: Level 1, Level 2, Level 3, Level 4)")]
    public Button[] levelButtons;
    public GameObject[] lockIcons;

    [Header("Level Button Colors")]
    public Color unlockedLevelColor = new Color(0.4745f, 0.3333f, 0.9098f, 1f); // Purple (same as Level 1)
    public Color lockedLevelColor = new Color(0.2039f, 0.2196f, 0.3137f, 1f);   // Dark locked color

    private bool levelButtonsInitialized;

    void Start()
    {
        SetupLevelButtonsOnce();
        ShowMainMenu();
    }

    private void SetupLevelButtonsOnce()
    {
        if (levelButtonsInitialized)
            return;

        if (levelButtons != null)
        {
            for (int i = 0; i < levelButtons.Length; i++)
            {
                if (levelButtons[i] == null)
                    continue;

                int levelIndex = i;
                levelButtons[i].onClick.AddListener(() => StartLevelByIndex(levelIndex));
            }
        }

        levelButtonsInitialized = true;
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (gamePanel != null) gamePanel.SetActive(false);
    }

    public void ShowLevelSelection()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
        if (gamePanel != null) gamePanel.SetActive(false);

        RefreshLevelSelectButtons();
    }

    public void RefreshLevelSelectButtons()
    {
        if (levelButtons == null)
            return;

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = LevelProgressManager.IsLevelUnlocked(levelNumber);

            if (levelButtons[i] != null)
            {
                levelButtons[i].interactable = isUnlocked;

                Image buttonImage = levelButtons[i].GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.color = isUnlocked ? unlockedLevelColor : lockedLevelColor;
                }
            }

            if (lockIcons != null && i < lockIcons.Length && lockIcons[i] != null)
            {
                // Safety check: never deactivate the level button itself
                if (levelButtons[i] == null || lockIcons[i] != levelButtons[i].gameObject)
                {
                    lockIcons[i].SetActive(!isUnlocked);
                }
                else
                {
                    Debug.LogWarning($"UIManager: Lock Icons Element {i} is assigned to the Button instead of its child LockIcon!");
                }
            }
        }
    }

    public void StartLevel()
    {
        StartLevelByIndex(0);
    }

    public void StartLevelByIndex(int levelIndex)
    {
        int levelNumber = levelIndex + 1;
        if (!LevelProgressManager.IsLevelUnlocked(levelNumber))
            return;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (gamePanel != null) gamePanel.SetActive(true);

        if (puzzleManager != null)
        {
            puzzleManager.LoadLevel(levelIndex);
        }
        else
        {
            Debug.LogWarning("UIManager: PuzzleManager reference is not assigned!");
        }
    }

    public void ResetLevelProgress()
    {
        LevelProgressManager.ResetProgress();
        RefreshLevelSelectButtons();
    }

    public void ExitGame()
    {
        Debug.Log("Exiting COLOR QUEST...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
