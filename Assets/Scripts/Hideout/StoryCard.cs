using System;
using TMPro;
using UnityEngine;

/// <summary>Somebody tells Jimmy what the next job is about.</summary>
public static class StoryCard
{
    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), bottom = new Vector2(0.5f, 0f);

    public static void Show(StoryCatalog.Card card, Action after)
    {
        RectTransform canvas = BarUi.Canvas("StoryCard", 12);
        BarUi.Fill(canvas, new Color(0.05f, 0.02f, 0.02f, 0.72f));
        BarUi.Box(canvas, middle, new Vector2(0f, -60f), new Vector2(500f, 336f), BarUi.Gold);
        RectTransform panel = BarUi.Box(canvas, middle, new Vector2(0f, -60f), new Vector2(490f, 326f), new Color(0.17f, 0.095f, 0.075f, 1f)).rectTransform;

        BarUi.Picture(canvas, middle, new Vector2(-120f, 206f), new Vector2(210f, 210f), Resources.Load<Sprite>("Faces/" + card.Who.ToLowerInvariant()));
        BarUi.Text(canvas, middle, new Vector2(100f, 132f), new Vector2(220f, 44f), 32f, BarUi.White, card.Who.ToUpperInvariant());
        TextMeshProUGUI words = BarUi.Text(panel, middle, new Vector2(0f, 34f), new Vector2(440f, 190f), 27f, BarUi.White, card.Words);
        words.alignment = TextAlignmentOptions.Left;

        BarUi.Button(panel, bottom, new Vector2(0f, 48f), new Vector2(260f, 62f), BarUi.Red, "LET'S GO", 27f, () =>
        {
            UnityEngine.Object.Destroy(canvas.gameObject);
            after();
        });
    }
}
