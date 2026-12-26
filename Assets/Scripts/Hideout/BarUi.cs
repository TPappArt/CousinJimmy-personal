using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Makes the signs, buttons and texts of the speakeasy screens in one style.</summary>
public class BarUi
{
    public static readonly Color White = Color.white;
    public static readonly Color Gold = new Color(1f, 0.79f, 0.27f);
    public static readonly Color Dark = new Color(0.13f, 0.075f, 0.06f, 0.96f);
    public static readonly Color Wood = new Color(0.38f, 0.21f, 0.14f);
    public static readonly Color Red = new Color(0.72f, 0.17f, 0.2f);
    public static readonly Color Green = new Color(0.17f, 0.5f, 0.35f);
    public static readonly Color Grey = new Color(0.34f, 0.31f, 0.3f);

    private static TMP_FontAsset font;
    private static Material letters;
    private static Sprite rounded, round;

    /// <summary>All texts use the font that the scene already has.</summary>
    public static void Init(TextMeshProUGUI sample)
    {
        font = sample.font;

        // The font itself has an outline, which turns small letters into blobs.
        letters = new Material(font.material);
        letters.DisableKeyword("OUTLINE_ON");
        letters.SetFloat("_OutlineWidth", 0f);
        letters.SetFloat("_FaceDilate", 0.1f);
    }

    /// <summary>A canvas in units of a 540 wide phone screen.</summary>
    public static RectTransform Canvas(string name, int order)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        Canvas canvas = obj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;

        CanvasScaler scaler = obj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(540f, 960f);
        scaler.matchWidthOrHeight = 0.5f;
        obj.AddComponent<GraphicRaycaster>();
        return (RectTransform)obj.transform;
    }

    /// <summary>A rounded box. The anchor goes from 0 to 1, from the bottom left of the parent.</summary>
    public static Image Box(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
    {
        Image image = new GameObject("Box", typeof(RectTransform)).AddComponent<Image>();
        image.sprite = Rounded();
        image.type = Image.Type.Sliced;
        image.color = color;
        Place(image.rectTransform, parent, anchor, position, size);
        return image;
    }

    /// <summary>A round one.</summary>
    public static Image Disc(Transform parent, Vector2 anchor, Vector2 position, float size, Color color)
    {
        Image image = new GameObject("Disc", typeof(RectTransform)).AddComponent<Image>();
        image.sprite = Round();
        image.color = color;
        Place(image.rectTransform, parent, anchor, position, Vector2.one * size);
        return image;
    }

    /// <summary>A plain colour over the whole parent, which also catches taps.</summary>
    public static Image Fill(Transform parent, Color color)
    {
        Image image = new GameObject("Fill", typeof(RectTransform)).AddComponent<Image>();
        image.color = color;
        Place(image.rectTransform, parent, Vector2.zero, Vector2.zero, Vector2.zero);
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
        return image;
    }

    public static Image Picture(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Sprite sprite)
    {
        Image image = new GameObject("Picture", typeof(RectTransform)).AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        Place(image.rectTransform, parent, anchor, position, size);
        return image;
    }

    /// <summary>For a picture that the game takes itself.</summary>
    public static RawImage Photo(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Texture texture)
    {
        RawImage image = new GameObject("Photo", typeof(RectTransform)).AddComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;
        Place(image.rectTransform, parent, anchor, position, size);
        return image;
    }

    /// <summary>A window on something longer, which a finger or the wheel moves. Returns the inside, which hangs from its top.</summary>
    public static RectTransform Scroll(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, float length)
    {
        Image window = Fill(parent, Color.clear);
        window.name = "Scroll";
        Place(window.rectTransform, parent, anchor, position, size);
        window.gameObject.AddComponent<RectMask2D>();
        RectTransform inside = new GameObject("Inside", typeof(RectTransform)).GetComponent<RectTransform>();
        Place(inside, window.transform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(size.x, Mathf.Max(length, size.y)));
        inside.pivot = new Vector2(0.5f, 1f);
        inside.anchoredPosition = Vector2.zero;
        ScrollRect scroll = window.gameObject.AddComponent<ScrollRect>();
        scroll.content = inside;
        scroll.viewport = window.rectTransform;
        scroll.horizontal = false;
        scroll.scrollSensitivity = 30f;
        return inside;
    }

    public static TextMeshProUGUI Text(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, float fontSize, Color color, string content)
    {
        TextMeshProUGUI text = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSharedMaterial = letters;
        text.text = content;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.enableAutoSizing = true;
        text.fontSizeMin = 9f;
        text.fontSizeMax = fontSize;
        text.raycastTarget = false;
        Place(text.rectTransform, parent, anchor, position, size);
        return text;
    }

    public static Button Button(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color, string label, float fontSize, UnityAction onClick)
    {
        Image shadow = Box(parent, anchor, position + Vector2.down * 5f, size, new Color(0f, 0f, 0f, 0.45f));
        shadow.raycastTarget = false;
        Image image = Box(parent, anchor, position, size, color);
        shadow.transform.SetParent(image.transform.parent, false);
        image.name = label;

        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            onClick();
        });

        Text(image.transform, new Vector2(0.5f, 0.5f), Vector2.zero, size - new Vector2(14f, 8f), fontSize, White, label);
        return button;
    }

    public static void Clear(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; --i)
        {
            parent.GetChild(i).gameObject.SetActive(false);
            Object.Destroy(parent.GetChild(i).gameObject);
        }
    }

    public static void Stars(Transform parent, Vector2 anchor, Vector2 position, float size, int count)
    {
        for (int i = 0; i < 3; ++i)
            Picture(parent, anchor, position + Vector2.right * (i - 1) * size * 1.05f, Vector2.one * size, Resources.Load<Sprite>(i < count ? "Icons/star" : "Icons/star_empty"));
    }

    private static void Place(RectTransform rect, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static Sprite Rounded()
    {
        return rounded != null ? rounded : rounded = Corners(48, 16f);
    }

    private static Sprite Round()
    {
        return round != null ? round : round = Corners(128, 64f);
    }

    // A white square with round corners.
    private static Sprite Corners(int size, float radius)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color32[] pixels = new Color32[size * size];

        for (int y = 0; y < size; ++y)
        {
            for (int x = 0; x < size; ++x)
            {
                float dx = Mathf.Max(0f, Mathf.Max(radius - x - 0.5f, x + 0.5f - size + radius));
                float dy = Mathf.Max(0f, Mathf.Max(radius - y - 0.5f, y + 0.5f - size + radius));
                float alpha = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect, Vector4.one * radius);
    }
}
