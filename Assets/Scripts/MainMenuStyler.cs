using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Procedurally enhances MainMenuPanel with a rich gradient background,
/// floating rounded color tiles, a frosted center card, waving color palette strip,
/// styled typography, and smooth rounded hover/press buttons.
/// </summary>
public class MainMenuStyler : MonoBehaviour
{
    private class FloatingTile
    {
        public RectTransform Rect;
        public Vector2 BasePos;
        public float Speed;
        public float AmplitudeY;
        public float AmplitudeX;
        public float Phase;
        public float RotSpeed;
        public float BaseRot;
    }

    private class WaveDot
    {
        public RectTransform Rect;
        public Vector2 BasePos;
        public float Phase;
    }

    private readonly List<FloatingTile> floatingTiles = new List<FloatingTile>();
    private readonly List<WaveDot> waveDots = new List<WaveDot>();
    private readonly List<UnityEngine.Object> createdAssets = new List<UnityEngine.Object>();

    private RectTransform titleRect;
    private Vector2 titleBasePos;
    private bool initialized;

    private static readonly Color[] PaletteColors =
    {
        new Color(0.95f, 0.28f, 0.34f, 1f), // Vibrant Red
        new Color(0.24f, 0.54f, 0.98f, 1f), // Vibrant Blue
        new Color(0.22f, 0.80f, 0.48f, 1f), // Vibrant Green
        new Color(0.99f, 0.82f, 0.22f, 1f), // Vibrant Yellow
        new Color(0.64f, 0.36f, 0.96f, 1f)  // Vibrant Purple
    };

    private void Awake()
    {
        BuildStyleOnce();
    }

    public void BuildStyleOnce()
    {
        if (initialized)
            return;

        initialized = true;

        Sprite roundedTileSprite = CreateRoundedSprite(128, 28f);
        Sprite roundedCardSprite = CreateRoundedSprite(128, 26f, sliced: true);
        Sprite roundedButtonSprite = CreateRoundedSprite(128, 28f, sliced: true);
        Sprite bgGradientSprite = CreateBackgroundGradientSprite(256, 256);

        // 1. Style MainMenuPanel background with rich gradient
        Image panelBg = GetComponent<Image>();
        if (panelBg != null)
        {
            panelBg.sprite = bgGradientSprite;
            panelBg.type = Image.Type.Simple;
            panelBg.color = Color.white;
        }

        // 2. Create floating decorative color tiles layer (behind everything)
        GameObject bgLayer = CreateUIObject("MenuDecorLayer", transform);
        StretchFull(bgLayer.GetComponent<RectTransform>());
        bgLayer.transform.SetAsFirstSibling();
        SpawnFloatingTiles(bgLayer.transform, roundedTileSprite);

        // 3. Create sleek dark-glass center card behind title & buttons
        GameObject cardObj = CreateUIObject("MenuCenterCard", transform);
        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = new Vector2(0f, 10f);
        cardRect.sizeDelta = new Vector2(620f, 520f);
        cardObj.transform.SetSiblingIndex(1);

        Image cardImg = cardObj.AddComponent<Image>();
        cardImg.sprite = roundedCardSprite;
        cardImg.type = Image.Type.Sliced;
        cardImg.color = new Color(0.09f, 0.11f, 0.20f, 0.82f);
        cardImg.raycastTarget = false;

        Shadow cardShadow = cardObj.AddComponent<Shadow>();
        cardShadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
        cardShadow.effectDistance = new Vector2(0f, -12f);

        Outline cardOutline = cardObj.AddComponent<Outline>();
        cardOutline.effectColor = new Color(0.58f, 0.48f, 0.98f, 0.35f);
        cardOutline.effectDistance = new Vector2(2f, -2f);

        // 4. Create decorative 5-color waving mini-tile strip
        SpawnColorWaveStrip(transform, roundedTileSprite, new Vector2(0f, 44f));

        // 5. Style existing children: GameTitle, Subtitle, StartButton, ExitButton
        StyleTitle(transform.Find("GameTitle"));
        StyleSubtitle(transform.Find("Subtitle"));
        StyleMenuButton(
            transform.Find("StartButton"),
            roundedButtonSprite,
            position: new Vector2(0f, -46f),
            size: new Vector2(320f, 76f),
            normalColor: new Color(0.49f, 0.35f, 0.96f, 1f),
            hoverColor: new Color(0.59f, 0.47f, 1.00f, 1f),
            pressColor: new Color(0.39f, 0.26f, 0.82f, 1f),
            textColor: Color.white,
            fontSize: 30f
        );
        StyleMenuButton(
            transform.Find("ExitButton"),
            roundedButtonSprite,
            position: new Vector2(0f, -142f),
            size: new Vector2(240f, 58f),
            normalColor: new Color(0.19f, 0.22f, 0.34f, 0.95f),
            hoverColor: new Color(0.84f, 0.29f, 0.37f, 1f),
            pressColor: new Color(0.68f, 0.21f, 0.28f, 1f),
            textColor: new Color(0.92f, 0.94f, 1f, 1f),
            fontSize: 24f
        );
    }

