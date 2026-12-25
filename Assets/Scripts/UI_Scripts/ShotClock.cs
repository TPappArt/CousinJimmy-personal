using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The clock over an enemy: a ring that runs out, and the seconds until he shoots.</summary>
public class ShotClock : MonoBehaviour
{
    private const float size = 50f, soon = 1.5f, later = 3f; // units, seconds

    private static readonly Color calm = new Color(0.36f, 0.78f, 0.47f), near = new Color(1f, 0.72f, 0.2f), now = new Color(0.95f, 0.2f, 0.2f), runs = new Color(0.35f, 0.65f, 1f);
    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f);

    private RectTransform rect;
    private Image ring;
    private TextMeshProUGUI number;
    private float full;

    public static ShotClock Create(RectTransform canvas)
    {
        Image back = BarUi.Disc(canvas, middle, Vector2.zero, size, BarUi.Dark);
        back.name = "ShotClock";
        ShotClock clock = back.gameObject.AddComponent<ShotClock>();
        clock.rect = back.rectTransform;
        clock.ring = BarUi.Disc(clock.rect, middle, Vector2.zero, size - 5f, calm);
        clock.ring.type = Image.Type.Filled;
        clock.ring.fillMethod = Image.FillMethod.Radial360;
        clock.ring.fillOrigin = (int)Image.Origin360.Top;
        clock.ring.fillClockwise = false;
        BarUi.Disc(clock.rect, middle, Vector2.zero, size - 17f, BarUi.Dark);
        clock.number = BarUi.Text(clock.rect, middle, Vector2.zero, new Vector2(size, size - 14f), 25f, BarUi.White, "");
        clock.transform.localScale = Vector3.zero;
        return clock;
    }

    /// <summary>Call this every frame. A marked man does not shoot but gets away, so his is blue.</summary>
    public void Show(Vector3 over, float seconds, bool isMarked)
    {
        Vector3 place = CameraManager.Instance.MainCamera.WorldToScreenPoint(over);
        full = Mathf.Max(full, seconds);
        bool isSoon = seconds < soon;

        // Somebody at the edge keeps his clock on the screen.
        float edge = size * 0.55f * rect.lossyScale.x;

        if (place.x > -edge && place.x < Screen.width + edge)
            place.x = Mathf.Clamp(place.x, edge, Screen.width - edge);

        rect.position = new Vector3(place.x, place.y, 0f);
        rect.localScale = place.z <= 0f ? Vector3.zero : Vector3.one * (isSoon ? 1.15f + Mathf.Sin(Time.unscaledTime * 18f) * 0.1f : 1f);
        ring.fillAmount = Mathf.Clamp01(seconds / Mathf.Max(full, 0.1f));
        ring.color = isMarked ? runs : isSoon ? now : seconds < later ? near : calm;
        number.text = Mathf.CeilToInt(Mathf.Max(seconds, 0.01f)).ToString();
    }
}
