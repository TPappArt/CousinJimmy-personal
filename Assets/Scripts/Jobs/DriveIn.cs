using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A car that comes round the corner in the middle of a fight, and blows up nicely. There can be
/// men in it, who jump out and shoot.
/// </summary>
public class DriveIn : MonoBehaviour
{
    private const float comesFrom = 26f, driveTime = 1.1f;

    private const int strengthWhenFull = 4;

    private Vector3 stopsAt;
    private readonly List<EnemyScript> men = new List<EnemyScript>();

    /// <summary>It only comes when all others are down.</summary>
    public bool IsBackup { get; private set; }

    public bool IsFull { get { return men.Count > 0; } }

    public static DriveIn Create(Transform step, Vector3 stopsAt)
    {
        float side = stopsAt.x < 0f ? -1f : 1f;
        GameObject car = ModelLibrary.Prop("car", step);
        car.transform.localPosition = stopsAt + Vector3.right * side * comesFrom;
        car.transform.localRotation = Quaternion.Euler(0f, -side * 90f, 0f);
        ShootTarget.Create(car, JobCatalog.WorthOf("car"), ShootTarget.Kind.Car);
        DriveIn drive = car.AddComponent<DriveIn>();
        drive.stopsAt = stopsAt;
        return drive;
    }

    /// <summary>Puts men into the car. Until it stops nobody sees them.</summary>
    public void Load(IEnumerable<EnemyScript> passengers, bool isBackup)
    {
        men.AddRange(passengers);
        IsBackup = isBackup;
        GetComponent<ShootTarget>().Strength = strengthWhenFull;

        foreach (EnemyScript man in men)
        {
            man.ComeFrom(stopsAt, isBackup);
            man.gameObject.SetActive(false);
        }
    }

    public void Go()
    {
        StartCoroutine(GoCo());
    }

    // In real time, because Jimmy sees everything slowly by then. It brakes hard at the end.
    private IEnumerator GoCo()
    {
        Vector3 from = transform.localPosition;
        Quaternion level = transform.localRotation;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / driveTime)
        {
            float left = 1f - t;
            transform.localPosition = Vector3.Lerp(from, stopsAt, 1f - left * left);
            transform.localRotation = level * Quaternion.Euler(Mathf.Sin(t * Mathf.PI) * t * 5f, 0f, 0f);
            yield return null;
        }

        transform.localPosition = stopsAt;
        transform.localRotation = level;

        // Out on both sides, one after the other.
        for (int i = 0; i < men.Count; ++i)
        {
            men[i].transform.localPosition = stopsAt + new Vector3(i / 2 * 1.2f - 0.6f, 0f, i % 2 == 0 ? -1.2f : 1.2f);
            men[i].gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(0.14f);
        }
    }
}
