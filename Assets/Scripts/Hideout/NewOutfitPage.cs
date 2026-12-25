using System;
using UnityEngine;

/// <summary>After a job: what Jimmy has won to wear. He puts it on right there.</summary>
public class NewOutfitPage : MonoBehaviour
{
    private static readonly Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);

    private HumanItemsManagementHolder jimmy;
    private RectTransform card;
    private Action after;
    private int shown;

    public static void Show(Action after)
    {
        NewOutfitPage page = BarUi.Canvas("NewOutfitPage", 12).gameObject.AddComponent<NewOutfitPage>();
        page.after = after;
        page.Build();
    }

    private void Build()
    {
        jimmy = GameManager.Instance.RequestPlayerScript().GetComponent<HumanItemsManagementHolder>();
        CameraManager.Instance.OnClothesCamera(false);
        card = BarUi.Box(transform, bottom, new Vector2(0f, 134f), new Vector2(480f, 212f), BarUi.Dark).rectTransform;
        Fill();
    }

    private void Fill()
    {
        int outfit = Outfits.WonNow[shown];
        jimmy.ShowOutfit(outfit);
        BarUi.Clear(card);
        BarUi.Text(card, top, new Vector2(0f, -34f), new Vector2(440f, 34f), 23f, BarUi.White, "NEW OUTFIT");
        BarUi.Text(card, top, new Vector2(0f, -78f), new Vector2(440f, 48f), 35f, BarUi.White, Outfits.All[outfit].Name);
        BarUi.Button(card, bottom, new Vector2(-112f, 56f), new Vector2(210f, 66f), BarUi.Red, "WEAR IT", 26f, () => Next(true));
        BarUi.Button(card, bottom, new Vector2(112f, 56f), new Vector2(210f, 66f), BarUi.Wood, "LATER", 26f, () => Next(false));
    }

    private void Next(bool wears)
    {
        if (wears)
        {
            jimmy.WearOutfit(Outfits.WonNow[shown]);
            DataManager.Instance.SaveGlobalData();
        }

        if (++shown < Outfits.WonNow.Count)
        {
            Fill();
            return;
        }

        jimmy.ShowOutfit(Outfits.Current);
        Destroy(gameObject);
        after();
    }
}
