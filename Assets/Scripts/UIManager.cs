using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectPanel;
    public GameObject gamePanel;

    [Header("Managers")]
    public ColorPuzzleManager puzzleManager;

    [Header("Level Selection (Order: Level 1 to Level 10)")]
    public Button[] levelButtons;
    public GameObject[] lockIcons;

    [Header("UI Transitions")]
    [SerializeField] private float panelTransitionDuration = 0.3f;

    [Header("Level Button Colors")]
    public Color unlockedLevelColor = new Color(0.4745f, 0.3333f, 0.9098f, 1f); // Purple (same as Level 1)
    public Color lockedLevelColor = new Color(0.2039f, 0.2196f, 0.3137f, 1f);   // Dark locked color

    private bool levelButtonsInitialized;
    private Coroutine transitionCoroutine;

    void Start()
    {
        SetupLevelButtonsOnce();
        ShowMainMenu();
    }

    private void SetupLevelButtonsOnce()
    {
        if (levelButtonsInitialized)
            return;

        // Ensure we have buttons for all 10 levels
        if (levelButtons == null || levelButtons.Length < LevelData.TotalLevels)
        {
            Debug.LogWarning($"UIManager: Level buttons array is not properly sized. Expected at least {LevelData.TotalLevels} buttons, found {(levelButtons?.Length ?? 0)}");
        }

        if (levelButtons != null)
        {
            for (int i = 0; i < levelButtons.Length && i < LevelData.TotalLevels; i++)
            {
                if (levelButtons[i] == null)
                    continue;

                int levelIndex = i;
                levelButtons[i].onClick.AddListener(() => StartLevelByIndex(levelIndex));

                // Add the animator component if not present
                if (levelButtons[i].GetComponent<LevelButtonAnimator>() == null)
                {
                    levelButtons[i].gameObject.AddComponent<LevelButtonAnimator>();
                }
            }
        }

        levelButtonsInitialized = true;
    }

    public void ShowMainMenu()
    {
        TransitionPanels(mainMenuPanel, levelSelectPanel, gamePanel);
    }

    public void ShowLevelSelection()
    {
        TransitionPanels(levelSelectPanel, mainMenuPanel, gamePanel);
        RefreshLevelSelectButtons();
    }

    public void ShowGame()
    {
        TransitionPanels(gamePanel, mainMenuPanel, levelSelectPanel);
    }

    /// <summary>
    /// Smoothly transitions between panels with fade effect
    /// </summary>
    private void TransitionPanels(GameObject showPanel, GameObject hidePanel1, GameObject hidePanel2)
    {
        // Stop any ongoing transition
        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
        }

        transitionCoroutine = StartCoroutine(TransitionCoroutine(showPanel, hidePanel1, hidePanel2));
    }

    private IEnumerator TransitionCoroutine(GameObject showPanel, GameObject hidePanel1, GameObject hidePanel2)
    {
        // Fade out current panels
        float elapsedTime = 0f;
        CanvasGroup hideGroup1 = hidePanel1?.GetComponent<CanvasGroup>();
        CanvasGroup hideGroup2 = hidePanel2?.GetComponent<CanvasGroup>();

        if (hideGroup1 == null && hidePanel1 != null)
            hideGroup1 = hidePanel1.AddComponent<CanvasGroup>();
        if (hideGroup2 == null && hidePanel2 != null)
            hideGroup2 = hidePanel2.AddComponent<CanvasGroup>();

        // Fade out
        while (elapsedTime < panelTransitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / panelTransitionDuration);

            if (hideGroup1 != null)
                hideGroup1.alpha = Mathf.Lerp(1f, 0f, t);
            if (hideGroup2 != null)
                hideGroup2.alpha = Mathf.Lerp(1f, 0f, t);

            yield return null;
        }

        // Deactivate old panels
        if (hidePanel1 != null)
        {
            hidePanel1.SetActive(false);
            if (hideGroup1 != null)
                hideGroup1.alpha = 1f;
        }
        if (hidePanel2 != null)
        {
            hidePanel2.SetActive(false);
            if (hideGroup2 != null)
                hideGroup2.alpha = 1f;
        }

        // Activate new panel
        if (showPanel != null)
        {
            showPanel.SetActive(true);
            CanvasGroup showGroup = showPanel.GetComponent<CanvasGroup>();
            if (showGroup == null)
                showGroup = showPanel.AddComponent<CanvasGroup>();
            showGroup.alpha = 0f;

            // Fade in
            elapsedTime = 0f;
            while (elapsedTime < panelTransitionDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / panelTransitionDuration);
                showGroup.alpha = Mathf.Lerp(0f, 1f, t);
                yield return null;
            }

            showGroup.alpha = 1f;
        }
    }

    public void RefreshLevelSelectButtons()
    {
        if (levelButtons == null)
            return;

        for (int i = 0; i < levelButtons.Length && i < LevelData.TotalLevels; i++)
        {
            int levelNumber = i + 1;
            bool wasLocked = !levelButtons[i].interactable;
            bool isUnlocked = LevelProgressManager.IsLevelUnlocked(levelNumber);

            if (levelButtons[i] != null)
            {
                levelButtons[i].interactable = isUnlocked;

                Image buttonImage = levelButtons[i].GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.color = isUnlocked ? unlockedLevelColor : lockedLevelColor;
                }

                // Play unlock animation if this level just got unlocked
                if (wasLocked && isUnlocked)
                {
                    LevelButtonAnimator animator = levelButtons[i].GetComponent<LevelButtonAnimator>();
                    if (animator != null)
                    {
                        animator.PlayUnlockAnimation();
                    }
                }
            }

            // Update lock icons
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

        ShowGame();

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