    private void StyleTitle(Transform titleTransform)
    {
        if (titleTransform == null)
            return;

        titleRect = titleTransform.GetComponent<RectTransform>();
        if (titleRect != null)
        {
            titleRect.anchoredPosition = new Vector2(0f, 170f);
            titleRect.sizeDelta = new Vector2(580f, 110f);
            titleBasePos = titleRect.anchoredPosition;
        }

        TMP_Text tmp = titleTransform.GetComponent<TMP_Text>();
        if (tmp != null)
        {
            tmp.text = tmp.text.Trim();
            tmp.fontSize = 62f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.characterSpacing = 5f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableVertexGradient = true;
            tmp.color = Color.white;
            tmp.colorGradient = new VertexGradient(
                new Color(1f, 1f, 1f, 1f),
                new Color(1f, 1f, 1f, 1f),
                new Color(0.76f, 0.72f, 1f, 1f),
                new Color(0.99f, 0.88f, 0.58f, 1f)
            );
        }

        if (titleTransform.GetComponent<Shadow>() == null)
        {
            Shadow shadow = titleTransform.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
            shadow.effectDistance = new Vector2(0f, -4f);
        }
    }

    private void StyleSubtitle(Transform subtitleTransform)
    {
        if (subtitleTransform == null)
            return;

        RectTransform rt = subtitleTransform.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = new Vector2(0f, 102f);
            rt.sizeDelta = new Vector2(540f, 50f);
        }

