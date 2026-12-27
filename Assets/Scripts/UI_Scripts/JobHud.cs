using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MoreMountains.NiceVibrations;

/// <summary>What the player sees during a job: the goal, the crates and the boss.</summary>
public class JobHud : MonoBehaviour
{
    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f);

    private RectTransform canvas;
    private TextMeshProUGUI goal, stash, bossName;
    private RectTransform bossBack, bossBar;
    private GameObject goalPlate, stashPlate;
    private float bossWidth;
    private Coroutine goalTimer;
    private readonly List<GameObject> gains = new List<GameObject>();
    private RectTransform dodge;
    private readonly Image[] waves = new Image[2];
    private Image dodgeRim, dodgeFace;
    private float dodgeTime = 1f, dodgeSince;
    private Image alarm;
    private RectTransform hearts;
    private float flash;

    public static JobHud Create()
    {
        RectTransform canvas = BarUi.Canvas("JobHud", 3);
        canvas.GetComponent<GraphicRaycaster>().enabled = false;
        JobHud hud = canvas.gameObject.AddComponent<JobHud>();
        hud.Build(canvas);
        return hud;
    }

    private void Build(RectTransform root)
    {
        canvas = root;
        alarm = BarUi.Fill(canvas, Color.clear);
        BuildDodge();

        hearts = BarUi.Box(canvas, new Vector2(0f, 1f), new Vector2(76f, -62f), new Vector2(112f, 56f), BarUi.Dark).rectTransform;
        hearts.gameObject.SetActive(false);

        // Dark plates, because most skies are too pale to read on.
        // Down here it covers no clock, and leaves room for the dodge button.
        goalPlate = BarUi.Box(canvas, new Vector2(0f, 0f), new Vector2(176f, 112f), new Vector2(330f, 84f), BarUi.Dark).gameObject;
        goalPlate.SetActive(false);
        stashPlate = BarUi.Box(canvas, top, new Vector2(0f, -226f), new Vector2(200f, 38f), BarUi.Dark).gameObject;
        goal = BarUi.Text(canvas, new Vector2(0f, 0f), new Vector2(176f, 112f), new Vector2(306f, 74f), 26f, BarUi.White, "");
        stash = BarUi.Text(canvas, top, new Vector2(0f, -226f), new Vector2(400f, 32f), 21f, BarUi.White, "");

        bossBack = BarUi.Box(canvas, top, new Vector2(0f, -236f), new Vector2(360f, 26f), BarUi.Dark).rectTransform;
        bossWidth = 350f;
        bossBar = BarUi.Box(bossBack, new Vector2(0f, 0.5f), new Vector2(5f, 0f), new Vector2(bossWidth, 16f), BarUi.Red).rectTransform;
        bossBar.pivot = new Vector2(0f, 0.5f);
        bossBar.anchoredPosition = new Vector2(5f, 0f);
        bossName = BarUi.Text(bossBack, middle, new Vector2(0f, 28f), new Vector2(360f, 30f), 22f, BarUi.White, "");
        bossBack.gameObject.SetActive(false);
    }

    /// <summary>The hits that Jimmy can still take, in the corner. Lost ones stay as grey hearts.</summary>
    public void ShowHearts(int left)
    {
        const float apart = 46f;
        hearts.gameObject.SetActive(true);
        BarUi.Clear(hearts);

        for (int i = 0; i < PlayerScript.FullHearts; ++i)
            AddHeart(new Vector2((i - (PlayerScript.FullHearts - 1) * 0.5f) * apart, 0f), i < left ? new Color(0.93f, 0.2f, 0.24f) : BarUi.Grey);
    }

    // Two discs and a square that stands on its corner.
    private void AddHeart(Vector2 at, Color color)
    {
        const float size = 20f, up = 5f;
        float side = size * 0.5f * Mathf.Sqrt(0.5f);
        BarUi.Disc(hearts, middle, at + new Vector2(-side, up), size, color);
        BarUi.Disc(hearts, middle, at + new Vector2(side, up), size, color);
        Image square = BarUi.Fill(hearts, color);
        square.rectTransform.anchorMin = square.rectTransform.anchorMax = middle;
        square.rectTransform.sizeDelta = Vector2.one * size;
        square.rectTransform.anchoredPosition = at + new Vector2(0f, up - side);
        square.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
    }

    /// <summary>He was hit: all red for a moment.</summary>
    public void Flash()
    {
        flash = 1f;
    }

    // Only there while a bullet is in the air, and only once in a job. Within reach of a right
    // thumb, while the left one aims. The yellow rim runs out together with the time, and waves
    // go out from it.
    private void BuildDodge()
    {
        const float size = 214f;
        dodge = BarUi.Disc(canvas, new Vector2(1f, 0f), new Vector2(-128f, 282f), size, Color.clear).rectTransform;

        for (int i = 0; i < waves.Length; ++i)
            waves[i] = BarUi.Disc(dodge, middle, Vector2.zero, size, BarUi.Gold);

        BarUi.Disc(dodge, middle, Vector2.zero, size + 14f, BarUi.Dark);
        dodgeRim = BarUi.Disc(dodge, middle, Vector2.zero, size, BarUi.Gold);
        dodgeRim.type = Image.Type.Filled;
        dodgeRim.fillMethod = Image.FillMethod.Radial360;
        dodgeRim.fillOrigin = (int)Image.Origin360.Top;
        BarUi.Disc(dodge, middle, Vector2.zero, size - 30f, BarUi.White);
        dodgeFace = BarUi.Disc(dodge, middle, Vector2.zero, size - 42f, BarUi.Red);
        BarUi.Text(dodge, middle, new Vector2(0f, 10f), new Vector2(160f, 60f), 46f, BarUi.White, "DODGE!");
        BarUi.Text(dodge, middle, new Vector2(0f, -32f), new Vector2(120f, 30f), 22f, BarUi.White, "TAP NOW");
        dodge.gameObject.SetActive(false);
    }

    private void ShowDodge(float seconds)
    {
        if (!dodge.gameObject.activeSelf)
        {
            dodge.gameObject.SetActive(true);
            dodgeTime = seconds;
            dodgeSince = Time.unscaledTime;
            MMVibrationManager.Haptic(HapticTypes.HeavyImpact, true, false);
        }

        float since = Time.unscaledTime - dodgeSince;
        dodge.localScale = Vector3.one * (Mathf.Lerp(1.7f, 1f, since * 6f) + Mathf.Sin(Time.unscaledTime * 16f) * 0.06f);
        dodgeRim.fillAmount = Mathf.Clamp01(seconds / dodgeTime);
        dodgeFace.color = Color.Lerp(BarUi.Red, new Color(1f, 0.25f, 0.2f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 24f));

        for (int i = 0; i < waves.Length; ++i)
        {
            float out01 = Mathf.Repeat(since * 1.6f + i / (float)waves.Length, 1f);
            waves[i].rectTransform.localScale = Vector3.one * (1f + out01 * 0.7f);
            waves[i].color = new Color(1f, 0.79f, 0.27f, 0.55f * (1f - out01));
        }
    }

    /// <summary>A clock to hang over somebody. Whoever gets it destroys it.</summary>
    public ShotClock AddClock()
    {
        ShotClock clock = ShotClock.Create(canvas);
        clock.transform.SetAsFirstSibling();
        return clock;
    }

    /// <summary>Is this place on the screen on the dodge button? A bit beside it counts too.</summary>
    public bool IsOnDodge(Vector2 screenPoint)
    {
        Vector2 local;
        return dodge.gameObject.activeSelf && RectTransformUtility.ScreenPointToLocalPointInRectangle(dodge, screenPoint, null, out local) && local.magnitude < 125f;
    }

    private void Update()
    {
        PlayerScript player = GameManager.Instance.RequestPlayerScript();
        bool isDanger = player != null && !GameManager.GameOver && player.IsInDanger;
        bool isCall = isDanger && player.CanDodge && player.ThreatIn < float.MaxValue;
        float beat = Mathf.Sin(Time.unscaledTime * 22f);

        if (isCall)
            ShowDodge(player.ThreatIn);
        else
            dodge.gameObject.SetActive(false);

        // Darker while he can still do something, so that the button is all there is to see.
        alarm.color = isCall ? new Color(0.35f, 0.02f, 0.02f, 0.42f + beat * 0.08f) : new Color(0.9f, 0.1f, 0.1f, isDanger ? 0.16f + beat * 0.06f : 0f);

        flash = Mathf.MoveTowards(flash, 0f, Time.unscaledDeltaTime * 1.6f);

        if (flash > 0f)
            alarm.color = Color.Lerp(alarm.color, new Color(0.85f, 0.05f, 0.08f, 0.6f), flash);
    }

    public void ShowGoal(string words)
    {
        if (goalTimer != null)
            StopCoroutine(goalTimer);

        goalTimer = StartCoroutine(ShowGoalCo(words));
    }

    private IEnumerator ShowGoalCo(string words)
    {
        goal.text = words;
        goalPlate.SetActive(true);
        yield return new WaitForSecondsRealtime(2.6f);
        goal.text = "";
        goalPlate.SetActive(false);
    }

    /// <summary>A little "+20" goes up from there and fades.</summary>
    public void ShowGain(Vector3 where, string what)
    {
        StartCoroutine(ShowGainCo(where, what));
    }

    private IEnumerator ShowGainCo(Vector3 where, string what)
    {
        const float lasts = 1.1f, rises = 90f, popsFor = 0.12f; // seconds, units
        Image plate = BarUi.Box(canvas, middle, Vector2.zero, new Vector2(34f + what.Length * 17f, 44f), BarUi.Dark);
        plate.transform.SetAsFirstSibling();
        gains.Add(plate.gameObject);
        CanvasGroup group = plate.gameObject.AddComponent<CanvasGroup>();
        BarUi.Text(plate.transform, middle, Vector2.zero, new Vector2(200f, 44f), 32f, BarUi.White, what);
        float edge = plate.rectTransform.sizeDelta.x * 0.5f * canvas.localScale.x;

        for (float t = 0f; t < lasts; t += Time.unscaledDeltaTime)
        {
            Vector3 place = CameraManager.Instance.MainCamera.WorldToScreenPoint(where);
            place.x = Mathf.Clamp(place.x, edge, Screen.width - edge);
            place.y = Mathf.Min(place.y, Screen.height * 0.8f) + rises * canvas.localScale.y * Mathf.Sqrt(t / lasts);
            group.alpha = place.z <= 0f ? 0f : Mathf.Clamp01((lasts - t) * 3f);
            plate.rectTransform.position = new Vector3(place.x, place.y, 0f);
            plate.rectTransform.localScale = Vector3.one * (t < popsFor ? Mathf.Lerp(0.4f, 1.25f, t / popsFor) : Mathf.Lerp(1.25f, 1f, (t - popsFor) * 8f));
            yield return null;
        }

        Destroy(plate.gameObject);
    }

    public void ShowStash(int smashed, int all)
    {
        stashPlate.SetActive(all > 0);
        stash.text = all == 0 ? "" : "CRATES " + smashed + " / " + all;
    }

    public void ShowBoss(string bossTitle, int health, int full)
    {
        bossBack.gameObject.SetActive(health > 0);
        bossName.text = bossTitle.ToUpperInvariant();
        SetBossBar(health / (float)full, BarUi.Red);
    }

    /// <summary>The bar of a boss turns to steel as long as his armour holds.</summary>
    public void ShowArmour(int left, int all)
    {
        bossName.text = "HIT THE BULLSEYE!";
        SetBossBar(left / (float)all, new Color(0.62f, 0.69f, 0.78f));
    }

    private void SetBossBar(float part, Color color)
    {
        bossBar.sizeDelta = new Vector2(Mathf.Max(16f, bossWidth * part), 16f);
        bossBar.GetComponent<Image>().color = color;
    }

    /// <summary>The job is over: only the stars stay, and only after a win.</summary>
    public void Finish(int stars)
    {
        StopAllCoroutines();

        foreach (GameObject gain in gains)
            Destroy(gain);

        foreach (ShotClock clock in GetComponentsInChildren<ShotClock>())
            Destroy(clock.gameObject);

        flash = 0f;
        hearts.gameObject.SetActive(false);
        goalPlate.SetActive(false);
        stashPlate.SetActive(false);
        dodge.gameObject.SetActive(false);
        alarm.color = Color.clear;
        goal.text = stash.text = "";
        bossBack.gameObject.SetActive(false);

        if (stars > 0)
            BarUi.Stars(canvas, middle, new Vector2(0f, -40f), 92f, stars);
    }
}
