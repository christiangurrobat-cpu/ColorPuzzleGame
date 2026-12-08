using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Handles smooth wave-like animations for level selection buttons.
/// Each button has a unique animation offset to create a wave effect.
/// </summary>
public class LevelButtonAnimator : MonoBehaviour
{
    [Header("Wave Animation Settings")]
    [SerializeField] private float floatingSpeed = 2f;           // Speed of the floating motion
    [SerializeField] private float floatingHeight = 15f;         // Height of the floating motion
    [SerializeField] private float waveDelay = 0.1f;             // Delay between each button's animation start

    [Header("Hover Animation Settings")]
    [SerializeField] private float hoverScale = 1.15f;           // Scale when hovering
    [SerializeField] private float hoverAnimationDuration = 0.2f;// Time to scale to hover state

    [Header("Unlock Animation Settings")]
    [SerializeField] private float unlockScalePulse = 1.2f;      // Max scale during unlock pulse
    [SerializeField] private float unlockAnimationDuration = 0.6f;// Duration of unlock pulse animation

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private float animationStartTime;
    private bool isHovering = false;
    private int buttonIndex = 0;
    private CanvasGroup canvasGroup;
    private Button button;

    private Coroutine hoverCoroutine;
    private Coroutine unlockCoroutine;

    private void OnEnable()
    {
        // Get the button index from the parent container to calculate wave offset
        Transform parent = transform.parent;
        if (parent != null)
        {
            buttonIndex = transform.GetSiblingIndex();
        }

        originalPosition = GetComponent<RectTransform>().anchoredPosition;
        originalScale = transform.localScale;
        animationStartTime = Time.time + (buttonIndex * waveDelay);

        // Get canvas group for fade effects (if needed)
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Get button component for hover detection
        button = GetComponent<Button>();
        if (button != null)
        {
            // Add event trigger for hover
            EventTrigger trigger = GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = gameObject.AddComponent<EventTrigger>();
            }

            // We'll use pointer enter/exit events from EventTrigger in OnEnable
            SetupEventTriggers();
        }

        // Start with the button at its original position
        StopAllCoroutines();
    }

    private void SetupEventTriggers()
    {
        EventTrigger trigger = GetComponent<EventTrigger>();
        if (trigger == null) return;

        // Remove existing entries to avoid duplicates
        trigger.triggers.Clear();

        // Pointer Enter Event
        EventTrigger.Entry pointerEnterEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        pointerEnterEntry.callback.AddListener((eventData) => OnPointerEnter());
        trigger.triggers.Add(pointerEnterEntry);

        // Pointer Exit Event
        EventTrigger.Entry pointerExitEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit
        };
        pointerExitEntry.callback.AddListener((eventData) => OnPointerExit());
        trigger.triggers.Add(pointerExitEntry);
    }

    private void Update()
    {
        // Apply floating wave animation continuously
        if (!isHovering)
        {
            ApplyFloatingAnimation();
        }
    }

    private void ApplyFloatingAnimation()
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        float elapsedTime = Time.time - animationStartTime;

        // Create smooth sine wave motion
        float verticalOffset = Mathf.Sin(elapsedTime * floatingSpeed) * floatingHeight;

        Vector3 newPosition = originalPosition;
        newPosition.y += verticalOffset;

        rectTransform.anchoredPosition = newPosition;
    }

    private void OnPointerEnter()
    {
        if (!button.interactable) return; // Don't animate locked buttons

        isHovering = true;

        // Stop any ongoing coroutines
        if (hoverCoroutine != null)
        {
            StopCoroutine(hoverCoroutine);
        }

        hoverCoroutine = StartCoroutine(ScaleToHover(hoverScale, hoverAnimationDuration));
    }

    private void OnPointerExit()
    {
        if (!button.interactable) return;

        isHovering = false;

        // Stop any ongoing coroutines
        if (hoverCoroutine != null)
        {
            StopCoroutine(hoverCoroutine);
        }

        hoverCoroutine = StartCoroutine(ScaleToNormal(hoverAnimationDuration));
    }

    private IEnumerator ScaleToHover(float targetScale, float duration)
    {
        float elapsedTime = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 endScale = originalScale * targetScale;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);

            // Use smooth easing
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        transform.localScale = endScale;
    }

    private IEnumerator ScaleToNormal(float duration)
    {
        float elapsedTime = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 endScale = originalScale;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);

            // Use smooth easing
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        transform.localScale = endScale;
    }

    /// <summary>
    /// Call this method when a level is unlocked to play a satisfying unlock animation
    /// </summary>
    public void PlayUnlockAnimation()
    {
        if (unlockCoroutine != null)
        {
            StopCoroutine(unlockCoroutine);
        }

        unlockCoroutine = StartCoroutine(UnlockPulseAnimation());
    }

    private IEnumerator UnlockPulseAnimation()
    {
        float elapsedTime = 0f;
        Vector3 startScale = originalScale;
        Vector3 maxScale = originalScale * unlockScalePulse;

        // Scale up
        while (elapsedTime < unlockAnimationDuration / 2f)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / (unlockAnimationDuration / 2f));
            t = Mathf.SmoothStep(0f, 1f, t);
            transform.localScale = Vector3.Lerp(startScale, maxScale, t);
            yield return null;
        }

        // Scale back down
        elapsedTime = 0f;
        while (elapsedTime < unlockAnimationDuration / 2f)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / (unlockAnimationDuration / 2f));
            t = Mathf.SmoothStep(0f, 1f, t);
            transform.localScale = Vector3.Lerp(maxScale, startScale, t);
            yield return null;
        }

        transform.localScale = startScale;
    }

    /// <summary>
    /// Reset the animation state when re-enabling the button
    /// </summary>
    public void ResetAnimation()
    {
        StopAllCoroutines();
        isHovering = false;
        transform.localScale = originalScale;
        animationStartTime = Time.time + (buttonIndex * waveDelay);
    }
}
