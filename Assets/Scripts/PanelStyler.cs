using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Shared procedural sprite helpers for a cohesive rounded dark-glass UI theme.
/// </summary>
public static class UIThemeSprites
{
    public static Sprite CreateBackgroundGradientSprite(int width, int height, List<UnityEngine.Object> tracker)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color topColor = new Color(0.08f, 0.10f, 0.21f, 1f);
        Color bottomColor = new Color(0.15f, 0.11f, 0.28f, 1f);
        Color glowColor = new Color(0.30f, 0.21f, 0.56f, 1f);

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
                glow = glow * glow * 0.30f;

                pixels[y * width + x] = Color.Lerp(vertical, glowColor, glow);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
        tracker?.Add(tex);
        tracker?.Add(sprite);
        return sprite;
    }

    public static Sprite CreateRoundedSprite(int size, float cornerRadius, bool sliced, List<UnityEngine.Object> tracker)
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
        tracker?.Add(tex);
        tracker?.Add(sprite);
        return sprite;
    }

    /// <summary>
    /// Generates a crisp, anti-aliased 5-pointed star sprite procedurally.
    /// </summary>
    public static Sprite CreateStarSprite(int size, List<UnityEngine.Object> tracker)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float outerR = size * 0.45f;
        float innerR = outerR * 0.42f;
        float cx = (size - 1) * 0.5f;
        float cy = (size - 1) * 0.5f;

        Vector2[] pts = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float angle = Mathf.PI * 0.5f + i * (Mathf.PI / 5f);
            float r = (i % 2 == 0) ? outerR : innerR;
            pts[i] = new Vector2(cx + Mathf.Cos(angle) * r, cy + Mathf.Sin(angle) * r);
        }

        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x, y);
                bool inside = IsPointInPolygon(p, pts);
                float minDist = float.MaxValue;

                for (int i = 0; i < 10; i++)
                {
                    Vector2 a = pts[i];
                    Vector2 b = pts[(i + 1) % 10];
                    float d = DistancePointToSegment(p, a, b);
                    if (d < minDist) minDist = d;
                }

                float signedDist = inside ? -minDist : minDist;
                float alpha = Mathf.Clamp01(0.5f - signedDist);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        tracker?.Add(tex);
        tracker?.Add(sprite);
        return sprite;
    }

    private static bool IsPointInPolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        int n = poly.Length;
        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
            {
                inside = !inside;
            }
        }
        return inside;
    }

    private static float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float lenSq = ab.sqrMagnitude;
        if (lenSq < 1e-6f) return Vector2.Distance(p, a);
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
        return Vector2.Distance(p, a + t * ab);
    }

    public static void StyleActionButton(
        Transform btnTransform,
        Sprite roundedSprite,
        Color normalColor,
        Color hoverColor,
        Color pressColor,
        Color textColor,
        float fontSize = 0f)
    {
        if (btnTransform == null)
            return;

        Image img = btnTransform.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = roundedSprite;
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
            shadow.effectDistance = new Vector2(0f, -5f);
        }

        TMP_Text tmp = btnTransform.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            tmp.text = tmp.text.Trim();
            tmp.color = textColor;
            tmp.fontStyle = FontStyles.Bold;
            tmp.characterSpacing = 1.5f;
            if (fontSize > 0f)
                tmp.fontSize = fontSize;
        }
        else
        {
            Text legacyText = btnTransform.GetComponentInChildren<Text>(true);
            if (legacyText != null)
            {
                legacyText.text = legacyText.text.Trim();
                legacyText.color = textColor;
                legacyText.fontStyle = FontStyle.Bold;
                if (fontSize > 0f)
                    legacyText.fontSize = Mathf.RoundToInt(fontSize);
            }
        }

        MenuButtonHoverEffect hover = btnTransform.GetComponent<MenuButtonHoverEffect>();
        if (hover == null)
        {
            hover = btnTransform.gameObject.AddComponent<MenuButtonHoverEffect>();
        }
        hover.Configure(normalColor, hoverColor, pressColor);
    }
}

/// <summary>
/// Styles LevelSelectPanel with the matching twilight gradient, subtle floating side tiles,
/// dark-glass center card, rounded level buttons, and polished Back / Reset buttons.
/// </summary>
public class LevelSelectStyler : MonoBehaviour
{
    private class FloatingTile
    {
        public RectTransform Rect;
        public Vector2 BasePos;
        public float Speed;
        public float AmplitudeY;
        public float Phase;
        public float BaseRot;
    }

