using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// The wardrobe. Jimmy stands above a list with pictures, like in the shop of the original game.
/// A tap puts something on him, whole outfits or single pieces from hat to shoes. What is not his
/// yet he only tries on.
/// </summary>
public class OutfitPanel : MonoBehaviour
{
    private const float cardHeight = 476f, cell = 116f, apart = 122f;
    private const int columns = 4;

    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);
    private static readonly string[] partNames = { "HAT", "EYES", "BEARD", "TOP", "PANTS", "SHOES" };
    private static readonly Color paper = new Color(0.95f, 0.89f, 0.76f);

    private RectTransform card, list;
    private TextMeshProUGUI count;
    private HumanItemsManagementHolder jimmy;
    private ClothesPhotos photos;
    private float scrolled;

    private bool mixes;
    private int outfit; // the one that he has on or tries on
    private Wardrobe.Part part;
    private Wardrobe.Piece piece;

    public static void Open()
    {
        BarUi.Canvas("OutfitPanel", 10).gameObject.AddComponent<OutfitPanel>().Build();
    }

    private void Build()
    {
        jimmy = GameManager.Instance.RequestPlayerScript().GetComponent<HumanItemsManagementHolder>();
        photos = ClothesPhotos.Create();
        outfit = Outfits.Current;

        RectTransform head = BarUi.Box(transform, new Vector2(0f, 1f), new Vector2(158f, -56f), new Vector2(280f, 76f), BarUi.Dark).rectTransform;
        BarUi.Text(head, middle, new Vector2(0f, 12f), new Vector2(260f, 40f), 32f, BarUi.White, "WARDROBE");
        count = BarUi.Text(head, middle, new Vector2(0f, -21f), new Vector2(260f, 24f), 17f, BarUi.White, "");
        BarUi.Button(transform, new Vector2(1f, 1f), new Vector2(-48f, -138f), new Vector2(64f, 64f), BarUi.Red, "X", 26f, Close);
        card = BarUi.Box(transform, bottom, new Vector2(0f, cardHeight / 2f + 8f), new Vector2(524f, cardHeight), BarUi.Dark).rectTransform;
        Fill();
    }

    private void Fill()
    {
        if (list != null)
            scrolled = list.anchoredPosition.y;

        BarUi.Clear(card);
        BarUi.Button(card, top, new Vector2(-126f, -32f), new Vector2(240f, 46f), mixes ? BarUi.Wood : BarUi.Green, "OUTFITS", 22f, () => Show(false));
        BarUi.Button(card, top, new Vector2(126f, -32f), new Vector2(240f, 46f), mixes ? BarUi.Green : BarUi.Wood, "MIX", 22f, () => Show(true));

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
        list = null;
        scrolled = 0f;

        if (mixes)
        {
            Choose(part);
            return;
        }

        outfit = Outfits.Current;
        jimmy.ShowOutfit(outfit);
        photos.Forget(0);
        Fill();
    }

    // The window for the pictures, between the buttons above and the name below.
    private void MakeList(float from, int items)
    {
        const float foot = 84f;
        float height = cardHeight - from - foot;
        list = BarUi.Scroll(card, top, new Vector2(0f, -from - height / 2f), new Vector2(columns * apart + 8f, height), Mathf.Ceil(items / (float)columns) * apart);
        list.anchoredPosition = new Vector2(0f, Mathf.Clamp(scrolled, 0f, list.sizeDelta.y - height));
    }

    private void Cell(int place, Texture picture, bool isChosen, bool isHis, string tag, UnityEngine.Events.UnityAction onClick)
    {
        Vector2 at = new Vector2((place % columns - (columns - 1) * 0.5f) * apart, -(place / columns + 0.5f) * apart);

        if (isChosen)
            BarUi.Box(list, top, at, Vector2.one * (cell + 4f), BarUi.Red).raycastTarget = false;

        UnityEngine.UI.Button button = BarUi.Button(list, top, at, Vector2.one * (cell - 6f), isHis ? paper : new Color(0.62f, 0.57f, 0.5f), "", 10f, onClick);
        BarUi.Photo(button.transform, middle, Vector2.zero, Vector2.one * (cell - 18f), picture).color = isHis ? Color.white : new Color(0.8f, 0.8f, 0.8f);

        if (tag == null)
            return;

        RectTransform label = BarUi.Box(button.transform, bottom, new Vector2(0f, 13f), new Vector2(cell - 22f, 24f), tag == "ON" ? BarUi.Green : BarUi.Dark).rectTransform;
        label.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        BarUi.Text(label, middle, Vector2.zero, new Vector2(cell - 30f, 21f), 17f, BarUi.White, tag);
    }

    // What the chosen one is called, and on the right what can be done with it.
    private void Foot(string name, string note)
    {
        TextMeshProUGUI title = BarUi.Text(card, bottom, new Vector2(-104f, 56f), new Vector2(290f, 30f), 23f, BarUi.White, name);
        TextMeshProUGUI words = BarUi.Text(card, bottom, new Vector2(-104f, 26f), new Vector2(290f, 32f), 15f, BarUi.White, note);
        title.alignment = words.alignment = TextAlignmentOptions.Left;
    }

    private void FootButton(string label, bool isOn, UnityEngine.Events.UnityAction onClick)
    {
        BarUi.Button(card, bottom, new Vector2(152f, 42f), new Vector2(196f, 58f), isOn ? BarUi.Red : BarUi.Grey, label, 23f, onClick);
    }

    private void FillOutfits()
    {
        int owned = 0;

        for (int i = 1; i < Outfits.All.Length; ++i)
            owned += Outfits.Owns(i) ? 1 : 0;

        count.text = owned + " OF " + (Outfits.All.Length - 1) + " OUTFITS";
        MakeList(66f, Outfits.All.Length);

        for (int i = 0; i < Outfits.All.Length; ++i)
        {
            int index = i;
            bool isHis = Outfits.Owns(i);
            string tag = i == Outfits.Current ? "ON" : isHis ? null : Outfits.All[i].Way == Outfits.Way.Cash ? "$" + Outfits.All[i].Need : "LOCKED";
            Cell(i, photos.Of(i), i == outfit, isHis, tag, () => PickOutfit(index));
        }

        Outfits.Outfit now = Outfits.All[outfit];
        bool owns = Outfits.Owns(outfit);
        Foot(now.Name, owns ? "It is yours." : Outfits.How(outfit));

        if (owns)
            FootButton("MIX IT", true, MixIt);
        else if (now.Way == Outfits.Way.Cash)
            FootButton("BUY  $" + now.Need, CanPay(now.Need), Buy);
    }

    private void PickOutfit(int index)
    {
        outfit = index;

        if (Outfits.Owns(index))
        {
            jimmy.WearOutfit(index);
            DataManager.Instance.SaveGlobalData();
        }
        else
        {
            jimmy.ShowOutfit(index);
        }

        Fill();
    }

    private void Buy()
    {
        if (Outfits.Buy(outfit))
            PickOutfit(outfit);
    }

    // Goes on from this outfit.
    private void MixIt()
    {
        if (outfit > 0)
            Wardrobe.Pick(Wardrobe.Of(outfit));

        Show(true);
    }

    private void FillMix()
    {
        for (int i = 0; i < partNames.Length; ++i)
        {
            Wardrobe.Part which = (Wardrobe.Part)i;
            BarUi.Button(card, top, new Vector2((i - 2.5f) * 84f, -84f), new Vector2(79f, 42f), which == part ? BarUi.Red : BarUi.Wood, partNames[i], 17f, () => Choose(which));
        }

        List<Wardrobe.Piece> pieces = Wardrobe.For(part);
        string worn = Wardrobe.Mix[(int)part].Id;
        count.text = pieces.Count + (part == Wardrobe.Part.Pants || part == Wardrobe.Part.Shoes ? " PAIRS" : " PIECES");
        MakeList(114f, pieces.Count);

        for (int i = 0; i < pieces.Count; ++i)
        {
            Wardrobe.Piece one = pieces[i];
            bool isHis = Wardrobe.Owns(one);
            Cell(i, photos.Of(one), one.Id == piece.Id, isHis, one.Id == worn ? "ON" : isHis ? null : "$" + one.Price, () => TryOn(one));
        }

        bool owns = Wardrobe.Owns(piece);
        Foot(piece.Name, owns ? "He has it on. Tap another one to change." : "Only trying it on. You have $" + DataManager.Instance.CurrentGlobalData.Currency + ".");

        if (!owns)
            FootButton("BUY  $" + piece.Price, CanPay(piece.Price), BuyPiece);
    }

    private static bool CanPay(int price)
    {
        return DataManager.Instance.CurrentGlobalData.Currency >= price;
    }

    // Opens a part at the piece that he has on.
    private void Choose(Wardrobe.Part which)
    {
        part = which;
        list = null;
        scrolled = 0f;
        TryOn(Wardrobe.Mix[(int)part]);
    }

    // What is his stays on at once, the rest is only to look at.
    private void TryOn(Wardrobe.Piece wanted)
    {
        piece = wanted;

        if (Wardrobe.Owns(piece))
        {
            Wardrobe.Pick(piece);
            jimmy.WearOutfit(0);
            DataManager.Instance.SaveGlobalData();
        }
        else
        {
            Wardrobe.Piece[] mix = Wardrobe.Mix;
            mix[(int)part] = piece;
            jimmy.ShowPieces(mix);
        }

        Fill();
    }

    private void BuyPiece()
    {
        if (Wardrobe.Buy(piece))
            TryOn(piece);
    }

    private void Close()
    {
        jimmy.ShowOutfit(Outfits.Current);
        Destroy(photos.gameObject);
        Destroy(gameObject);
        GameUiManager.Instance.CloseClothes();
    }
}
