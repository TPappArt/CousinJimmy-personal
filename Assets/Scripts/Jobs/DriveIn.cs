using System.Collections;
using UnityEngine;

/// <summary>A car that comes round the corner in the middle of a fight, and blows up nicely.</summary>
public class DriveIn : MonoBehaviour
{
    private const float comesFrom = 26f, driveTime = 1.1f;

    private Vector3 stopsAt;

    public static void Create(Transform step, Vector3 stopsAt)
    {
        float side = stopsAt.x < 0f ? -1f : 1f;
        GameObject car = ModelLibrary.Prop("car", step);
        car.transform.localPosition = stopsAt + Vector3.right * side * comesFrom;
        car.transform.localRotation = Quaternion.Euler(0f, -side * 90f, 0f);
        ShootTarget.Create(car, JobCatalog.WorthOf("car"), ShootTarget.Kind.Car);
        car.AddComponent<DriveIn>().stopsAt = stopsAt;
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
    }
}
