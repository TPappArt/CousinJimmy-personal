using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Trying out any job in the browser: ?job=12 at the end of the page address opens job 12 with
/// a full purse, &amp;gun=6 puts a gun in Jimmy's hand and &amp;auto=1 lets the game aim by itself,
/// with &amp;dodge=1 it also gets out of the way. &amp;slow=6 lets it think for 0.6 seconds before
/// every new target, like a person does. It aims at the chest, with &amp;head=1 at the head.
/// &amp;outfit=6 puts on an outfit, &amp;case=1 puts a suitcase into the job.
/// &amp;rich=1 fills the purse and the bar, with &amp;skin=4 the gun is painted too.
/// &amp;bp=3 puts the blueprint of a gun into the job, and works on that of another one.
/// &amp;sniper=2 opens the second sniper job instead of one of the board, with auto and slow as well.
/// &amp;sniper=99 shows the one that is due after those jobs, like in a real game.
/// Nothing is saved then, so the real progress stays as it is.
/// </summary>
public static class Preview
{
    private const float autoRange = 17f;

    public static readonly bool IsOn = Read("job") > 0;
    public static readonly bool AutoAims = IsOn && Read("auto") > 0;
    public static readonly bool AutoDodges = IsOn && Read("dodge") > 0;

    private static bool AimsAtHeads { get { return Read("head") > 0; } }

    /// <summary>Changes the clocks of the enemies: &amp;pace=80 makes them a fifth shorter.</summary>
    public static float Pace { get { return IsOn && Read("pace") > 0 ? Read("pace") / 100f : 1f; } }

    /// <summary>Changes how much the aim sways: &amp;sway=50 halves it.</summary>
    public static float Sway { get { return IsOn && Read("sway") > 0 ? Read("sway") / 100f : 1f; } }

    /// <summary>The gun whose blueprint has to turn up, or 0.</summary>
    public static int Blueprint { get { return IsOn ? Mathf.Clamp(Read("bp") - 1, 0, Arsenal.All.Length - 1) : 0; } }

    public static void Prepare(DataManager.GlobalData data)
    {
        if (!IsOn)
            return;

        data.LevelIndex = Mathf.Min(Read("job"), JobCatalog.Count) - 1;
        data.Currency = 5000;
        data.LegalTermsAccepted = 1;
        data.PlayerGunData[0] = Mathf.Clamp(Read("gun") - 1, 0, Arsenal.All.Length - 1);
        data.StoryRead = Read("story") > 0 ? 0 : JobCatalog.Count;

        data.Outfit = Mathf.Clamp(Read("outfit"), 0, Outfits.All.Length - 1);
        data.Outfits[data.Outfit] = 1;

        if (Read("rich") > 0)
        {
            data.Currency = 60000;

            for (int i = 0; i < data.Decor.Length; ++i)
                data.Decor[i] = 2;

            data.GunSkins[data.PlayerGunData[0]] = Mathf.Clamp(Read("skin"), 0, Skins.All.Length - 1);
            data.Skins[data.GunSkins[data.PlayerGunData[0]]] = 1;
        }

        if (Read("case") > 0)
            data.NextSuitcase = 1;

        if (Blueprint == 0)
            return;

        int other = Blueprint == 2 ? 1 : 2;
        data.NextBlueprint = 1;
        data.Blueprints[other] = 1;
        data.BlueprintPoints[other] = Arsenal.All[other].Points - 60;
        data.Collecting = new[] { other };
    }

    public static void Report(string message)
    {
        if (IsOn)
            Debug.Log("Preview: " + message);
    }

    private static Component chosen, aimedAt;
    private static float thinksUntil;

    /// <summary>Where the game would shoot next. False when there is nothing to shoot at.</summary>
    public static bool FindTarget(Vector3 from, out Vector3 target)
    {
        target = Vector3.zero;
        float best = float.MaxValue;

        foreach (ShootTarget thing in Object.FindObjectsOfType<ShootTarget>())
        {
            if (!thing.IsBroken && thing.Is != ShootTarget.Kind.Property && thing.Is != ShootTarget.Kind.Shield && !(thing.Is == ShootTarget.Kind.Weak && thing.Armour.IsResting))
                Choose(thing, from, thing.GetComponent<Collider>().bounds.center, Hurry(thing), ref best, ref target);
        }

        foreach (HumanBodyPartScript part in Object.FindObjectsOfType<HumanBodyPartScript>())
        {
            EnemyScript enemy = part.HumanParentScript as EnemyScript;

            // Most people aim at the chest, unless a shield is in front of it.
            if (part.isEnemyHead && enemy != null && enemy.IsHostile && !enemy.IsDead && !enemy.IsArmoured)
            {
                Vector3 middle = part.GetComponent<Collider>().bounds.center;
                Choose(enemy, from, AimsAtHeads || enemy.HasShield ? middle : Vector3.Lerp(enemy.transform.position, middle, 0.6f), enemy.SecondsLeft, ref best, ref target);
            }
        }

        if (chosen != aimedAt)
        {
            aimedAt = chosen;
            thinksUntil = Time.unscaledTime + Slow;
        }

        return best < float.MaxValue && Time.unscaledTime >= thinksUntil;
    }

    // The one who shoots first comes first, like for a person who looks at the clocks.
    private static float Hurry(ShootTarget thing)
    {
        switch (thing.Is)
        {
            case ShootTarget.Kind.Thrown: return -1f;
            case ShootTarget.Kind.Weak: return 0.5f;
            case ShootTarget.Kind.Pigeon: return 25f;
            case ShootTarget.Kind.Crate: return 20f;
            case ShootTarget.Kind.Car: return 30f;
            default: return 2f;
        }
    }

    private static void Choose(Component what, Vector3 from, Vector3 position, float urgency, ref float best, ref Vector3 target)
    {
        Transform player = GameManager.Instance.RequestPlayerScript().transform;

        if (Vector3.Dot(position - from, player.forward) < 1f || Vector3.Distance(from, position) > autoRange || urgency >= best)
            return;

        best = urgency;
        chosen = what;
        target = position;
    }

    /// <summary>&amp;pigeon=1 sends the money pigeon to the first fight.</summary>
    public static bool WantsPigeon { get { return IsOn && Read("pigeon") > 0; } }

    /// <summary>The number of a sniper job, from 1, or 0.</summary>
    public static int Sniper { get { return IsOn ? Read("sniper") : 0; } }

    /// <summary>Seconds that the test player thinks before every new target.</summary>
    public static float Slow { get { return Read("slow") * 0.1f; } }

    private static int Read(string key)
    {
        Match match = Regex.Match(Application.absoluteURL, "[?&]" + key + @"=(\d{1,3})(&|#|$)");
        return match.Success ? int.Parse(match.Groups[1].Value) : 0;
    }
}