        TMP_Text tmp = subtitleTransform.GetComponent<TMP_Text>();
        if (tmp != null)
        {
            tmp.text = tmp.text.Trim();
            tmp.fontSize = 23f;
            tmp.characterSpacing = 1.5f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.78f, 0.83f, 0.98f, 0.92f);
        }
    }

    private void StyleMenuButton(
        Transform btnTransform,
        Sprite buttonSprite,
        Vector2 position,
        Vector2 size,
        Color normalColor,
        Color hoverColor,
        Color pressColor,
        Color textColor,
        float fontSize)
    {
        if (btnTransform == null)
            return;

        RectTransform rt = btnTransform.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
        }

        Image img = btnTransform.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = buttonSprite;
            img.type = Image.Type.Sliced;
            img.color = normalColor;
        }

        Button btn = btnTransform.GetComponent<Button>();
        if (btn != null)
        {
            btn.transition = Selectable.Transition.None;
        }

        if (btnTransform.GetComponent<Shadow>() == null)
        {
            Shadow shadow = btnTransform.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.38f);
            shadow.effectDistance = new Vector2(0f, -6f);
        }

        TMP_Text tmp = btnTransform.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            tmp.text = tmp.text.Trim();
            tmp.color = textColor;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.characterSpacing = 2.5f;
            tmp.alignment = TextAlignmentOptions.Center;
        }

        MenuButtonHoverEffect hover = btnTransform.GetComponent<MenuButtonHoverEffect>();
        if (hover == null)
        {
            hover = btnTransform.gameObject.AddComponent<MenuButtonHoverEffect>();
        }
        hover.Configure(normalColor, hoverColor, pressColor);
    }

    private void SpawnColorWaveStrip(Transform parent, Sprite tileSprite, Vector2 centerPos)
    {
        GameObject strip = CreateUIObject("ColorWaveStrip", parent);
        RectTransform stripRt = strip.GetComponent<RectTransform>();
        stripRt.anchorMin = new Vector2(0.5f, 0.5f);
        stripRt.anchorMax = new Vector2(0.5f, 0.5f);
        stripRt.pivot = new Vector2(0.5f, 0.5f);
        stripRt.anchoredPosition = centerPos;
        stripRt.sizeDelta = new Vector2(260f, 40f);

        float spacing = 44f;
        int count = PaletteColors.Length;

        for (int i = 0; i < count; i++)
        {
            GameObject dot = CreateUIObject($"PaletteDot_{i}", strip.transform);
            RectTransform rt = dot.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            float x = (i - (count - 1) * 0.5f) * spacing;
            rt.anchoredPosition = new Vector2(x, 0f);
            rt.sizeDelta = new Vector2(26f, 26f);

            Image img = dot.AddComponent<Image>();
            img.sprite = tileSprite;
            img.type = Image.Type.Simple;
            img.color = PaletteColors[i];
            img.raycastTarget = false;

            Shadow shadow = dot.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -3f);

            waveDots.Add(new WaveDot
            {
                Rect = rt,
                BasePos = rt.anchoredPosition,
                Phase = i * 0.65f
            });
        }
    }

    private void SpawnFloatingTiles(Transform parent, Sprite tileSprite)
    {
        // Deterministic artistic placement around the edges so they frame the center card nicely
        Vector2[] positions =
        {
            new Vector2(-760f,  340f),
            new Vector2(-560f,  170f),
            new Vector2(-790f,  -50f),
            new Vector2(-530f, -260f),
            new Vector2(-690f, -390f),
            new Vector2(-340f,  380f),
            new Vector2( 360f,  390f),
            new Vector2( 760f,  330f),
            new Vector2( 560f,  150f),
            new Vector2( 800f,  -60f),
            new Vector2( 540f, -250f),
            new Vector2( 710f, -380f),
            new Vector2(-260f, -390f),
            new Vector2( 280f, -380f)
        };

        float[] sizes = { 84f, 62f, 96f, 70f, 56f, 64f, 58f, 88f, 66f, 92f, 74f, 54f, 60f, 68f };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject tile = CreateUIObject($"DecorTile_{i}", parent);
            RectTransform rt = tile.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = positions[i];
            float size = sizes[i % sizes.Length];
            rt.sizeDelta = new Vector2(size, size);

            float baseRot = (i * 27f) % 45f - 22.5f;
            rt.localRotation = Quaternion.Euler(0f, 0f, baseRot);

            Image img = tile.AddComponent<Image>();
            img.sprite = tileSprite;
            img.type = Image.Type.Simple;
            Color c = PaletteColors[i % PaletteColors.Length];
            c.a = (i % 2 == 0) ? 0.22f : 0.15f;
            img.color = c;
            img.raycastTarget = false;

            floatingTiles.Add(new FloatingTile
            {
                Rect = rt,
                BasePos = positions[i],
                Speed = 0.75f + (i % 4) * 0.22f,
                AmplitudeY = 14f + (i % 3) * 6f,
                AmplitudeX = 8f + (i % 2) * 5f,
                Phase = i * 0.9f,
                RotSpeed = (i % 2 == 0 ? 1f : -1f) * (6f + (i % 3) * 3f),
                BaseRot = baseRot
            });
        }
    }

    private void Update()
    {
        float t = Time.unscaledTime;

        if (titleRect != null)
        {
            float yOffset = Mathf.Sin(t * 1.6f) * 5f;
            titleRect.anchoredPosition = new Vector2(titleBasePos.x, titleBasePos.y + yOffset);
        }

        for (int i = 0; i < waveDots.Count; i++)
        {
            WaveDot dot = waveDots[i];
            if (dot.Rect == null) continue;
            float y = Mathf.Sin(t * 3.0f - dot.Phase) * 6f;
            dot.Rect.anchoredPosition = new Vector2(dot.BasePos.x, dot.BasePos.y + y);
        }

        for (int i = 0; i < floatingTiles.Count; i++)
        {
            FloatingTile ft = floatingTiles[i];
            if (ft.Rect == null) continue;

            float x = ft.BasePos.x + Mathf.Cos(t * ft.Speed * 0.7f + ft.Phase) * ft.AmplitudeX;
            float y = ft.BasePos.y + Mathf.Sin(t * ft.Speed + ft.Phase) * ft.AmplitudeY;
            ft.Rect.anchoredPosition = new Vector2(x, y);

            float angle = ft.BaseRot + Mathf.Sin(t * 0.6f + ft.Phase) * ft.RotSpeed;
            ft.Rect.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        return obj;
    }

    private void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private Sprite CreateBackgroundGradientSprite(int width, int height)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color topColor = new Color(0.08f, 0.10f, 0.21f, 1f);     // Deep Midnight Blue
        Color bottomColor = new Color(0.15f, 0.11f, 0.28f, 1f);  // Deep Twilight Purple
        Color glowColor = new Color(0.32f, 0.22f, 0.60f, 1f);    // Soft Center Glow

        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        {
            float v = (float)y / (height - 1);
            Color vertical = Color.Lerp(bottomColor, topColor, v);

            for (int x = 0; x < width; x++)
            {
                float u = (float)x / (width - 1);
                float dx = (u - 0.5f) * 1.4f;
                float dy = (v - 0.52f) * 1.4f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float glow = Mathf.Clamp01(1f - dist);
                glow = glow * glow * 0.35f;

                Color finalColor = Color.Lerp(vertical, glowColor, glow);
                pixels[y * width + x] = finalColor;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
        createdAssets.Add(tex);
        createdAssets.Add(sprite);
        return sprite;
    }

    private Sprite CreateRoundedSprite(int size, float cornerRadius, bool sliced = false)
    {
        float radius = Mathf.Clamp(cornerRadius, 0f, (size * 0.5f) - 2f);
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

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
                float signedDist = Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(dx, dy), 0f) - radius;
                float alpha = Mathf.Clamp01(0.5f - signedDist);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        Vector4 border = sliced ? new Vector4(radius + 2f, radius + 2f, radius + 2f, radius + 2f) : Vector4.zero;
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        createdAssets.Add(tex);
        createdAssets.Add(sprite);
        return sprite;
    }

    private void OnDestroy()
    {
        for (int i = 0; i < createdAssets.Count; i++)
        {
            if (createdAssets[i] != null)
            {
                Destroy(createdAssets[i]);
            }
        }
        createdAssets.Clear();
    }
}