    private readonly List<FloatingTile> floatingTiles = new List<FloatingTile>();
    private readonly List<UnityEngine.Object> createdAssets = new List<UnityEngine.Object>();
    private readonly List<Image[]> buttonStarImages = new List<Image[]>();
    private TMP_Text totalStarsText;
    private bool initialized;

    private static readonly Color StarEarnedColor = new Color(1f, 0.84f, 0.22f, 1f);
    private static readonly Color StarEmptyColor = new Color(0.22f, 0.25f, 0.38f, 0.75f);

    private static readonly Color[] PaletteColors =
    {
        new Color(0.95f, 0.28f, 0.34f, 1f),
        new Color(0.24f, 0.54f, 0.98f, 1f),
        new Color(0.22f, 0.80f, 0.48f, 1f),
        new Color(0.99f, 0.82f, 0.22f, 1f),
        new Color(0.64f, 0.36f, 0.96f, 1f)
    };

    public void BuildStyleOnce(Button[] levelButtons)
    {
        if (initialized)
            return;

        initialized = true;

        Sprite bgGradient = UIThemeSprites.CreateBackgroundGradientSprite(256, 256, createdAssets);
        Sprite roundedTile = UIThemeSprites.CreateRoundedSprite(128, 28f, false, createdAssets);
        Sprite roundedCard = UIThemeSprites.CreateRoundedSprite(128, 26f, true, createdAssets);
        Sprite roundedButton = UIThemeSprites.CreateRoundedSprite(128, 22f, true, createdAssets);
        Sprite starSprite = UIThemeSprites.CreateStarSprite(96, createdAssets);

        // 1. Panel gradient background
        Image panelBg = GetComponent<Image>();
        if (panelBg != null)
        {
            panelBg.sprite = bgGradient;
            panelBg.type = Image.Type.Simple;
            panelBg.color = Color.white;
        }

        // 2. Subtle floating tiles along the left & right edges
        GameObject decorLayer = new GameObject("LevelSelectDecorLayer", typeof(RectTransform));
        decorLayer.transform.SetParent(transform, false);
        RectTransform decorRt = decorLayer.GetComponent<RectTransform>();
        decorRt.anchorMin = Vector2.zero;
        decorRt.anchorMax = Vector2.one;
        decorRt.offsetMin = Vector2.zero;
        decorRt.offsetMax = Vector2.zero;
        decorLayer.transform.SetAsFirstSibling();
        SpawnSideDecorTiles(decorLayer.transform, roundedTile);

        // 3. Dark-glass center card behind title, 2x5 grid, and bottom buttons
        GameObject cardObj = new GameObject("LevelSelectCard", typeof(RectTransform));
        cardObj.transform.SetParent(transform, false);
        RectTransform cardRt = cardObj.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.pivot = new Vector2(0.5f, 0.5f);
        cardRt.anchoredPosition = new Vector2(0f, -20f);
        cardRt.sizeDelta = new Vector2(720f, 740f);
        cardObj.transform.SetSiblingIndex(1);

        Image cardImg = cardObj.AddComponent<Image>();
        cardImg.sprite = roundedCard;
        cardImg.type = Image.Type.Sliced;
        cardImg.color = new Color(0.09f, 0.11f, 0.20f, 0.82f);
        cardImg.raycastTarget = false;

        Shadow cardShadow = cardObj.AddComponent<Shadow>();
        cardShadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
        cardShadow.effectDistance = new Vector2(0f, -12f);

        Outline cardOutline = cardObj.AddComponent<Outline>();
        cardOutline.effectColor = new Color(0.58f, 0.48f, 0.98f, 0.32f);
        cardOutline.effectDistance = new Vector2(2f, -2f);

        // 4. Style title
        Transform titleTransform = transform.Find("SelectLevelTitle");
        if (titleTransform != null)
        {
            RectTransform rt = titleTransform.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(0f, 275f);
            }

            TMP_Text tmp = titleTransform.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.text = tmp.text.Trim();
                tmp.fontSize = 50f;
                tmp.fontStyle = FontStyles.Bold;
                tmp.characterSpacing = 4f;
                tmp.enableVertexGradient = true;
                tmp.color = Color.white;
                tmp.colorGradient = new VertexGradient(
                    Color.white,
                    Color.white,
                    new Color(0.76f, 0.72f, 1f, 1f),
                    new Color(0.99f, 0.88f, 0.58f, 1f)
                );

                // Create total stars summary right below the title
                CreateTotalStarsSummary(tmp);
            }

