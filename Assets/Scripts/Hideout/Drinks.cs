using UnityEngine;

/// <summary>The drinks at the bar. One at a time, and it is gone after the job.</summary>
public static class Drinks
{
    public class Drink
    {
        public string Name;
        public string Note;
        public int Price;
        public string Color;
    }

    public const int None = 0, Espresso = 1, SlowGin = 2, IronFlask = 3, LuckyCannoli = 4;

    public static readonly Drink[] All =
    {
        null,
        new Drink { Name = "ESPRESSO", Note = "The aiming ring fills a third faster.", Price = 40, Color = "#6B4226" },
        new Drink { Name = "SLOW GIN", Note = "Everyone needs two more seconds to shoot.", Price = 60, Color = "#3D8C72" },
        new Drink { Name = "IRON FLASK", Note = "Stops one bullet.", Price = 90, Color = "#6F7F95" },
        new Drink { Name = "LUCKY CANNOLI", Note = "Double cash if you win.", Price = 50, Color = "#C98A2B" }
    };

    public static int Current
    {
        get { return DataManager.Instance.CurrentGlobalData.Drink; }
    }

    /// <summary>The bar gets dearer with every chapter, because the jobs pay more too.</summary>
    public static int PriceOf(int drink)
    {
        int chapter = DataManager.Instance.CurrentGlobalData.LevelIndex / JobCatalog.JobsPerChapter;
        return All[drink].Price + All[drink].Price * Mathf.Min(chapter, 7) * 3 / 10 / 5 * 5;
    }

    public static bool Has(int drink)
    {
        return Current == drink;
    }

    public static bool Buy(int drink)
    {
        if (Current != None || !DataManager.Instance.Pay(PriceOf(drink)))
            return false;

        DataManager.Instance.CurrentGlobalData.Drink = drink;
        DataManager.Instance.SaveGlobalData();
        return true;
    }
}