/// <summary>
/// Smooth scale and color hover/press feedback for main menu buttons.
/// </summary>
public class MenuButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    private Image targetImage;
    private Color normalColor = Color.white;
    private Color hoverColor = Color.white;
    private Color pressColor = Color.white;

    private bool isHovered;
    private bool isPressed;

    private Vector3 targetScale = Vector3.one;
    private Color targetColor = Color.white;

    private const float LerpSpeed = 14f;

    public void Configure(Color normal, Color hover, Color press)
    {
        normalColor = normal;
        hoverColor = hover;
        pressColor = press;
        targetImage = GetComponent<Image>();
        ResetState();
    }

    private void OnEnable()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();
        ResetState();
    }

    private void ResetState()
    {
        isHovered = false;
        isPressed = false;
        targetScale = Vector3.one;
        targetColor = normalColor;
        transform.localScale = Vector3.one;
        if (targetImage != null)
            targetImage.color = normalColor;
    }

    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime * LerpSpeed, 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, dt);
        if (targetImage != null)
        {
            targetImage.color = Color.Lerp(targetImage.color, targetColor, dt);
        }
    }

    private void UpdateTargets()
    {
        if (isPressed)
        {
            targetScale = Vector3.one * 0.96f;
            targetColor = pressColor;
        }
        else if (isHovered)
        {
            targetScale = Vector3.one * 1.06f;
            targetColor = hoverColor;
        }
        else
        {
            targetScale = Vector3.one;
            targetColor = normalColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        UpdateTargets();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
        UpdateTargets();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        UpdateTargets();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        UpdateTargets();
    }
}
