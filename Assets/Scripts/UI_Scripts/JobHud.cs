using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>What the player sees during a job: the goal, the magazine, the crates and the boss.</summary>
public class JobHud : MonoBehaviour
{
    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);

    private RectTransform canvas;
    private TextMeshProUGUI goal, ammo, stash, points, bossName;
    private RectTransform bossBack, bossBar;
    private GameObject goalPlate, ammoPlate, stashPlate, pointsPlate;
    private float bossWidth;
    private Coroutine goalTimer;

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
        // Dark plates, because most skies are too pale to read on.
        goalPlate = BarUi.Box(canvas, middle, new Vector2(0f, 190f), new Vector2(500f, 84f), BarUi.Dark).gameObject;
        goalPlate.SetActive(false);
        ammoPlate = BarUi.Box(canvas, bottom, new Vector2(0f, 46f), new Vector2(190f, 44f), BarUi.Dark).gameObject;
        stashPlate = BarUi.Box(canvas, top, new Vector2(0f, -226f), new Vector2(200f, 38f), BarUi.Dark).gameObject;
        pointsPlate = BarUi.Box(canvas, bottom, new Vector2(0f, 92f), new Vector2(190f, 36f), BarUi.Dark).gameObject;
        points = BarUi.Text(pointsPlate.transform, middle, Vector2.zero, new Vector2(176f, 30f), 18f, BarUi.White, "");
        pointsPlate.SetActive(false);
        goal = BarUi.Text(canvas, middle, new Vector2(0f, 190f), new Vector2(470f, 76f), 32f, BarUi.White, "");
        ammo = BarUi.Text(canvas, bottom, new Vector2(0f, 46f), new Vector2(400f, 40f), 24f, BarUi.White, "");
        stash = BarUi.Text(canvas, top, new Vector2(0f, -226f), new Vector2(400f, 32f), 21f, BarUi.White, "");

        bossBack = BarUi.Box(canvas, top, new Vector2(0f, -236f), new Vector2(360f, 26f), BarUi.Dark).rectTransform;
        bossWidth = 350f;
        bossBar = BarUi.Box(bossBack, new Vector2(0f, 0.5f), new Vector2(5f, 0f), new Vector2(bossWidth, 16f), BarUi.Red).rectTransform;
        bossBar.pivot = new Vector2(0f, 0.5f);
        bossBar.anchoredPosition = new Vector2(5f, 0f);
        bossName = BarUi.Text(bossBack, middle, new Vector2(0f, 28f), new Vector2(360f, 30f), 22f, BarUi.White, "");
        bossBack.gameObject.SetActive(false);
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

    public void ShowAmmo(int left, int size, bool reloading)
    {
        ammo.text = reloading ? "RELOADING..." : left + " / " + size;
    }

    /// <summary>What this job brought for the blueprints so far. -1 when Jimmy works on none.</summary>
    public void ShowPoints(int earned)
    {
        pointsPlate.SetActive(earned >= 0);
        points.text = "BLUEPRINT  +" + earned;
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
        bossBar.sizeDelta = new Vector2(Mathf.Max(16f, bossWidth * health / full), 16f);
    }

    /// <summary>The job is over: only the stars stay, and only after a win.</summary>
    public void Finish(int stars)
    {
        StopAllCoroutines();
        goalPlate.SetActive(false);
        ammoPlate.SetActive(false);
        stashPlate.SetActive(false);
        pointsPlate.SetActive(false);
        goal.text = ammo.text = stash.text = "";
        bossBack.gameObject.SetActive(false);

        if (stars > 0)
            BarUi.Stars(canvas, middle, new Vector2(0f, -40f), 92f, stars);
    }
}
