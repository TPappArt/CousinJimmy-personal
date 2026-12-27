using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// How Jimmy gets new guns. Every second or third job has a blueprint floating over a fight.
/// He works on two at a time, and starts on a new one by himself while there is room: then
/// everything he does in a job counts for them, until the points are full and the gun is his.
/// In the gun cabinet he can swap them. The points stay on a blueprint that is put away.
/// </summary>
public static class Blueprints
{
    public const int AtOnce = 2;
    public const int ForDodge = 15, ForHeadshot = 10, ForKeg = 20, ForCrate = 15, ForThrown = 10;

    /// <summary>What happened in this job, for the page after it.</summary>
    public static int Earned { get; private set; }
    public static int FoundNow { get; private set; }
    public static readonly List<int> FinishedNow = new List<int>();

    /// <summary>The guns that the points of this job went to.</summary>
    public static int[] WorkedOn { get; private set; }

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    public static void StartJob()
    {
        Earned = FoundNow = 0;
        FinishedNow.Clear();
        FillUp();
    }

    // No points should go to waste while a blueprint lies in the drawer. The one that is nearest
    // to a gun goes first.
    private static void FillUp()
    {
        while (HasRoom)
        {
            int best = -1;

            for (int i = 0; i < Arsenal.All.Length; ++i)
            {
                if (IsFound(i) && !Arsenal.Owns(i) && !IsCollecting(i) && (best < 0 || Part(i) > Part(best)))
                    best = i;
            }

            if (best < 0)
                return;

            Toggle(best);
        }
    }

    public static bool IsFound(int gun)
    {
        return Data.Blueprints[gun] == 1;
    }

    public static bool IsCollecting(int gun)
    {
        return System.Array.IndexOf(Data.Collecting, gun) >= 0;
    }

    public static bool HasRoom
    {
        get { return Data.Collecting.Length < AtOnce; }
    }

    public static bool IsAnyCollecting
    {
        get { return Data.Collecting.Length > 0; }
    }

    public static int[] Collecting
    {
        get { return (int[])Data.Collecting.Clone(); }
    }

    public static int PointsOf(int gun)
    {
        return Mathf.Min(Data.BlueprintPoints[gun], Arsenal.All[gun].Points);
    }

    public static float Part(int gun)
    {
        return PointsOf(gun) / (float)Arsenal.All[gun].Points;
    }

    /// <summary>There is a blueprint in the drawer and room to work on it.</summary>
    public static bool IsOneWaiting
    {
        get
        {
            for (int i = 0; i < Arsenal.All.Length; ++i)
            {
                if (HasRoom && IsFound(i) && !Arsenal.Owns(i) && !IsCollecting(i))
                    return true;
            }

            return false;
        }
    }

    /// <summary>Starts or stops collecting points for a gun.</summary>
    public static void Toggle(int gun)
    {
        List<int> now = new List<int>(Data.Collecting);

        if (!now.Remove(gun))
        {
            if (!HasRoom || !IsFound(gun) || Arsenal.Owns(gun))
                return;

            now.Add(gun);
        }

        Data.Collecting = now.ToArray();
        DataManager.Instance.SaveGlobalData();
    }

    /// <summary>The gun whose blueprint is somewhere in this job, or 0.</summary>
    public static int OnMap()
    {
        if (Data.NextBlueprint > 1)
            return 0;

        if (Preview.Blueprint > 0)
            return Preview.Blueprint;

        List<int> missing = new List<int>();

        for (int i = 1; i < Arsenal.All.Length; ++i)
        {
            if (!IsFound(i) && !Arsenal.Owns(i))
                missing.Add(i);
        }

        // Any of the three cheapest, so that the best guns do not come first.
        missing.Sort((a, b) => Arsenal.All[a].Points.CompareTo(Arsenal.All[b].Points));
        return missing.Count == 0 ? 0 : missing[Random.Range(0, Mathf.Min(3, missing.Count))];
    }

    public static void Find(int gun)
    {
        FoundNow = gun;
        Data.Blueprints[gun] = 1;
        Data.NextBlueprint = Random.Range(2, 4) + 1; // this job still counts one down
        FillUp();
        DataManager.Instance.SaveGlobalData();
    }

    public static void Earn(int points)
    {
        if (IsAnyCollecting)
            Earned += points;
    }

    /// <summary>The job is over. Points count after a lost one too.</summary>
    public static void EndJob(bool isWon)
    {
        WorkedOn = Collecting;

        foreach (int gun in WorkedOn)
        {
            Data.BlueprintPoints[gun] += Earned;

            if (Data.BlueprintPoints[gun] < Arsenal.All[gun].Points)
                continue;

            Toggle(gun);
            Data.PlayerLockedGunsData[gun] = 1;
            FinishedNow.Add(gun);
        }

        FillUp();

        if (isWon && Data.NextBlueprint > 1)
            --Data.NextBlueprint;

        DataManager.Instance.SaveGlobalData();
    }

    /// <summary>
    /// Saves from before the blueprints: the gun that was on its way keeps its percentage.
    /// </summary>
    public static void Upgrade(DataManager.GlobalData data)
    {
        if (data.Blueprints.Length > 0)
        {
            System.Array.Resize(ref data.Blueprints, Arsenal.All.Length);
            System.Array.Resize(ref data.BlueprintPoints, Arsenal.All.Length);
            return;
        }

        data.Blueprints = new int[Arsenal.All.Length];
        data.BlueprintPoints = new int[Arsenal.All.Length];
        int next = data.NextGunToUnlockIndex;

        if (next > 2 || data.PlayerUnlockedGunsProgress[next] <= 0f)
            return;

        data.Blueprints[next] = 1;
        data.BlueprintPoints[next] = (int)(Arsenal.All[next].Points * Mathf.Clamp01(data.PlayerUnlockedGunsProgress[next] / 100f));
        data.Collecting = new[] { next };
    }
}
