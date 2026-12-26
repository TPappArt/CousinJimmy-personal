using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// The wardrobe. Jimmy stands in front of the camera and tries on whole outfits, or puts his own
/// mix together from hat to shoes.
/// </summary>
public class OutfitPanel : MonoBehaviour
{
    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f), left = new Vector2(0f, 0.5f), right = new Vector2(1f, 0.5f);
    private static readonly string[] partNames = { "HAT", "EYES", "BEARD", "TOP", "PANTS", "SHOES" };

    private RectTransform card;
    private TextMeshProUGUI count;
    private HumanItemsManagementHolder jimmy;
    private int index;

    // The mixing tab: the part that the arrows change, and the piece that is tried on.
    private bool mixes;
    private Wardrobe.Part part;
    private List<Wardrobe.Piece> pieces;
    private int piece;

    public static void Open()
    {
        BarUi.Canvas("OutfitPanel", 10).gameObject.AddComponent<OutfitPanel>().Build();
    }

    private void Build()
    {
        jimmy = GameManager.Instance.RequestPlayerScript().GetComponent<HumanItemsManagementHolder>();
        index = Outfits.Current;

        RectTransform head = BarUi.Box(transform, new Vector2(0f, 1f), new Vector2(158f, -56f), new Vector2(280f, 76f), BarUi.Dark).rectTransform;
        BarUi.Text(head, middle, new Vector2(0f, 12f), new Vector2(260f, 40f), 32f, BarUi.White, "WARDROBE");
        count = BarUi.Text(head, middle, new Vector2(0f, -21f), new Vector2(260f, 24f), 17f, BarUi.White, "");
        BarUi.Button(transform, new Vector2(1f, 1f), new Vector2(-48f, -138f), new Vector2(64f, 64f), BarUi.Red, "X", 26f, Close);
        BarUi.Button(transform, left, new Vector2(48f, 20f), new Vector2(68f, 96f), BarUi.Red, "<", 38f, () => Turn(-1));
        BarUi.Button(transform, right, new Vector2(-48f, 20f), new Vector2(68f, 96f), BarUi.Red, ">", 38f, () => Turn(1));
        card = BarUi.Box(transform, bottom, new Vector2(0f, 146f), new Vector2(500f, 276f), BarUi.Dark).rectTransform;
        Fill();
    }

    private void Turn(int by)
    {
        if (mixes)
        {
            piece = (piece + by + pieces.Count) % pieces.Count;
            TryOn();
        }
        else
        {
            index = (index + by + Outfits.All.Length) % Outfits.All.Length;
            jimmy.ShowOutfit(index);
        }

        Fill();
    }

    private void Fill()
    {
        BarUi.Clear(card);
        BarUi.Button(card, top, new Vector2(-122f, -34f), new Vector2(232f, 50f), mixes ? BarUi.Wood : BarUi.Green, "OUTFITS", 22f, () => Show(false));
        BarUi.Button(card, top, new Vector2(122f, -34f), new Vector2(232f, 50f), mixes ? BarUi.Green : BarUi.Wood, "MIX", 22f, () => Show(true));

        if (mixes)
            FillMix();
        else
            FillOutfits();
    }

    private void Show(bool mixing)
    {
        if (mixes == mixing)
            return;

        mixes = mixing;

        if (mixes)
        {
            Choose(part);
            return;
        }

        index = Outfits.Current;
        jimmy.ShowOutfit(index);
        Fill();
    }

    private void FillOutfits()
    {
        int owned = 0;

        for (int i = 1; i < Outfits.All.Length; ++i)
            owned += Outfits.Owns(i) ? 1 : 0;

        count.text = owned + " OF " + (Outfits.All.Length - 1) + " OUTFITS";
        Outfits.Outfit outfit = Outfits.All[index];
        bool isHis = Outfits.Owns(index), isOn = index == Outfits.Current;
        BarUi.Text(card, top, new Vector2(0f, -88f), new Vector2(460f, 42f), 31f, BarUi.White, outfit.Name);
        BarUi.Text(card, top, new Vector2(0f, -128f), new Vector2(460f, 40f), 19f, BarUi.White, isHis && index > 0 ? "It is yours. Mix it with anything you like." : Outfits.How(index));
        Vector2 size = new Vector2(224f, 66f), one = new Vector2(-119f, 56f), two = new Vector2(119f, 56f);

        if (isOn)
            BarUi.Text(card, bottom, one, size, 25f, BarUi.White, "WEARING IT");
        else if (isHis)
            BarUi.Button(card, bottom, one, size, BarUi.Red, "WEAR IT", 27f, Wear);
        else if (outfit.Way == Outfits.Way.Cash)
        {
            BarUi.Button(card, bottom, new Vector2(0f, 60f), new Vector2(280f, 62f), CanPay(outfit.Need) ? BarUi.Red : BarUi.Grey, "BUY FOR $" + outfit.Need, 25f, Buy);
            ShowCash();
        }
        else
            BarUi.Text(card, bottom, new Vector2(0f, 56f), new Vector2(280f, 66f), 25f, BarUi.White, "NOT YOURS YET");

        if (isHis)
            BarUi.Button(card, bottom, two, size, BarUi.Wood, "MIX IT", 25f, MixIt);
    }

    private void FillMix()
    {
        for (int i = 0; i < partNames.Length; ++i)
        {
            Wardrobe.Part which = (Wardrobe.Part)i;
            BarUi.Button(card, top, new Vector2((i - 2.5f) * 80f, -86f), new Vector2(75f, 42f), which == part ? BarUi.Red : BarUi.Wood, partNames[i], 16f, () => Choose(which));
        }

        Wardrobe.Piece now = pieces[piece];
        count.text = partNames[(int)part] + " " + (piece + 1) + " OF " + pieces.Count;
        BarUi.Text(card, top, new Vector2(0f, -140f), new Vector2(460f, 44f), 30f, BarUi.White, now.Name);

        if (Wardrobe.Owns(now))
        {
            BarUi.Text(card, bottom, new Vector2(0f, 56f), new Vector2(440f, 50f), 21f, BarUi.White, "WEARING IT");
            return;
        }

        BarUi.Button(card, bottom, new Vector2(0f, 60f), new Vector2(280f, 62f), CanPay(now.Price) ? BarUi.Red : BarUi.Grey, "BUY FOR $" + now.Price, 25f, BuyPiece);
        ShowCash();
    }

    private void ShowCash()
    {
        BarUi.Text(card, bottom, new Vector2(0f, 14f), new Vector2(400f, 20f), 15f, BarUi.White, "You have $" + DataManager.Instance.CurrentGlobalData.Currency + ".");
    }

    private static bool CanPay(int price)
    {
        return DataManager.Instance.CurrentGlobalData.Currency >= price;
    }

    // Opens a part at the piece that he has on.
    private void Choose(Wardrobe.Part which)
    {
        part = which;
        pieces = Wardrobe.For(part);
        string worn = Wardrobe.Mix[(int)part].Id;
        piece = Mathf.Max(0, pieces.FindIndex(a => a.Id == worn));
        TryOn();
        Fill();
    }

    // What is his stays on at once, the rest is only to look at.
    private void TryOn()
    {
        if (Wardrobe.Owns(pieces[piece]))
        {
            Wardrobe.Pick(pieces[piece]);
            jimmy.WearOutfit(0);
            DataManager.Instance.SaveGlobalData();
            return;
        }

        Wardrobe.Piece[] mix = Wardrobe.Mix;
        mix[(int)part] = pieces[piece];
        jimmy.ShowPieces(mix);
    }

    private void BuyPiece()
    {
        Wardrobe.Piece wanted = pieces[piece];

        if (!Wardrobe.Buy(wanted))
            return;

        Wardrobe.Pick(wanted);
        Choose(part);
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

    // Goes on from this outfit.
    private void MixIt()
    {
        if (index > 0)
            Wardrobe.Pick(Wardrobe.Of(index));

        Show(true);
    }

    private void Close()
    {
        jimmy.ShowOutfit(Outfits.Current);
        Destroy(gameObject);
        GameUiManager.Instance.CloseClothes();
    }
}
