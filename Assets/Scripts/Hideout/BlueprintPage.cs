using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>After a job: how far the blueprints have got, and a gun that is ready.</summary>
public class BlueprintPage : MonoBehaviour
{
    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f), left = new Vector2(0f, 0.5f);

    private const float fillTime = 1.1f, barWidth = 420f;

    private struct Bar
    {
        public RectTransform Fill;
        public TextMeshProUGUI Text;
        public int Gun, From, To;
    }

    private readonly List<Bar> bars = new List<Bar>();

    /// <summary>False when there is nothing to tell.</summary>
    public static bool Show(int[] workedOn, Action after)
    {
        if (workedOn.Length == 0 && Blueprints.FoundNow == 0)
            return false;

        BlueprintPage page = BarUi.Canvas("BlueprintPage", 12).gameObject.AddComponent<BlueprintPage>();
        page.Build(workedOn, after);
        return true;
    }

    private void Build(int[] workedOn, Action after)
    {
        bool found = Blueprints.FoundNow > 0;
        float height = 190f + workedOn.Length * 136f + (found ? 132f : 0f);

        BarUi.Fill(transform, new Color(0.05f, 0.02f, 0.02f, 0.72f));
        BarUi.Box(transform, middle, Vector2.zero, new Vector2(500f, height + 10f), BarUi.Gold);
        RectTransform panel = BarUi.Box(transform, middle, Vector2.zero, new Vector2(490f, height), new Color(0.17f, 0.095f, 0.075f, 1f)).rectTransform;
        BarUi.Text(panel, top, new Vector2(0f, -40f), new Vector2(440f, 46f), 34f, BarUi.White, "BLUEPRINTS");
        float y = -82f;

        foreach (int gun in workedOn)
        {
            bool ready = Blueprints.FinishedNow.Contains(gun);
            RectTransform row = BarUi.Box(panel, top, new Vector2(0f, y - 60f), new Vector2(460f, 124f), ready ? BarUi.Green : BarUi.Wood).rectTransform;
            TextMeshProUGUI name = BarUi.Text(row, left, new Vector2(222f, 24f), new Vector2(196f, 40f), 23f, BarUi.White, Arsenal.All[gun].Name);
            name.alignment = TextAlignmentOptions.Left;

            BarPanels.GunPicture(row, gun, new Vector2(66f, 22f));
            RectTransform back = BarUi.Box(row, middle, new Vector2(0f, -40f), new Vector2(barWidth + 10f, 30f), BarUi.Dark).rectTransform;
            RectTransform fill = BarUi.Box(back, left, new Vector2(5f, 0f), new Vector2(20f, 20f), BarUi.Red).rectTransform;
            fill.pivot = left;
            fill.anchoredPosition = new Vector2(5f, 0f);

            if (ready)
                BarUi.Button(row, new Vector2(1f, 0.5f), new Vector2(-70f, 24f), new Vector2(116f, 44f), BarUi.Red, "TAKE IT", 19f, () => Take(gun, row));

            int to = Blueprints.PointsOf(gun);
            bars.Add(new Bar
            {
                Fill = fill, Gun = gun, To = to, From = Mathf.Max(0, to - Blueprints.Earned),
                Text = BarUi.Text(back, middle, Vector2.zero, new Vector2(barWidth, 26f), 17f, BarUi.White, "")
            });
            y -= 136f;
        }

        if (found)
        {
            RectTransform row = BarUi.Box(panel, top, new Vector2(0f, y - 58f), new Vector2(460f, 118f), new Color(0.16f, 0.33f, 0.56f)).rectTransform;
            BarPanels.GunPicture(row, Blueprints.FoundNow, new Vector2(64f, 0f));
            BarUi.Text(row, middle, new Vector2(58f, 24f), new Vector2(320f, 50f), 23f, BarUi.White, "FOUND:\n" + Arsenal.All[Blueprints.FoundNow].Name);
            BarUi.Text(row, middle, new Vector2(58f, -22f), new Vector2(320f, 56f), 16f, BarUi.White, Blueprints.IsCollecting(Blueprints.FoundNow)
                ? "Jimmy is working on it already. Points are for hits, dodges and broken things."
                : "Jimmy has his hands full with two others. Swap them at GUNS in the speakeasy.");
        }

        BarUi.Button(panel, bottom, new Vector2(0f, 50f), new Vector2(260f, 62f), BarUi.Red, "CONTINUE", 26f, () =>
        {
            Destroy(gameObject);
            after();
        });

        StartCoroutine(FillBars());
    }

    private void Take(int gun, RectTransform row)
    {
        GameManager.Instance.RequestPlayerScript().GetComponent<HumanItemsManagementHolder>().OnChangePlayerItem(0, 0, gun);
        DataManager.Instance.SaveGlobalData();
        Transform button = row.Find("TAKE IT");
        button.GetComponentInChildren<TextMeshProUGUI>().text = "IN HAND";
        button.GetComponent<UnityEngine.UI.Button>().interactable = false;
    }

    private IEnumerator FillBars()
    {
        for (float t = 0f; ; t += Time.unscaledDeltaTime / fillTime)
        {
            foreach (Bar bar in bars)
            {
                int all = Arsenal.All[bar.Gun].Points;
                float now = Mathf.Lerp(bar.From, bar.To, Mathf.SmoothStep(0f, 1f, t));
                bar.Fill.sizeDelta = new Vector2(Mathf.Max(20f, barWidth * now / all), 20f);
                bar.Text.text = bar.To >= all && t >= 1f ? "IT IS YOURS!" : Mathf.RoundToInt(now) + " / " + all;
            }

            if (t >= 1f)
                yield break;

            yield return null;
        }
    }
}
