using UnityEngine;

/// <summary>What happened in the current job, for the stars and the cash.</summary>
public static class JobStats
{
    public static int Shots, Hits, Kills, Headshots;
    public static int Stars;
    public static bool FirstTime;

    public static void Reset()
    {
        Shots = Hits = Kills = Headshots = Stars = 0;
        FirstTime = false;
    }

    /// <summary>One star for winning, one for aiming well and one for a headshot in every fourth kill.</summary>
    public static int Count()
    {
        int stars = 1;

        if (Hits >= Shots * 0.75f)
            ++stars;

        if (Headshots > 0 && Headshots * 4 >= Kills)
            ++stars;

        return stars;
    }

    public static int Bonus(int job)
    {
        int bonus = 30 + job * 4 + (JobCatalog.All[job].Type == JobType.Boss ? 100 : 0);
        return FirstTime ? bonus : bonus / 3;
    }
}