            if (titleTransform.GetComponent<Shadow>() == null)
            {
                Shadow shadow = titleTransform.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
                shadow.effectDistance = new Vector2(0f, -4f);
            }
        }

        // 5. Round corners, add soft shadow, and attach 3 stars to all level buttons
        buttonStarImages.Clear();
        if (levelButtons != null)
        {
            for (int i = 0; i < levelButtons.Length; i++)
            {
                if (levelButtons[i] == null)
                {
                    buttonStarImages.Add(null);
                    continue;
                }

                Image btnImg = levelButtons[i].GetComponent<Image>();
                if (btnImg != null)
                {
                    btnImg.sprite = roundedButton;
                    btnImg.type = Image.Type.Sliced;
                }

                if (levelButtons[i].GetComponent<Shadow>() == null)
                {
                    Shadow shadow = levelButtons[i].gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
                    shadow.effectDistance = new Vector2(0f, -5f);
                }

                TMP_Text label = levelButtons[i].GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    label.fontStyle = FontStyles.Bold;
                    label.characterSpacing = 1.5f;
                    label.rectTransform.anchoredPosition = new Vector2(0f, 10f);
                }

                buttonStarImages.Add(CreateButtonStars(levelButtons[i].transform, starSprite));
            }
        }

        RefreshStars(levelButtons);

        // 6. Place BackButton & ResetProgressButton cleanly side-by-side at bottom of card
        Transform backBtn = transform.Find("BackButton");
        if (backBtn != null)
        {
            RectTransform rt = backBtn.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(-145f, -315f);
                rt.sizeDelta = new Vector2(220f, 58f);
            }

            UIThemeSprites.StyleActionButton(
                backBtn,
                roundedButton,
                normalColor: new Color(0.19f, 0.22f, 0.34f, 0.96f),
                hoverColor: new Color(0.28f, 0.33f, 0.49f, 1f),
                pressColor: new Color(0.14f, 0.16f, 0.26f, 1f),
                textColor: new Color(0.94f, 0.96f, 1f, 1f),
                fontSize: 22f
            );
        }

        Transform resetBtn = transform.Find("ResetProgressButton");
        if (resetBtn != null)
        {
            RectTransform rt = resetBtn.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(130f, -315f);
                rt.sizeDelta = new Vector2(270f, 58f);
            }

            UIThemeSprites.StyleActionButton(
                resetBtn,
                roundedButton,
                normalColor: new Color(0.32f, 0.16f, 0.24f, 0.95f),
                hoverColor: new Color(0.84f, 0.29f, 0.37f, 1f),
                pressColor: new Color(0.64f, 0.20f, 0.27f, 1f),
                textColor: new Color(1f, 0.92f, 0.94f, 1f),
                fontSize: 20f
            );
        }
    }

    private void CreateTotalStarsSummary(TMP_Text referenceTmp)
    {
        GameObject obj = new GameObject("TotalStarsText", typeof(RectTransform));
        obj.transform.SetParent(transform, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 212f);
        rt.sizeDelta = new Vector2(360f, 40f);

        totalStarsText = obj.AddComponent<TextMeshProUGUI>();
        if (referenceTmp != null && referenceTmp.font != null)
        {
            totalStarsText.font = referenceTmp.font;
        }
        totalStarsText.fontSize = 24f;
        totalStarsText.fontStyle = FontStyles.Bold;
        totalStarsText.alignment = TextAlignmentOptions.Center;
        totalStarsText.color = StarEarnedColor;
        totalStarsText.characterSpacing = 2f;
        totalStarsText.raycastTarget = false;

        Shadow shadow = obj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
        shadow.effectDistance = new Vector2(0f, -2f);
    }

    private Image[] CreateButtonStars(Transform buttonTransform, Sprite starSprite)
    {
        GameObject row = new GameObject("StarsRow", typeof(RectTransform));
        row.transform.SetParent(buttonTransform, false);
        RectTransform rowRt = row.GetComponent<RectTransform>();
        rowRt.anchorMin = new Vector2(0.5f, 0.5f);
        rowRt.anchorMax = new Vector2(0.5f, 0.5f);
        rowRt.pivot = new Vector2(0.5f, 0.5f);
        rowRt.anchoredPosition = new Vector2(0f, -16f);
        rowRt.sizeDelta = new Vector2(80f, 22f);

        Image[] stars = new Image[3];
        for (int s = 0; s < 3; s++)
        {
            GameObject starObj = new GameObject($"Star_{s}", typeof(RectTransform));
            starObj.transform.SetParent(row.transform, false);
            RectTransform rt = starObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2((s - 1) * 22f, 0f);
            rt.sizeDelta = new Vector2(18f, 18f);

            Image img = starObj.AddComponent<Image>();
            img.sprite = starSprite;
            img.type = Image.Type.Simple;
            img.color = StarEmptyColor;
            img.raycastTarget = false;
            stars[s] = img;
        }

        return stars;
    }

    public void RefreshStars(Button[] levelButtons)
    {
        if (totalStarsText != null)
        {
            int total = LevelProgressManager.GetTotalStars();
            int maxTotal = LevelData.TotalLevels * 3;
            totalStarsText.text = $"STARS: {total} / {maxTotal}";
        }

        for (int i = 0; i < buttonStarImages.Count; i++)
        {
            Image[] stars = buttonStarImages[i];
            if (stars == null) continue;

            int levelNumber = i + 1;
            bool isUnlocked = LevelProgressManager.IsLevelUnlocked(levelNumber);
            int earned = LevelProgressManager.GetLevelStars(levelNumber);

            for (int s = 0; s < stars.Length; s++)
            {
                if (stars[s] == null) continue;
                stars[s].gameObject.SetActive(isUnlocked);
                stars[s].color = (s < earned) ? StarEarnedColor : StarEmptyColor;
            }
        }
    }

    private void SpawnSideDecorTiles(Transform parent, Sprite tileSprite)
    {
        Vector2[] positions =
        {
            new Vector2(-740f,  300f),
            new Vector2(-620f,   40f),
            new Vector2(-760f, -240f),
            new Vector2(-580f, -370f),
            new Vector2( 740f,  290f),
            new Vector2( 630f,   20f),
            new Vector2( 770f, -230f),
            new Vector2( 590f, -360f)
        };

        float[] sizes = { 78f, 60f, 88f, 54f, 82f, 64f, 84f, 56f };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject tile = new GameObject($"LevelDecorTile_{i}", typeof(RectTransform));
            tile.transform.SetParent(parent, false);
            RectTransform rt = tile.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = positions[i];
            float size = sizes[i % sizes.Length];
            rt.sizeDelta = new Vector2(size, size);

            float baseRot = (i * 23f) % 40f - 20f;
            rt.localRotation = Quaternion.Euler(0f, 0f, baseRot);

            Image img = tile.AddComponent<Image>();
            img.sprite = tileSprite;
            img.type = Image.Type.Simple;
            Color c = PaletteColors[i % PaletteColors.Length];
            c.a = 0.16f;
            img.color = c;
            img.raycastTarget = false;

            floatingTiles.Add(new FloatingTile
            {
                Rect = rt,
                BasePos = positions[i],
                Speed = 0.7f + (i % 3) * 0.25f,
                AmplitudeY = 12f + (i % 2) * 6f,
                Phase = i * 1.1f,
                BaseRot = baseRot
            });
        }
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        for (int i = 0; i < floatingTiles.Count; i++)
        {
            FloatingTile ft = floatingTiles[i];
            if (ft.Rect == null) continue;

            float y = ft.BasePos.y + Mathf.Sin(t * ft.Speed + ft.Phase) * ft.AmplitudeY;
            ft.Rect.anchoredPosition = new Vector2(ft.BasePos.x, y);
            ft.Rect.localRotation = Quaternion.Euler(0f, 0f, ft.BaseRot + Mathf.Sin(t * 0.5f + ft.Phase) * 6f);
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < createdAssets.Count; i++)
        {
            if (createdAssets[i] != null)
                Destroy(createdAssets[i]);
        }
        createdAssets.Clear();
    }
}

