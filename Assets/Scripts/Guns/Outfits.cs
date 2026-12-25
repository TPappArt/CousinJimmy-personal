using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What Jimmy can wear from hat to shoes. Every boss leaves him something, suitcases turn up in
/// the jobs, a few are for sale and a few are for the stars. Tools/Models/outfits.py draws them all.
/// </summary>
public static class Outfits
{
    public enum Way { Mine, Boss, Case, Cash, Stars }

    public class Outfit
    {
        public string Name;
        public Way Way;
        public int Need;             // the job of the boss, the price or the number of stars

        // Which of the original clothes, in the order of HumanItemsManagementHolder, and a colour
        // for each of their materials.
        public int Suit, Pants, Shoes, Hat;
        public string SuitColors, PantsColors, ShoesColors, HatColors;
        public string HatModel;      // one of Resources/Models/Props instead
        public int Glasses;
    }

    // Suit 0 is a jacket (shirt, jacket), 1 a waistcoat (shirt, waistcoat, tie, straps), 2 a long
    // coat (shirt, coat, tie, waistcoat). Hat 1 is a bowler, 2 a fedora (both: hat, band), 3 a cap
    // (cap, badge, visor).
    public static readonly Outfit[] All =
    {
        new Outfit { Name = "MY OWN MIX", Way = Way.Mine },
        new Outfit { Name = "SUNDAY SAL", Way = Way.Boss, Need = 4, Suit = 2, SuitColors = "#F4EBD6 #7A1F33 #262A33 #D9A441", Pants = 0, PantsColors = "#4A1522", Shoes = 0, ShoesColors = "#262A33 #F4EBD6", Hat = 1, HatColors = "#7A1F33 #D9A441" },
        new Outfit { Name = "THE THIRD TWIN", Way = Way.Boss, Need = 9, Suit = 0, SuitColors = "#262A33 #F7F4EC", Pants = 0, PantsColors = "#262A33", Shoes = 0, ShoesColors = "#262A33 #F7F4EC", Hat = 2, HatColors = "#F7F4EC #262A33", Glasses = 1 },
        new Outfit { Name = "CAPTAIN JIMMY", Way = Way.Boss, Need = 14, Suit = 0, SuitColors = "#F7F4EC #1F3B73", Pants = 0, PantsColors = "#F7F4EC", Shoes = 1, ShoesColors = "#262A33", Hat = 3, HatColors = "#F7F4EC #F2B632 #1F3B73" },
        new Outfit { Name = "OFFICER NOBODY", Way = Way.Boss, Need = 19, Suit = 1, SuitColors = "#6FA8DC #22335C #262A33 #262A33", Pants = 0, PantsColors = "#22335C", Shoes = 1, ShoesColors = "#262A33", Hat = 3, HatColors = "#22335C #F2B632 #262A33", Glasses = 1 },
        new Outfit { Name = "SHORT FUSE", Way = Way.Boss, Need = 24, Suit = 1, SuitColors = "#3C4350 #FF7A1F #FF7A1F #FFE14A", Pants = 1, PantsColors = "#3E5C8A #5E3722 #AEB9C5", Shoes = 2, ShoesColors = "#8A5236 #5E3722 #8A5236", HatModel = "hard_hat" },
        new Outfit { Name = "LORD JAMES", Way = Way.Boss, Need = 29, Suit = 2, SuitColors = "#FFFFFF #262A33 #C9393B #F4EBD6", Pants = 0, PantsColors = "#5B6470", Shoes = 0, ShoesColors = "#262A33 #FFFFFF", HatModel = "hat_top" },
        new Outfit { Name = "HIGH ROLLER", Way = Way.Boss, Need = 34, Suit = 0, SuitColors = "#F2B632 #6B2FA0", Pants = 0, PantsColors = "#6B2FA0", Shoes = 0, ShoesColors = "#F2B632 #262A33", Hat = 2, HatColors = "#6B2FA0 #F2B632", Glasses = 1 },
        new Outfit { Name = "KING OF NEW YORK", Way = Way.Boss, Need = 39, Suit = 2, SuitColors = "#FFFFFF #B3202E #F2B632 #F2B632", Pants = 0, PantsColors = "#262A33", Shoes = 2, ShoesColors = "#F2B632 #B3202E #B3202E", HatModel = "crown" },
        new Outfit { Name = "HO HO HEIST", Way = Way.Case, Suit = 2, SuitColors = "#FFFFFF #D3242F #FFFFFF #D3242F", Pants = 0, PantsColors = "#D3242F", Shoes = 2, ShoesColors = "#262A33 #262A33 #262A33", HatModel = "santa_hat" },
        new Outfit { Name = "BEACH DAY", Way = Way.Case, Suit = 1, SuitColors = "#FFFFFF #FF8FA8 #3FB8AF #F0D58C", Pants = 0, PantsColors = "#F0D58C", Shoes = 1, ShoesColors = "#B9713A", HatModel = "boater" },
        new Outfit { Name = "NONNA'S COOK", Way = Way.Case, Suit = 0, SuitColors = "#C9393B #FFFFFF", Pants = 0, PantsColors = "#5B6470", Shoes = 1, ShoesColors = "#262A33", HatModel = "chef_hat" },
        new Outfit { Name = "LUCK OF THE IRISH", Way = Way.Case, Suit = 2, SuitColors = "#FFFFFF #1F8A4C #F2952E #8FD06A", Pants = 0, PantsColors = "#14603A", Shoes = 0, ShoesColors = "#262A33 #F2B632", HatModel = "hat_lucky" },
        new Outfit { Name = "LODGE BROTHER", Way = Way.Case, Suit = 0, SuitColors = "#FFFFFF #1E6F78", Pants = 0, PantsColors = "#174D54", Shoes = 0, ShoesColors = "#262A33 #F2B632", HatModel = "fez" },
        new Outfit { Name = "GREY WOLF", Way = Way.Cash, Need = 800, Suit = 0, SuitColors = "#F7F4EC #6E7783", Pants = 0, PantsColors = "#6E7783", Shoes = 1, ShoesColors = "#262A33", Hat = 2, HatColors = "#6E7783 #262A33" },
        new Outfit { Name = "BLUE MONDAY", Way = Way.Cash, Need = 2000, Suit = 2, SuitColors = "#FFFFFF #2F6FB5 #F2B632 #9CCBF0", Pants = 0, PantsColors = "#1F4A80", Shoes = 0, ShoesColors = "#FFFFFF #1F4A80", Hat = 1, HatColors = "#2F6FB5 #FFFFFF" },
        new Outfit { Name = "SOLID GOLD", Way = Way.Cash, Need = 6000, Suit = 0, SuitColors = "#F7F4EC #F2B632", Pants = 0, PantsColors = "#F2B632", Shoes = 0, ShoesColors = "#F2B632 #F7F4EC", HatModel = "hat_top_white", Glasses = 1 },
        new Outfit { Name = "THE GHOST", Way = Way.Stars, Need = 40, Suit = 2, SuitColors = "#DDE3EA #FFFFFF #AEB9C5 #DDE3EA", Pants = 0, PantsColors = "#FFFFFF", Shoes = 1, ShoesColors = "#DDE3EA", Hat = 2, HatColors = "#FFFFFF #AEB9C5" },
    };

