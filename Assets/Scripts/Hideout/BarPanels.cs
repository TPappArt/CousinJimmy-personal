using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>The screens over the bar: the job board, the gun cabinet, the drinks and the shop.</summary>
public class BarPanels : MonoBehaviour
{
    public enum Kind { Jobs, Guns, Drinks, Shop }

    private static readonly Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f), left = new Vector2(0f, 0.5f), right = new Vector2(1f, 0.5f), bottom = new Vector2(0.5f, 0f);

    private static readonly Color Paper = new Color(0.16f, 0.33f, 0.56f);

    private Hideout hideout;
    private RectTransform canvas;
    private RectTransform content;
    private TextMeshProUGUI title, cash;
    private Kind kind;
    private int page;
    private bool sellsSkins;

    public bool IsOpen { get { return canvas.gameObject.activeSelf; } }

    public static BarPanels Create(Hideout hideout)
    {
        BarPanels panels = hideout.gameObject.AddComponent<BarPanels>();
        panels.hideout = hideout;
        panels.Build();
        return panels;
    }

    private void Build()
    {
        canvas = BarUi.Canvas("BarPanels", 10);
        BarUi.Fill(canvas, new Color(0.05f, 0.02f, 0.02f, 0.72f));
        BarUi.Box(canvas, middle, Vector2.zero, new Vector2(520f, 880f), BarUi.Gold);
        RectTransform panel = BarUi.Box(canvas, middle, Vector2.zero, new Vector2(510f, 870f), new Color(0.17f, 0.095f, 0.075f, 1f)).rectTransform;

        title = BarUi.Text(panel, top, new Vector2(0f, -42f), new Vector2(330f, 50f), 36f, BarUi.White, "");
        cash = BarUi.Text(panel, top, new Vector2(0f, -78f), new Vector2(330f, 26f), 18f, BarUi.White, "");
        BarUi.Button(panel, new Vector2(1f, 1f), new Vector2(-42f, -42f), new Vector2(54f, 54f), BarUi.Red, "X", 26f, Close);

        content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>();
        content.SetParent(panel, false);
        content.anchorMin = Vector2.zero;
        content.anchorMax = Vector2.one;
        content.offsetMin = content.offsetMax = Vector2.zero;
        canvas.gameObject.SetActive(false);
    }

    public void Open(Kind which)
    {
        kind = which;
        page = which == Kind.Jobs ? GameManager.Instance.JobIndex / JobCatalog.JobsPerChapter : which == Kind.Guns ? DataManager.Instance.ReturnPlayerDataIndexOfItems(0, 0) / gunsPerPage : 0;
        canvas.gameObject.SetActive(true);
        Fill();
    }

    public void Close()
    {
        canvas.gameObject.SetActive(false);
        hideout.Refresh();
    }

    private void Fill()
    {
        BarUi.Clear(content);
        cash.text = "CASH: " + DataManager.Instance.CurrentGlobalData.Currency;

        if (kind == Kind.Jobs)
            FillJobs();
        else if (kind == Kind.Guns)
            FillGuns();
        else if (kind == Kind.Shop)
            FillShop();
        else
            FillDrinks();

        hideout.Refresh();
    }

    private RectTransform Row(int index, float height, Color color)
    {
        return BarUi.Box(content, top, new Vector2(0f, -110f - height / 2f - index * (height + 8f)), new Vector2(480f, height), color).rectTransform;
    }

    private static void Label(RectTransform row, float y, float width, float height, float size, Color color, string words, float x = 20f)
    {
        TextMeshProUGUI text = BarUi.Text(row, left, new Vector2(x + width / 2f, y), new Vector2(width, height), size, color, words);
        text.alignment = TextAlignmentOptions.Left;
    }

    private void FillJobs()
    {
        title.text = "JOB BOARD";
        cash.text = "NONNA'S RECIPE: " + StoryCatalog.Pages + " OF " + StoryCatalog.AllPages + " PAGES";
        JobCatalog.Chapter chapter = JobCatalog.Chapters[page];
        RectTransform head = Row(0, 64f, BarUi.Wood);
        BarUi.Text(head, middle, Vector2.zero, new Vector2(320f, 50f), 26f, BarUi.White, "CHAPTER " + (page + 1) + "\n<size=70%>" + chapter.Name);

        if (page > 0)
            BarUi.Button(head, left, new Vector2(38f, 0f), new Vector2(56f, 48f), BarUi.Red, "<", 28f, () => Turn(-1));

        if (page < JobCatalog.Chapters.Length - 1)
            BarUi.Button(head, right, new Vector2(-38f, 0f), new Vector2(56f, 48f), BarUi.Red, ">", 28f, () => Turn(1));

        string comic = page == 0 ? "intro" : StoryCatalog.ComicOf(page);

        if (comic != null)
            BarUi.Button(content, bottom, new Vector2(page == 0 ? -118f : 0f, 26f), new Vector2(220f, 40f), BarUi.Wood, "WATCH TRAILER", 17f, () => StartCoroutine(Watch(comic)));

        if (page == 0 && StoryCatalog.ComicOf(0) != null)
            BarUi.Button(content, bottom, new Vector2(118f, 26f), new Vector2(220f, 40f), BarUi.Wood, "FAT SAL TRAILER", 17f, () => StartCoroutine(Watch(StoryCatalog.ComicOf(0))));

        for (int i = 0; i < JobCatalog.JobsPerChapter; ++i)
        {
            int index = page * JobCatalog.JobsPerChapter + i;
            JobCatalog.Job job = JobCatalog.All[index];
            bool open = JobCatalog.IsOpen(index), picked = SniperCatalog.Now < 0 && GameManager.Instance.JobIndex == index;

            RectTransform row = BarUi.Box(content, top, new Vector2(0f, -246f - i * 118f), new Vector2(480f, 108f), picked ? BarUi.Green : open ? BarUi.Wood : BarUi.Grey).rectTransform;
            Label(row, 26f, 300f, 34f, 23f, BarUi.White, (index + 1) + ". " + (open ? job.Name : "???"));
            Label(row, -8f, 300f, 24f, 16f, BarUi.White, JobCatalog.Title(job.Type));

            if (!open)
                continue;

            BarUi.Stars(row, left, new Vector2(62f, -35f), 24f, DataManager.Instance.StarsOf(index));

            if (picked)
                BarUi.Text(row, right, new Vector2(-72f, 0f), new Vector2(120f, 40f), 22f, BarUi.White, "PICKED");
            else
                BarUi.Button(row, right, new Vector2(-72f, 0f), new Vector2(116f, 58f), BarUi.Red, "PICK", 22f, () => Pick(index));
        }

        for (int i = 0; i < SniperCatalog.All.Length; ++i)
        {
            if ((SniperCatalog.All[i].After - 1) / JobCatalog.JobsPerChapter == page)
                FillSniper(i);
        }
    }

    // The one of this chapter, under its jobs.
    private void FillSniper(int contract)
    {
        bool open = SniperCatalog.IsOpen(contract), picked = SniperCatalog.Now == contract;
        RectTransform row = BarUi.Box(content, top, new Vector2(0f, -800f), new Vector2(480f, 46f), picked ? BarUi.Green : open ? BarUi.Wood : BarUi.Grey).rectTransform;
        Label(row, 0f, 250f, 34f, 18f, BarUi.White, "SNIPER: " + (open ? SniperCatalog.All[contract].Name : "???"), 16f);

        if (!open)
            return;

        BarUi.Stars(row, right, new Vector2(-164f, 0f), 22f, DataManager.Instance.CurrentGlobalData.SniperStars[contract]);

        if (picked)
            BarUi.Text(row, right, new Vector2(-66f, 0f), new Vector2(110f, 34f), 18f, BarUi.White, "PICKED");
        else
            BarUi.Button(row, right, new Vector2(-66f, 2f), new Vector2(104f, 36f), BarUi.Red, "PICK", 18f, () => PickSniper(contract));
    }

    private void PickSniper(int contract)
    {
        SniperCatalog.Pick(contract);
        Fill();
    }

    private IEnumerator Watch(string comic)
    {
        yield return Comic.Play(comic);
    }

    private void Turn(int by)
    {
        page += by;
        Fill();
    }

    private void Pick(int index)
    {
        SniperCatalog.PutOff();
        GameManager.Instance.PickJob(index);
        Fill();
    }

    private const int gunsPerPage = 6;

    private void FillGuns()
    {
        title.text = "GUN CABINET";
        cash.text = "WORKING ON " + Blueprints.Collecting.Length + " OF " + Blueprints.AtOnce + " BLUEPRINTS";
        int current = DataManager.Instance.ReturnPlayerDataIndexOfItems(0, 0);

        for (int i = page * gunsPerPage; i < Mathf.Min((page + 1) * gunsPerPage, Arsenal.All.Length); ++i)
        {
            int index = i;
            Arsenal.Gun gun = Arsenal.All[i];
            bool owned = Arsenal.Owns(i), found = Blueprints.IsFound(i);
            RectTransform row = Row(i % gunsPerPage, 84f, i == current ? BarUi.Green : owned ? BarUi.Wood : found ? Paper : BarUi.Grey);
            GunPicture(row, i, new Vector2(60f, 0f));
            Label(row, 26f, 236f, 28f, 21f, BarUi.White, gun.Name, 122f);
            Label(row, -1f, 236f, 32f, 13f, BarUi.White, owned || !found ? gun.Note : Arsenal.Feel(gun) + ", power " + Arsenal.Power(gun) + ". " + gun.Note, 122f);

            if (owned || !found)
                Label(row, -28f, 236f, 20f, 13f, BarUi.White, Arsenal.Feel(gun) + "   Power " + Arsenal.Power(gun) + "   Aim " + gun.AimTime.ToString("0.0") + "s   Rest " + gun.Cooldown.ToString("0.0") + "s", 122f);

            if (i == current)
                BarUi.Text(row, right, new Vector2(-66f, 0f), new Vector2(110f, 40f), 19f, BarUi.White, "IN HAND");
            else if (owned)
                BarUi.Button(row, right, new Vector2(-66f, 0f), new Vector2(108f, 52f), BarUi.Red, "TAKE", 20f, () => Take(index));
            else if (found)
                BlueprintRow(row, index);
            else
                BarUi.Text(row, right, new Vector2(-66f, 0f), new Vector2(110f, 50f), 14f, BarUi.White, "BLUEPRINT NOT FOUND");
        }

        int last = (Arsenal.All.Length - 1) / gunsPerPage;
        BarUi.Text(content, bottom, new Vector2(0f, 128f), new Vector2(200f, 40f), 22f, BarUi.White, "PAGE " + (page + 1) + " OF " + (last + 1));

        if (page > 0)
            BarUi.Button(content, bottom, new Vector2(-150f, 128f), new Vector2(110f, 60f), BarUi.Red, "<", 30f, () => Turn(-1));

        if (page < last)
            BarUi.Button(content, bottom, new Vector2(150f, 128f), new Vector2(110f, 60f), BarUi.Red, ">", 30f, () => Turn(1));

        BarUi.Text(content, bottom, new Vector2(0f, 60f), new Vector2(470f, 40f), 15f, BarUi.White, "Blueprints turn up in the jobs. The points stay on one that you put away.");
    }

    /// <summary>The gun on a light plate. Only its shadow while the blueprint is not found.</summary>
    public static void GunPicture(RectTransform row, int gun, Vector2 position)
    {
        bool known = Arsenal.Owns(gun) || Blueprints.IsFound(gun);
        BarUi.Box(row, left, position, new Vector2(106f, 70f), known ? new Color(0.95f, 0.89f, 0.76f) : new Color(0.55f, 0.52f, 0.49f)).raycastTarget = false;
        BarUi.Picture(row, left, position, new Vector2(98f, 62f), Resources.Load<Sprite>("Icons/gun_" + gun)).color = known ? Color.white : new Color(0.16f, 0.14f, 0.14f);
    }

    // Two at a time: to start a third one, put one away first.
    private void BlueprintRow(RectTransform row, int gun)
    {
        RectTransform back = BarUi.Box(row, left, new Vector2(238f, -28f), new Vector2(232f, 20f), BarUi.Dark).rectTransform;
        RectTransform bar = BarUi.Box(back, left, new Vector2(3f, 0f), new Vector2(Mathf.Max(14f, 226f * Blueprints.Part(gun)), 14f), BarUi.Red).rectTransform;
        bar.pivot = left;
        bar.anchoredPosition = new Vector2(3f, 0f);
        BarUi.Text(back, middle, Vector2.zero, new Vector2(220f, 18f), 13f, BarUi.White, Blueprints.PointsOf(gun) + " / " + Arsenal.All[gun].Points);

        if (Blueprints.IsCollecting(gun))
            BarUi.Button(row, right, new Vector2(-66f, 0f), new Vector2(108f, 52f), BarUi.Wood, "PUT AWAY", 17f, () => ToggleBlueprint(gun));
        else if (Blueprints.HasRoom)
            BarUi.Button(row, right, new Vector2(-66f, 0f), new Vector2(108f, 52f), BarUi.Red, "WORK ON IT", 17f, () => ToggleBlueprint(gun));
        else
            BarUi.Text(row, right, new Vector2(-66f, 0f), new Vector2(110f, 50f), 13f, BarUi.White, "PUT ONE AWAY FIRST");
    }

    private void ToggleBlueprint(int gun)
    {
        Blueprints.Toggle(gun);
        Fill();
    }

    private static bool CanPay(int price)
    {
        return DataManager.Instance.CurrentGlobalData.Currency >= price;
    }

    private void Take(int index)
    {
        GameManager.Instance.RequestPlayerScript().GetComponent<HumanItemsManagementHolder>().OnChangePlayerItem(0, 0, index);
        DataManager.Instance.SaveGlobalData();
        Fill();
    }

    private void FillShop()
    {
        title.text = "THE SHOP";
        BarUi.Button(content, top, new Vector2(-122f, -124f), new Vector2(232f, 52f), sellsSkins ? BarUi.Wood : BarUi.Green, "FOR THE BAR", 21f, () => Sell(false));
        BarUi.Button(content, top, new Vector2(122f, -124f), new Vector2(232f, 52f), sellsSkins ? BarUi.Green : BarUi.Wood, "GUN SKINS", 21f, () => Sell(true));

        if (sellsSkins)
            FillSkins();
        else
            FillDecor();
    }

    private void Sell(bool skins)
    {
        sellsSkins = skins;
        Fill();
    }

    private RectTransform ShopRow(int index, float height, Color color)
    {
        return BarUi.Box(content, top, new Vector2(0f, -166f - height / 2f - index * (height + 7f)), new Vector2(480f, height), color).rectTransform;
    }

    private void FillDecor()
    {
        for (int i = 0; i < Decor.All.Length; ++i)
        {
            int index = i;
            RectTransform row = ShopRow(i, 60f, Decor.IsShown(i) ? BarUi.Green : BarUi.Wood);
            Label(row, 0f, 310f, 40f, 22f, BarUi.White, Decor.All[i].Name);

            if (Decor.Owns(i))
                BarUi.Button(row, right, new Vector2(-72f, 0f), new Vector2(124f, 46f), Decor.IsShown(i) ? BarUi.Wood : BarUi.Red, Decor.IsShown(i) ? "PUT AWAY" : "PUT UP", 17f, () => MoveDecor(index));
            else
                BarUi.Button(row, right, new Vector2(-72f, 0f), new Vector2(124f, 46f), CanPay(Decor.All[i].Price) ? BarUi.Red : BarUi.Grey, "$" + Decor.All[i].Price, 20f, () => BuyDecor(index));
        }
    }

    private void MoveDecor(int item)
    {
        Decor.Toggle(item);
        Fill();
    }

    private void BuyDecor(int item)
    {
        if (Decor.Buy(item))
            Fill();
    }

    private void FillSkins()
    {
        int gun = DataManager.Instance.ReturnPlayerDataIndexOfItems(0, 0);

        for (int i = 0; i < Skins.All.Length; ++i)
        {
            int index = i;
            Skins.Skin skin = Skins.All[i];
            bool isOn = Skins.Of(gun) == i;
            RectTransform row = ShopRow(i, 62f, isOn ? BarUi.Green : BarUi.Wood);
            BarUi.Box(row, left, new Vector2(48f, 0f), new Vector2(66f, 40f), i == 0 ? new Color(0.23f, 0.23f, 0.21f) : (Color)ModelLibrary.ParseColor(skin.Metal));
            BarUi.Box(row, left, new Vector2(62f, 0f), new Vector2(38f, 40f), i == 0 ? new Color(0.47f, 0.29f, 0.1f) : (Color)ModelLibrary.ParseColor(skin.Grip));
            Label(row, 0f, 240f, 40f, 22f, BarUi.White, skin.Name, 98f);

            if (isOn)
                BarUi.Text(row, right, new Vector2(-72f, 0f), new Vector2(120f, 40f), 19f, BarUi.White, "ON IT");
            else if (Skins.Owns(i))
                BarUi.Button(row, right, new Vector2(-72f, 0f), new Vector2(124f, 48f), BarUi.Red, "PUT ON", 19f, () => PutOnSkin(index));
            else
                BarUi.Button(row, right, new Vector2(-72f, 0f), new Vector2(124f, 48f), CanPay(skin.Price) ? BarUi.Red : BarUi.Grey, "$" + skin.Price, 20f, () => BuySkin(index));
        }

        BarUi.Text(content, bottom, new Vector2(0f, 46f), new Vector2(460f, 50f), 16f, BarUi.White, "For the gun in your hand: " + Arsenal.All[gun].Name + ".\nA skin that is yours fits all your guns.");
    }

    private void PutOnSkin(int skin)
    {
        int gun = DataManager.Instance.ReturnPlayerDataIndexOfItems(0, 0);
        Skins.PutOn(skin, gun);
        Take(gun);
    }

    private void BuySkin(int skin)
    {
        if (Skins.Buy(skin))
            PutOnSkin(skin);
    }

    private void FillDrinks()
    {
        title.text = "THE BAR";

        for (int i = 1; i < Drinks.All.Length; ++i)
        {
            int index = i;
            Drinks.Drink drink = Drinks.All[i];
            bool has = Drinks.Has(i);
            RectTransform row = Row(i - 1, 112f, has ? BarUi.Green : BarUi.Wood);
            Color liquid = ModelLibrary.ParseColor(drink.Color);
            BarUi.Box(row, left, new Vector2(46f, -4f), new Vector2(46f, 62f), new Color(1f, 1f, 1f, 0.35f));
            BarUi.Box(row, left, new Vector2(46f, -12f), new Vector2(38f, 40f), liquid);

            TextMeshProUGUI name = BarUi.Text(row, left, new Vector2(215f, 20f), new Vector2(240f, 34f), 24f, BarUi.White, drink.Name);
            TextMeshProUGUI note = BarUi.Text(row, left, new Vector2(215f, -18f), new Vector2(240f, 40f), 16f, BarUi.White, drink.Note);
            name.alignment = note.alignment = TextAlignmentOptions.Left;

            if (has)
                BarUi.Text(row, right, new Vector2(-66f, 0f), new Vector2(110f, 40f), 19f, BarUi.White, "POURED");
            else if (Drinks.Current == Drinks.None)
                BarUi.Button(row, right, new Vector2(-66f, 0f), new Vector2(108f, 58f), CanPay(Drinks.PriceOf(i)) ? BarUi.Red : BarUi.Dark, "BUY " + Drinks.PriceOf(i), 20f, () => BuyDrink(index));
        }

        BarUi.Text(content, top, new Vector2(0f, -620f), new Vector2(440f, 60f), 17f, BarUi.White, "One drink a job. It works until the job is over, won or lost.\nAnd stop knocking on Nonna's still!");
    }

    private void BuyDrink(int index)
    {
        if (Drinks.Buy(index))
            Fill();
    }
}
