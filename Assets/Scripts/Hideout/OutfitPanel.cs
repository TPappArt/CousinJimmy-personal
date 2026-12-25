using TMPro;
using UnityEngine;

/// <summary>The wardrobe: Jimmy stands in front of the camera and tries on one outfit after the other.</summary>
public class OutfitPanel : MonoBehaviour
{
    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f), left = new Vector2(0f, 0.5f), right = new Vector2(1f, 0.5f);

    private RectTransform card;
    private TextMeshProUGUI count;
    private HumanItemsManagementHolder jimmy;
    private int index;

    public static void Open()
    {
        BarUi.Canvas("OutfitPanel", 10).gameObject.AddComponent<OutfitPanel>().Build();
    }

    private void Build()
    {
        jimmy = GameManager.Instance.RequestPlayerScript().GetComponent<HumanItemsManagementHolder>();
        index = Outfits.Current;

        RectTransform head = BarUi.Box(transform, new Vector2(0f, 1f), new Vector2(158f, -56f), new Vector2(280f, 76f), BarUi.Dark).rectTransform;
        BarUi.Text(head, middle, new Vector2(0f, 12f), new Vector2(260f, 40f), 32f, BarUi.White, "OUTFITS");
        count = BarUi.Text(head, middle, new Vector2(0f, -21f), new Vector2(260f, 24f), 17f, BarUi.White, "");
        BarUi.Button(transform, new Vector2(1f, 1f), new Vector2(-48f, -138f), new Vector2(64f, 64f), BarUi.Red, "X", 26f, Close);
        BarUi.Button(transform, left, new Vector2(48f, 20f), new Vector2(68f, 96f), BarUi.Red, "<", 38f, () => Turn(-1));
        BarUi.Button(transform, right, new Vector2(-48f, 20f), new Vector2(68f, 96f), BarUi.Red, ">", 38f, () => Turn(1));
        card = BarUi.Box(transform, bottom, new Vector2(0f, 134f), new Vector2(480f, 212f), BarUi.Dark).rectTransform;
        Fill();
    }

    private void Turn(int by)
    {
        index = (index + by + Outfits.All.Length) % Outfits.All.Length;
        jimmy.ShowOutfit(index);
        Fill();
    }

    private void Fill()
    {
        int owned = 0;

        for (int i = 1; i < Outfits.All.Length; ++i)
            owned += Outfits.Owns(i) ? 1 : 0;

        count.text = owned + " OF " + (Outfits.All.Length - 1) + " IN THE CLOSET";
        Outfits.Outfit outfit = Outfits.All[index];
        BarUi.Clear(card);
        BarUi.Text(card, top, new Vector2(0f, -36f), new Vector2(440f, 44f), 32f, BarUi.White, outfit.Name);
        BarUi.Text(card, top, new Vector2(0f, -78f), new Vector2(440f, 40f), 19f, BarUi.White, Outfits.Owns(index) && index > 0 ? "It is yours." : Outfits.How(index));
        Vector2 place = new Vector2(index == 0 ? -112f : 0f, 56f), size = new Vector2(index == 0 ? 210f : 280f, 66f);

        if (index == 0)
            BarUi.Button(card, bottom, new Vector2(112f, 56f), size, BarUi.Wood, "MIX IT", 25f, Mix);

        if (index == Outfits.Current)
            BarUi.Text(card, bottom, place, size, 25f, BarUi.White, "WEARING IT");
        else if (Outfits.Owns(index))
            BarUi.Button(card, bottom, place, size, BarUi.Red, "WEAR IT", 27f, Wear);
        else if (outfit.Way == Outfits.Way.Cash)
        {
            int cash = DataManager.Instance.CurrentGlobalData.Currency;
            BarUi.Button(card, bottom, place, size, cash >= outfit.Need ? BarUi.Red : BarUi.Grey, "BUY FOR " + outfit.Need, 25f, Buy);
            BarUi.Text(card, bottom, new Vector2(0f, 13f), new Vector2(400f, 20f), 15f, BarUi.White, "You have " + cash + ".");
        }
        else
            BarUi.Text(card, bottom, place, size, 25f, BarUi.White, "NOT YOURS YET");
    }

    private void Wear()
    {
        jimmy.WearOutfit(index);
        DataManager.Instance.SaveGlobalData();
        Fill();
    }

    private void Buy()
    {
        if (Outfits.Buy(index))
            Wear();
    }

    private void Mix()
    {
        jimmy.WearOutfit(0);
        Destroy(gameObject);
        GameUiManager.Instance.OpenMix();
    }

    private void Close()
    {
        jimmy.ShowOutfit(Outfits.Current);
        Destroy(gameObject);
        GameUiManager.Instance.CloseClothes();
    }
}