    /// <summary>What was won in this job, for the page after it.</summary>
    public static readonly List<int> WonNow = new List<int>();

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    public static bool Owns(int outfit)
    {
        return All[outfit].Way == Way.Mine || Data.Outfits[outfit] == 1;
    }

    /// <summary>Which one he wears, 0: his own mix.</summary>
    public static int Current
    {
        get { return Data.Outfit < All.Length && Owns(Data.Outfit) ? Data.Outfit : 0; }
    }

    public static int StarsWon
    {
        get
        {
            int stars = 0;

            foreach (int job in Data.JobStars)
                stars += job;

            return stars;
        }
    }

    /// <summary>How to get it, in a few words.</summary>
    public static string How(int index)
    {
        Outfit outfit = All[index];

        switch (outfit.Way)
        {
            case Way.Boss: return "Beat " + JobCatalog.All[outfit.Need].Name + ", job " + (outfit.Need + 1) + ".";
            case Way.Case: return "Shoot the suitcase. One turns up every few jobs.";
            case Way.Cash: return "For sale, right here.";
            case Way.Stars: return "Win " + outfit.Need + " stars. You have " + StarsWon + ".";
            default: return "Every piece as you like it.";
        }
    }

    public static bool Buy(int outfit)
    {
        if (Owns(outfit) || !DataManager.Instance.Pay(All[outfit].Need))
            return false;

        Data.Outfits[outfit] = 1;
        return true;
    }

    public static void StartJob()
    {
        WonNow.Clear();
    }

    /// <summary>The outfit in the suitcase of this job, or 0.</summary>
    public static int OnMap()
    {
        if (Data.NextSuitcase > 1)
            return 0;

        List<int> missing = new List<int>();

        for (int i = 0; i < All.Length; ++i)
        {
            if (All[i].Way == Way.Case && !Owns(i))
                missing.Add(i);
        }

        return missing.Count == 0 ? 0 : missing[Random.Range(0, missing.Count)];
    }

    public static void Find(int outfit)
    {
        Data.Outfits[outfit] = 1;
        Data.NextSuitcase = Random.Range(3, 5) + 1; // this job still counts one down
        WonNow.Add(outfit);
        DataManager.Instance.SaveGlobalData();
    }

    /// <summary>After a win, when the stars are counted.</summary>
    public static void EndJob()
    {
        if (Data.NextSuitcase > 1)
            --Data.NextSuitcase;

        HandOut(Data, WonNow);
    }

    /// <summary>Gives him what he has earned. Bosses that he beat before there were outfits count too.</summary>
    public static void HandOut(DataManager.GlobalData data, List<int> news)
    {
        int stars = 0;

        foreach (int job in data.JobStars)
            stars += job;

        for (int i = 0; i < All.Length; ++i)
        {
            bool earned = All[i].Way == Way.Boss && data.JobStars[All[i].Need] > 0 || All[i].Way == Way.Stars && stars >= All[i].Need;

            if (!earned || data.Outfits[i] == 1)
                continue;

            data.Outfits[i] = 1;

            if (news != null)
                news.Add(i);
        }
    }
}