/// <summary>
/// Styles GamePanel with the matching twilight gradient, dark-glass puzzle board frame,
/// rounded color dock & color picker buttons, polished Back/Restart buttons, and crisp HUD text.
/// </summary>
public class GamePanelStyler : MonoBehaviour
{
    private readonly List<UnityEngine.Object> createdAssets = new List<UnityEngine.Object>();
    private GameObject victoryStarsContainer;
    private Image[] victoryStarImages;
    private Coroutine starAnimCoroutine;
    private bool initialized;

    private static readonly Color StarEarnedColor = new Color(1f, 0.84f, 0.22f, 1f);
    private static readonly Color StarEmptyColor = new Color(0.24f, 0.27f, 0.40f, 0.85f);

    public void BuildStyleOnce(ColorPuzzleManager puzzleManager)
    {
        if (initialized)
            return;

        initialized = true;

        Sprite bgGradient = UIThemeSprites.CreateBackgroundGradientSprite(256, 256, createdAssets);
        Sprite roundedCard = UIThemeSprites.CreateRoundedSprite(128, 24f, true, createdAssets);
        Sprite roundedButton = UIThemeSprites.CreateRoundedSprite(128, 20f, true, createdAssets);
        Sprite roundedSwatch = UIThemeSprites.CreateRoundedSprite(128, 24f, true, createdAssets);
        Sprite starSprite = UIThemeSprites.CreateStarSprite(128, createdAssets);

        // 1. Panel gradient background
        Image panelBg = GetComponent<Image>();
        if (panelBg != null)
        {
            panelBg.sprite = bgGradient;
            panelBg.type = Image.Type.Simple;
            panelBg.color = Color.white;
        }

        // 2. Style GameBoard frame as a sleek dark-glass container
        Transform boardTransform = transform.Find("GameBoard");
        if (boardTransform != null)
        {
            Image boardImg = boardTransform.GetComponent<Image>();
            if (boardImg != null)
            {
                boardImg.sprite = roundedCard;
                boardImg.type = Image.Type.Sliced;
                boardImg.color = new Color(0.08f, 0.10f, 0.19f, 0.92f);
            }

            if (boardTransform.GetComponent<Shadow>() == null)
            {
                Shadow shadow = boardTransform.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.50f);
                shadow.effectDistance = new Vector2(0f, -12f);
            }

            if (boardTransform.GetComponent<Outline>() == null)
            {
                Outline outline = boardTransform.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.58f, 0.48f, 0.98f, 0.35f);
                outline.effectDistance = new Vector2(2f, -2f);
            }
        }

        // 3. Style ColorButtons dock & individual color picker buttons
        Transform colorDock = transform.Find("ColorButtons");
        if (colorDock != null)
        {
            Image dockImg = colorDock.GetComponent<Image>();
            if (dockImg != null)
            {
                dockImg.sprite = roundedCard;
                dockImg.type = Image.Type.Sliced;
                dockImg.color = new Color(0.08f, 0.10f, 0.19f, 0.90f);
            }

            if (colorDock.GetComponent<Shadow>() == null)
            {
                Shadow shadow = colorDock.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.42f);
                shadow.effectDistance = new Vector2(0f, -8f);
            }

            if (colorDock.GetComponent<Outline>() == null)
            {
                Outline outline = colorDock.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.58f, 0.48f, 0.98f, 0.30f);
                outline.effectDistance = new Vector2(2f, -2f);
            }

            // Round every color button inside the dock (leave scale control to ColorPuzzleManager)
            for (int i = 0; i < colorDock.childCount; i++)
            {
                Transform child = colorDock.GetChild(i);
                Image btnImg = child.GetComponent<Image>();
                if (btnImg != null)
                {
                    btnImg.sprite = roundedSwatch;
                    btnImg.type = Image.Type.Sliced;
                }

                if (child.GetComponent<Shadow>() == null)
                {
                    Shadow shadow = child.gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
                    shadow.effectDistance = new Vector2(0f, -4f);
                }

                TMP_Text tmp = child.GetComponentInChildren<TMP_Text>(true);
                if (tmp != null)
                {
                    tmp.fontStyle = FontStyles.Bold;
                }
                else
                {
                    Text legacy = child.GetComponentInChildren<Text>(true);
                    if (legacy != null)
                    {
                        legacy.fontStyle = FontStyle.Bold;
                    }
                }
            }
        }

        // 4. Style GameBackButton & RestartButton
        UIThemeSprites.StyleActionButton(
            transform.Find("GameBackButton"),
            roundedButton,
            normalColor: new Color(0.19f, 0.22f, 0.34f, 0.96f),
            hoverColor: new Color(0.28f, 0.33f, 0.49f, 1f),
            pressColor: new Color(0.14f, 0.16f, 0.26f, 1f),
            textColor: new Color(0.94f, 0.96f, 1f, 1f),
            fontSize: 22f
        );

        UIThemeSprites.StyleActionButton(
            transform.Find("RestartButton"),
            roundedButton,
            normalColor: new Color(0.49f, 0.35f, 0.96f, 1f),
            hoverColor: new Color(0.59f, 0.47f, 1.00f, 1f),
            pressColor: new Color(0.39f, 0.26f, 0.82f, 1f),
            textColor: Color.white,
            fontSize: 22f
        );

        // 5. Style HUD texts (MovesText, TargetColorText, ResultText)
        StyleHudText(transform.Find("MovesText"), new Color(0.92f, 0.95f, 1f, 1f), 28f);
        StyleHudText(transform.Find("TargetColorText"), new Color(1f, 0.90f, 0.45f, 1f), 28f);
        StyleHudText(transform.Find("ResultText"), Color.white, 34f);

        // 6. Create 3 Victory Stars row right below ResultText
        CreateVictoryStars(starSprite);
    }

    private void CreateVictoryStars(Sprite starSprite)
    {
        victoryStarsContainer = new GameObject("VictoryStarsContainer", typeof(RectTransform));
        victoryStarsContainer.transform.SetParent(transform, false);
        RectTransform rt = victoryStarsContainer.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 348f);
        rt.sizeDelta = new Vector2(220f, 64f);

        victoryStarImages = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            GameObject starObj = new GameObject($"VictoryStar_{i}", typeof(RectTransform));
            starObj.transform.SetParent(victoryStarsContainer.transform, false);
            RectTransform srt = starObj.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.5f, 0.5f);
            srt.anchorMax = new Vector2(0.5f, 0.5f);
            srt.pivot = new Vector2(0.5f, 0.5f);
            srt.anchoredPosition = new Vector2((i - 1) * 64f, 0f);
            srt.sizeDelta = new Vector2(52f, 52f);

            Image img = starObj.AddComponent<Image>();
            img.sprite = starSprite;
            img.type = Image.Type.Simple;
            img.color = StarEmptyColor;
            img.raycastTarget = false;

            Shadow shadow = starObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
            shadow.effectDistance = new Vector2(0f, -4f);

            victoryStarImages[i] = img;
        }

        victoryStarsContainer.SetActive(false);
    }

    public void ShowVictoryStars(int earnedStars)
    {
        if (victoryStarsContainer == null || victoryStarImages == null)
            return;

        if (starAnimCoroutine != null)
        {
            StopCoroutine(starAnimCoroutine);
        }

        victoryStarsContainer.SetActive(true);
        for (int i = 0; i < victoryStarImages.Length; i++)
        {
            victoryStarImages[i].color = StarEmptyColor;
            victoryStarImages[i].transform.localScale = Vector3.one * 0.85f;
        }

        if (gameObject.activeInHierarchy)
        {
            starAnimCoroutine = StartCoroutine(AnimateVictoryStars(Mathf.Clamp(earnedStars, 0, 3)));
        }
    }

    public void HideVictoryStars()
    {
        if (starAnimCoroutine != null)
        {
            StopCoroutine(starAnimCoroutine);
            starAnimCoroutine = null;
        }

        if (victoryStarsContainer != null)
        {
            victoryStarsContainer.SetActive(false);
        }
    }

    private IEnumerator AnimateVictoryStars(int earnedStars)
    {
        for (int i = 0; i < earnedStars && i < victoryStarImages.Length; i++)
        {
            Image starImg = victoryStarImages[i];
            Transform t = starImg.transform;
            starImg.color = StarEarnedColor;

            float duration = 0.24f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                float scale = (p < 0.6f)
                    ? Mathf.Lerp(0.4f, 1.32f, p / 0.6f)
                    : Mathf.Lerp(1.32f, 1.0f, (p - 0.6f) / 0.4f);
                t.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            t.localScale = Vector3.one;
            yield return new WaitForSeconds(0.10f);
        }

        starAnimCoroutine = null;
    }

    private void StyleHudText(Transform textTransform, Color color, float fontSize)
    {
        if (textTransform == null)
            return;

        TMP_Text tmp = textTransform.GetComponent<TMP_Text>();
        if (tmp != null)
        {
            tmp.color = color;
            tmp.fontStyle = FontStyles.Bold;
            tmp.characterSpacing = 1.5f;
            if (tmp.fontSize < fontSize)
                tmp.fontSize = fontSize;
        }

        if (textTransform.GetComponent<Shadow>() == null)
        {
            Shadow shadow = textTransform.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(0f, -3f);
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < createdAssets.Count; i++)
        {
            if (createdAssets[i] != null)
                Destroy(createdAssets[i]);
        }
        createdAssets.Clear();
    }
}
