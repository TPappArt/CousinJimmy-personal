using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Trying out any job in the browser: ?job=12 at the end of the page address opens job 12 with
/// a full purse, &amp;gun=6 puts a gun in Jimmy's hand and &amp;auto=1 lets the game aim by itself.
/// Nothing is saved then, so the real progress stays as it is.
/// </summary>
public static class Preview
{
    private const float autoRange = 17f;

    public static readonly bool IsOn = Read("job") > 0;
    public static readonly bool AutoAims = IsOn && Read("auto") > 0;

    public static void Prepare(DataManager.GlobalData data)
    {
        if (!IsOn)
            return;

        data.LevelIndex = Mathf.Min(Read("job"), JobCatalog.Count) - 1;
        data.Currency = 5000;
        data.LegalTermsAccepted = 1;
        data.PlayerGunData[0] = Mathf.Clamp(Read("gun") - 1, 0, Arsenal.All.Length - 1);
    }

    public static void Report(string message)
    {
        if (IsOn)
            Debug.Log("Preview: " + message);
    }

    /// <summary>Where the game would shoot next. False when there is nothing to shoot at.</summary>
    public static bool FindTarget(Vector3 from, out Vector3 target)
    {
        target = Vector3.zero;
        float best = autoRange;

        foreach (ShootTarget thing in Object.FindObjectsOfType<ShootTarget>())
        {
            if (!thing.IsBroken)
                Choose(from, thing.transform.position + Vector3.up * 0.5f, 0f, ref best, ref target);
        }

        foreach (HumanBodyPartScript part in Object.FindObjectsOfType<HumanBodyPartScript>())
        {
            EnemyScript enemy = part.HumanParentScript as EnemyScript;

            if (part.isEnemyHead && enemy != null && enemy.IsHostile && !enemy.IsDead)
                Choose(from, part.GetComponent<Collider>().bounds.center, 1f, ref best, ref target);
        }

        return best < autoRange;
    }

    private static void Choose(Vector3 from, Vector3 position, float handicap, ref float best, ref Vector3 target)
    {
        float distance = Vector3.Distance(from, position) + handicap;

        if (position.z < from.z + 1f || distance >= best)
            return;

        best = distance;
        target = position;
    }

    private static int Read(string key)
    {
        Match match = Regex.Match(Application.absoluteURL, "[?&]" + key + @"=(\d{1,2})(&|#|$)");
        return match.Success ? int.Parse(match.Groups[1].Value) : 0;
    }
}
