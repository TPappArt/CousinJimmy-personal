using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// The way of a bullet that hits: out of the barrel, over the houses and into the hat. Meanwhile
/// everything else stands still. A tap skips it.
/// </summary>
public static class BulletTime
{
    private const float leaves = 0.75f, flies = 1.0f, quickFlight = 0.55f, lands = 0.75f, quickLanding = 0.5f; // real seconds
    private const float after = 1.1f, quickAfter = 0.6f, slowly = 0.16f;
    private const float nearEnd = 5.5f, view = 46f, closeView = 34f; // metres, degrees

    private static bool isSkipped;
    private static float shownSince;

    public static IEnumerator Play(Camera camera, Vector3 from, RaycastHit hit, bool isLong, Action land, ScopeHud hud)
    {
        Transform eye = camera.transform;
        Vector3 to = hit.point, way = (to - from).normalized, right = Vector3.Cross(Vector3.up, way).normalized;
        float all = Vector3.Distance(from, to);
        Transform bullet = ModelLibrary.Prop("sniper_bullet", null).transform;
        bullet.rotation = Quaternion.LookRotation(way);
        Vector3 start = from - Vector3.up * 0.35f;
        float side = UnityEngine.Random.value < 0.5f ? -1f : 1f, wave = 0f;
        isSkipped = false;
        shownSince = Time.unscaledTime;
        Time.timeScale = 0f;
        hud.ShowSkip(true);

        // Out of the barrel, seen from the side.
        for (float t = 0f; t < 1f && isLong && !Skips(); t += Step(leaves))
        {
            Place(bullet, start, way, Mathf.Lerp(0.6f, 3.4f, t * t * 0.7f + t * 0.3f), ref wave);
            eye.position = start + way * Mathf.Lerp(2.1f, 2.6f, t) + right * side * 1.5f + Vector3.up * 0.3f;
            Look(eye, bullet.position, Mathf.Lerp(-6f, 4f, t) * side);
            camera.fieldOfView = view;
            yield return null;
        }

        // Behind it, faster and faster.
        for (float t = 0f; t < 1f && !Skips(); t += Step(isLong ? flies : quickFlight))
        {
            Place(bullet, start, (to - start).normalized, Mathf.Lerp(3.4f, all - nearEnd, t * t * (3f - 2f * t)), ref wave);
            float turn = Mathf.Lerp(0.9f, -0.6f, t) * side;
            eye.position = bullet.position - way * Mathf.Lerp(1.5f, 2.1f, t) + right * turn * 0.7f + Vector3.up * 0.42f;
            Look(eye, Vector3.Lerp(bullet.position + way * 3f, to, 0.4f), turn * 7f);
            camera.fieldOfView = Mathf.Lerp(view, view + 16f, Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        // The last metres, from beside him.
        Vector3 beside = Beside(to, way, right, ref side);

        for (float t = 0f; t < 1f && !Skips(); t += Step(isLong ? lands : quickLanding))
        {
            Place(bullet, start, (to - start).normalized, Mathf.Lerp(all - nearEnd, all, t), ref wave);
            eye.position = Vector3.Lerp(beside + way * 0.7f, beside, t);
            Look(eye, Vector3.Lerp(bullet.position, to, 0.55f + t * 0.45f), side * 3f);
            camera.fieldOfView = Mathf.Lerp(view, closeView, t);
            yield return null;
        }

        UnityEngine.Object.Destroy(bullet.gameObject);
        Time.timeScale = slowly;
        Time.fixedDeltaTime = 0.02f * slowly;
        land();
        eye.position = beside;
        Look(eye, to, side * 3f);

        for (float t = 0f; t < 1f && !Skips(); t += Step(isLong ? after : quickAfter))
        {
            eye.position = beside + (beside - to).normalized * t * 1.3f + Vector3.up * t * 0.5f;
            Look(eye, to - Vector3.up * t * 0.5f, side * 3f);
            yield return null;
        }

        hud.ShowSkip(false);

        // A lost game has its own idea about the time.
        if (!GameManager.GameOver)
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }
    }

    // The free side, or else behind the bullet.
    private static Vector3 Beside(Vector3 to, Vector3 way, Vector3 right, ref float side)
    {
        const float away = 3.6f;

        for (int tries = 0; tries < 2; ++tries, side = -side)
        {
            Vector3 there = right * side * away - way * 1.5f + Vector3.up * 0.7f;

            if (!Physics.SphereCast(to + there.normalized * 0.9f, 0.3f, there.normalized, out _, there.magnitude - 0.9f, -1, QueryTriggerInteraction.Ignore))
                return to + there;
        }

        return to - way * 4f + Vector3.up * 1.2f;
    }

    private static void Look(Transform eye, Vector3 at, float roll)
    {
        eye.rotation = Quaternion.LookRotation(at - eye.position) * Quaternion.Euler(0f, 0f, roll);
    }

    // It spins, and leaves rings in the air.
    private static void Place(Transform bullet, Vector3 start, Vector3 way, float metres, ref float wave)
    {
        const float apart = 2.6f;
        bullet.position = start + way * metres;
        bullet.rotation = Quaternion.LookRotation(way) * Quaternion.Euler(0f, 0f, Time.unscaledTime * 900f);

        if (metres < wave + apart)
            return;

        wave = metres;
        Transform ring = ModelLibrary.Prop("air_ring", null).transform;
        ring.position = bullet.position - way * 0.2f;
        ring.rotation = Quaternion.LookRotation(way);
        ring.gameObject.AddComponent<AirRing>();
    }

    private class AirRing : MonoBehaviour
    {
        private const float lasts = 0.5f; // real seconds
        private float age;

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            float grown = age / lasts;
            transform.localScale = new Vector3(0.3f + grown * 0.6f, 0.3f + grown * 0.6f, 1f - grown);

            if (grown >= 1f)
                Destroy(gameObject);
        }
    }

    private static float Step(float seconds)
    {
        return Mathf.Min(Time.unscaledDeltaTime, 0.05f) / seconds;
    }

    private static bool Skips()
    {
        const float soonest = 0.25f; // the tap on FIRE does not count

        if (Time.unscaledTime > shownSince + soonest && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.touchCount > 0 && Input.GetTouch(Input.touchCount - 1).phase == TouchPhase.Began))
            isSkipped = true;

        return isSkipped;
    }
}
