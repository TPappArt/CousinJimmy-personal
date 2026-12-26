using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The scope, and the buttons round it: FIRE, HOLD BREATH and SCOPE.</summary>
public class ScopeHud : MonoBehaviour
{
    private const float fireSize = 184f, smallSize = 138f, rim = 0.965f;
    private const int arrowsAtMost = 5;

    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f);
    private static readonly Color line = new Color(0.05f, 0.05f, 0.05f, 0.9f), night = new Color(0.03f, 0.025f, 0.03f, 1f);
    private static Sprite hole;

    private RectTransform canvas, fire, breath, scope;
    private CanvasGroup glass, plain, all;
    private Image fireFace, fireRing, lungs, breathFace;
    private TextMeshProUGUI fireText, windText, watch, scopeText, skip;
    private GameObject windPlate, watchPlate;
    private Image watchBack;
    private RectTransform windArrow;
    private readonly RectTransform[] arrows = new RectTransform[arrowsAtMost];
    private float width;

    public static ScopeHud Create(int wind)
    {
        RectTransform canvas = BarUi.Canvas("ScopeHud", 2);
        canvas.GetComponent<GraphicRaycaster>().enabled = false;
        ScopeHud hud = canvas.gameObject.AddComponent<ScopeHud>();
        hud.Build(canvas, wind);
        return hud;
    }

    private void Build(RectTransform root, int wind)
    {
        canvas = root;
        all = canvas.gameObject.AddComponent<CanvasGroup>();
        glass = Layer("Glass");
        plain = Layer("Plain");

        // Without the scope there is only a small cross.
        Line(plain.transform, Vector2.zero, new Vector2(30f, 3f), BarUi.White);
        Line(plain.transform, Vector2.zero, new Vector2(3f, 30f), BarUi.White);

        windPlate = BarUi.Box(canvas, top, new Vector2(0f, -150f), new Vector2(236f, 48f), BarUi.Dark).gameObject;
        windText = BarUi.Text(windPlate.transform, middle, new Vector2(-34f, 0f), new Vector2(150f, 40f), 24f, BarUi.White, "");
        windArrow = BarUi.Text(windPlate.transform, middle, new Vector2(80f, 0f), new Vector2(60f, 46f), 38f, BarUi.Gold, ">").rectTransform;
        windPlate.SetActive(wind > 0);

        watchBack = BarUi.Box(canvas, top, new Vector2(0f, -210f), new Vector2(360f, 58f), BarUi.Dark);
        watchPlate = watchBack.gameObject;
        watch = BarUi.Text(watchPlate.transform, middle, Vector2.zero, new Vector2(340f, 50f), 29f, BarUi.White, "");
        watchPlate.SetActive(false);

        for (int i = 0; i < arrows.Length; ++i)
        {
            arrows[i] = BarUi.Disc(canvas, middle, Vector2.zero, 46f, BarUi.Red).rectTransform;
            BarUi.Text(arrows[i], middle, Vector2.zero, new Vector2(40f, 40f), 34f, BarUi.White, "!");
            arrows[i].gameObject.SetActive(false);
        }

        fire = Round(new Vector2(1f, 0f), new Vector2(-110f, 232f), fireSize, BarUi.Red, "FIRE", 46f, out fireFace, out fireRing, out fireText);
        TextMeshProUGUI breathText;
        breath = Round(Vector2.zero, new Vector2(88f, 250f), smallSize, BarUi.Wood, "HOLD\nBREATH", 24f, out breathFace, out lungs, out breathText);
        Image scopeFace, scopeRing;
        scope = Round(new Vector2(1f, 0f), new Vector2(-70f, 392f), 112f, BarUi.Wood, "SCOPE", 24f, out scopeFace, out scopeRing, out scopeText);
        scopeRing.color = BarUi.White;
        skip = BarUi.Text(canvas, new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(300f, 40f), 24f, BarUi.White, "TAP TO SKIP");
        skip.gameObject.AddComponent<CanvasGroup>().ignoreParentGroups = true;
        skip.gameObject.SetActive(false);
    }

    private RectTransform Round(Vector2 anchor, Vector2 at, float size, Color color, string words, float letters, out Image face, out Image ring, out TextMeshProUGUI text)
    {
        RectTransform button = BarUi.Disc(canvas, anchor, at, size, BarUi.Dark).rectTransform;
        ring = BarUi.Disc(button, middle, Vector2.zero, size - 6f, BarUi.Gold);
        ring.type = Image.Type.Filled;
        ring.fillMethod = Image.FillMethod.Radial360;
        ring.fillOrigin = (int)Image.Origin360.Top;
        BarUi.Disc(button, middle, Vector2.zero, size - 26f, BarUi.Dark);
        face = BarUi.Disc(button, middle, Vector2.zero, size - 32f, color);
        text = BarUi.Text(button, middle, Vector2.zero, new Vector2(size - 44f, size * 0.5f), letters, BarUi.White, words);
        return button;
    }

    private CanvasGroup Layer(string name)
    {
        RectTransform layer = BarUi.Fill(canvas, Color.clear).rectTransform;
        layer.name = name;
        return layer.gameObject.AddComponent<CanvasGroup>();
    }

    private static RectTransform Line(Transform parent, Vector2 at, Vector2 size, Color color)
    {
        RectTransform rect = BarUi.Fill(parent, color).rectTransform;
        rect.anchorMin = rect.anchorMax = middle;
        rect.anchoredPosition = at;
        rect.sizeDelta = size;
        return rect;
    }

    // Black all round and a hole in the middle, as wide as the screen. It is drawn again when the
    // screen turns.
    private void DrawGlass(float size)
    {
        BarUi.Clear(glass.transform);
        width = size;
        const float over = 3000f;

        for (int side = -1; side <= 1; side += 2)
        {
            Line(glass.transform, new Vector2(0f, side * (size + over) * 0.5f), new Vector2(over, over + 2f), night);
            Line(glass.transform, new Vector2(side * (size + over) * 0.5f, 0f), new Vector2(over + 2f, size + 4f), night);
        }

        Image image = BarUi.Picture(glass.transform, middle, Vector2.zero, Vector2.one * size, Hole());
        image.preserveAspect = false;

        // The hairs, thick outside, and a dot for every unit of wind.
        float half = size * 0.5f;

        for (int side = -1; side <= 1; side += 2)
        {
            Line(glass.transform, new Vector2(side * half * 0.75f, 0f), new Vector2(half * 0.44f, 7f), line);
            Line(glass.transform, new Vector2(0f, side * half * 0.75f), new Vector2(7f, half * 0.44f), line);

            for (int i = 1; i <= 3; ++i)
            {
                BarUi.Disc(glass.transform, middle, new Vector2(side * i * SniperRifle.DotApart * half, 0f), 9f, line);
                BarUi.Disc(glass.transform, middle, new Vector2(0f, side * i * SniperRifle.DotApart * half), 9f, line);
            }
        }

        Line(glass.transform, Vector2.zero, new Vector2(half * 1.1f, 2f), line);
        Line(glass.transform, Vector2.zero, new Vector2(2f, half * 1.1f), line);
        BarUi.Disc(glass.transform, middle, Vector2.zero, 8f, BarUi.Red);
    }

    private static Sprite Hole()
    {
        if (hole != null)
            return hole;

        const int size = 512;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color32[] pixels = new Color32[size * size];
        Color32 dark = night;

        for (int y = 0; y < size; ++y)
        {
            for (int x = 0; x < size; ++x)
            {
                float r = new Vector2(x + 0.5f - size * 0.5f, y + 0.5f - size * 0.5f).magnitude / (size * 0.5f);

                // A shadow at the edge, like in a real one.
                float alpha = Mathf.Max(Mathf.Clamp01((r - rim) * 60f), Mathf.Pow(Mathf.Clamp01((r - 0.72f) / (rim - 0.72f)), 2.4f) * 0.75f);
                dark.a = (byte)(alpha * 255f);
                pixels[y * size + x] = dark;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        return hole = Sprite.Create(texture, new Rect(0f, 0f, size, size), Vector2.one * 0.5f);
    }

    public void Show(bool visible)
    {
        all.alpha = visible ? 1f : 0f;
    }

    public void ShowSkip(bool visible)
    {
        skip.gameObject.SetActive(visible);
        skip.color = new Color(1f, 1f, 1f, 0.75f);
    }

    /// <summary>zoom goes from 0, no scope, to 1. rest is how much of the reloading is left.</summary>
    public void Draw(float zoom, float air, bool isHolding, bool isPanting, float rest)
    {
        float size = Mathf.Min(canvas.rect.width, canvas.rect.height);

        if (Mathf.Abs(size - width) > 1f)
            DrawGlass(size);

        glass.alpha = Mathf.Clamp01(zoom * 2f - 1f);
        plain.alpha = 1f - Mathf.Clamp01(zoom * 2f);
        lungs.fillAmount = air;
        lungs.color = isPanting || air < 0.3f ? BarUi.Red : BarUi.Gold;
        breathFace.color = isHolding ? BarUi.Green : isPanting ? BarUi.Grey : BarUi.Wood;
        breath.localScale = Vector3.one * (isHolding ? 0.94f : 1f);
        fireRing.fillAmount = 1f - rest;
        fireFace.color = rest > 0f || zoom < 0.5f ? BarUi.Grey : BarUi.Red;
        fireText.text = rest > 0f ? "..." : "FIRE";
        scopeText.text = zoom > 0.5f ? "LOOK\nAROUND" : "SCOPE";
    }

    public void ShowWind(int dots)
    {
        windText.text = dots == 0 ? "NO WIND" : "WIND " + Mathf.Abs(dots);
        windArrow.localScale = new Vector3(dots < 0 ? -1f : dots > 0 ? 1f : 0f, 1f, 1f);
    }

    /// <summary>What everybody waits for: null hides it.</summary>
    public void ShowWatch(string words, bool isNow)
    {
        watchPlate.SetActive(words != null);

        if (words == null)
            return;

        watch.text = words;
        watchBack.color = isNow ? Color.Lerp(BarUi.Green, new Color(0.25f, 0.75f, 0.4f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 14f)) : BarUi.Dark;
    }

    /// <summary>Points from the edge of the scope to everybody who is in a hurry and out of sight.</summary>
    public void ShowArrows(List<Vector3> places, Camera view, float zoom)
    {
        int used = 0;
        float reach = width * 0.5f * 0.88f;

        foreach (Vector3 place in places)
        {
            Vector3 on = view.WorldToScreenPoint(place);
            Vector2 at = new Vector2(on.x - Screen.width * 0.5f, on.y - Screen.height * 0.5f) / canvas.localScale.x;

            if (zoom < 0.5f || used >= arrows.Length || at.magnitude < width * 0.5f * rim)
                continue;

            arrows[used].gameObject.SetActive(true);
            arrows[used].anchoredPosition = at.normalized * reach;
            arrows[used].localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 9f) * 0.12f);
            ++used;
        }

        for (int i = used; i < arrows.Length; ++i)
            arrows[i].gameObject.SetActive(false);
    }

    public bool IsOnFire(Vector2 point)
    {
        return IsOn(fire, point, fireSize);
    }

    public bool IsOnBreath(Vector2 point)
    {
        return IsOn(breath, point, smallSize);
    }

    public bool IsOnScope(Vector2 point)
    {
        return IsOn(scope, point, 112f);
    }

    private static bool IsOn(RectTransform button, Vector2 point, float size)
    {
        Vector2 local;
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(button, point, null, out local) && local.magnitude < size * 0.56f;
    }
}
