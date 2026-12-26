using UnityEngine;

/// <summary>What happened in the current job, for the stars and the cash.</summary>
public static class JobStats
{
    public static int Shots, Hits, Kills, Headshots;
    public static int Stars;
    public static bool FirstTime;

    /// <summary>So many pulls in a row have to hit something, then the next bullet is golden.</summary>
    public const int ForGold = 5;
    public const int GoldenPower = 3;

    private const float longestFlight = 0.7f; // seconds
    private static bool hasHit, wasGolden;
    private static float firedAt;

    /// <summary>Pulls of the trigger in a row that hit something.</summary>
    public static int Streak { get; private set; }

    public static bool IsGoldenNext { get { return Streak >= ForGold; } }

    /// <summary>Jimmy pulls the trigger. True when this one is golden.</summary>
    public static bool Pull()
    {
        ++Shots;
        hasHit = false;
        firedAt = Time.unscaledTime;
        wasGolden = IsGoldenNext;

        if (wasGolden)
            Streak = 0;

        return wasGolden;
    }

    /// <summary>One bullet hit something.</summary>
    public static void Hit()
    {
        ++Hits;

        if (!hasHit && !wasGolden)
            ++Streak;

        hasHit = true;
    }

    /// <summary>Forgets the streak when the last bullet should have hit something by now.</summary>
    public static void CheckMiss()
    {
        if (!hasHit && Time.unscaledTime > firedAt + longestFlight)
            Streak = 0;
    }

    public static void Reset()
    {
        Shots = Hits = Kills = Headshots = Stars = Streak = 0;
        hasHit = true;
        wasGolden = false;
        FirstTime = false;
    }

    /// <summary>One star for winning, one for aiming well and one for a headshot in every third kill.</summary>
    public static int Count()
    {
        int stars = 1;

        if (Hits >= Shots * 0.75f)
            ++stars;

        if (Headshots > 0 && Headshots * 3 >= Kills)
            ++stars;

        return stars;
    }

    public static int Bonus(int job)
    {
        int bonus = 30 + job * 4 + (JobCatalog.All[job].Type == JobType.Boss ? 100 : 0);
        return FirstTime ? bonus : bonus / 3;
    }
}
