using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;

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

    [Header("Auto Grid Layout (for 10 Levels)")]
    [SerializeField] private bool autoArrangeGrid = true;
    [SerializeField] private int gridColumns = 2;
    [SerializeField] private float gridHorizontalSpacing = 320f;
    [SerializeField] private float gridVerticalSpacing = 84f;
    [SerializeField] private float gridStartY = 128f;
    [SerializeField] private Vector2 gridButtonSize = new Vector2(280f, 66f);

    private bool levelButtonsInitialized;
    private Coroutine transitionCoroutine;

    void Start()
    {
        SetupMainMenuStyle();
        SetupLevelButtonsOnce();
        SetupLevelSelectAndGameStyles();
        ShowMainMenu();
    }

    private void SetupMainMenuStyle()
    {
        if (mainMenuPanel == null)
            return;

        MainMenuStyler styler = mainMenuPanel.GetComponent<MainMenuStyler>();
        if (styler == null)
        {
            styler = mainMenuPanel.AddComponent<MainMenuStyler>();
        }
        styler.BuildStyleOnce();
    }

    private void SetupLevelSelectAndGameStyles()
    {
        if (levelSelectPanel != null)
        {
            LevelSelectStyler levelStyler = levelSelectPanel.GetComponent<LevelSelectStyler>();
            if (levelStyler == null)
            {
                levelStyler = levelSelectPanel.AddComponent<LevelSelectStyler>();
            }
            levelStyler.BuildStyleOnce(levelButtons);
        }

        if (gamePanel != null)
        {
            GamePanelStyler gameStyler = gamePanel.GetComponent<GamePanelStyler>();
            if (gameStyler == null)
            {
                gameStyler = gamePanel.AddComponent<GamePanelStyler>();
            }
            gameStyler.BuildStyleOnce(puzzleManager);
        }
    }

    private void SetupLevelButtonsOnce()
    {
        if (levelButtonsInitialized)
            return;

        EnsureAllLevelButtonsExist();

        if (autoArrangeGrid)
        {
            ArrangeLevelButtonsInGrid();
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

    /// <summary>
    /// Clones missing level buttons (e.g. Level 5-10) from an existing template button
    /// so all levels in LevelData.TotalLevels are visible in Level Select.
    /// </summary>
    private void EnsureAllLevelButtonsExist()
    {
        if (levelButtons == null || levelButtons.Length == 0)
        {
            Debug.LogWarning("UIManager: No level buttons assigned in the Inspector.");
            return;
        }

        if (levelButtons.Length >= LevelData.TotalLevels)
            return;

        // Prefer a template button that already has a LockIcon child (e.g. Level4Button)
        Button templateButton = null;
        for (int i = levelButtons.Length - 1; i >= 0; i--)
        {
            if (levelButtons[i] == null)
                continue;

            if (templateButton == null)
                templateButton = levelButtons[i];

            if (levelButtons[i].transform.Find("LockIcon") != null)
            {
                templateButton = levelButtons[i];
                break;
            }
        }

        if (templateButton == null)
            return;

        List<Button> buttonsList = new List<Button>(levelButtons);
        List<GameObject> locksList = lockIcons != null
            ? new List<GameObject>(lockIcons)
            : new List<GameObject>();

        while (locksList.Count < buttonsList.Count)
        {
            locksList.Add(null);
        }

        Transform parent = templateButton.transform.parent;

        for (int i = buttonsList.Count; i < LevelData.TotalLevels; i++)
        {
            int levelNumber = i + 1;
            Button newButton = Instantiate(templateButton, parent);
            newButton.name = $"Level{levelNumber}Button";
            newButton.onClick.RemoveAllListeners();

            // Update button label
            TMP_Text tmpLabel = newButton.GetComponentInChildren<TMP_Text>(true);
            if (tmpLabel != null)
            {
                tmpLabel.text = $"Level {levelNumber}";
            }
            else
            {
                Text legacyLabel = newButton.GetComponentInChildren<Text>(true);
                if (legacyLabel != null)
                {
                    legacyLabel.text = $"Level {levelNumber}";
                }
            }

            // Locate LockIcon child on cloned button
            Transform lockTransform = newButton.transform.Find("LockIcon");
            GameObject lockObj = lockTransform != null ? lockTransform.gameObject : null;

            buttonsList.Add(newButton);
            locksList.Add(lockObj);
        }

        levelButtons = buttonsList.ToArray();
        lockIcons = locksList.ToArray();
    }

    /// <summary>
    /// Arranges all level buttons into a centered grid so all 10 levels fit cleanly on screen.
    /// </summary>
    private void ArrangeLevelButtonsInGrid()
    {
        if (levelButtons == null || levelButtons.Length == 0)
            return;

        int cols = Mathf.Max(1, gridColumns);
        int count = Mathf.Min(levelButtons.Length, LevelData.TotalLevels);

        for (int i = 0; i < count; i++)
        {
            if (levelButtons[i] == null)
                continue;

            RectTransform rt = levelButtons[i].GetComponent<RectTransform>();
            if (rt == null)
                continue;

            int row = i / cols;
            int col = i % cols;

            float xOffset = (col - (cols - 1) * 0.5f) * gridHorizontalSpacing;
            float yOffset = gridStartY - (row * gridVerticalSpacing);

            rt.sizeDelta = gridButtonSize;
            rt.anchoredPosition = new Vector2(xOffset, yOffset);
        }
    }

    public void ShowMainMenu()
    {
        TransitionPanels(mainMenuPanel, levelSelectPanel, gamePanel);
    }

    public void ShowLevelSelection()
    {
        TransitionPanels(levelSelectPanel, mainMenuPanel, gamePanel, RefreshLevelSelectButtons);
    }

    public void ShowGame()
    {
        TransitionPanels(gamePanel, mainMenuPanel, levelSelectPanel);
    }

    /// <summary>
    /// Smoothly transitions between panels with fade effect
    /// </summary>
    private void TransitionPanels(GameObject showPanel, GameObject hidePanel1, GameObject hidePanel2, Action onShowActivated = null)
    {
        // Stop any ongoing transition
        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
        }

        transitionCoroutine = StartCoroutine(TransitionCoroutine(showPanel, hidePanel1, hidePanel2, onShowActivated));
    }

    private IEnumerator TransitionCoroutine(GameObject showPanel, GameObject hidePanel1, GameObject hidePanel2, Action onShowActivated = null)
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
            onShowActivated?.Invoke();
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
            if (levelButtons[i] == null)
                continue;

            int levelNumber = i + 1;
            bool wasLocked = !levelButtons[i].interactable;
            bool isUnlocked = LevelProgressManager.IsLevelUnlocked(levelNumber);

            levelButtons[i].interactable = isUnlocked;

            Image buttonImage = levelButtons[i].GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.color = isUnlocked ? unlockedLevelColor : lockedLevelColor;
            }

            // Play unlock animation if this level just got unlocked
            if (wasLocked && isUnlocked && levelButtons[i].gameObject.activeInHierarchy)
            {
                LevelButtonAnimator animator = levelButtons[i].GetComponent<LevelButtonAnimator>();
                if (animator != null)
                {
                    animator.PlayUnlockAnimation();
                }
            }

            // Update lock icons
            if (lockIcons != null && i < lockIcons.Length && lockIcons[i] != null)
            {
                // Safety check: never deactivate the level button itself
                if (lockIcons[i] != levelButtons[i].gameObject)
                {
                    lockIcons[i].SetActive(!isUnlocked);
                }
                else
                {
                    Debug.LogWarning($"UIManager: Lock Icons Element {i} is assigned to the Button instead of its child LockIcon!");
                }
            }
        }

        if (levelSelectPanel != null)
        {
            LevelSelectStyler levelStyler = levelSelectPanel.GetComponent<LevelSelectStyler>();
            if (levelStyler != null)
            {
                levelStyler.RefreshStars(levelButtons);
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

