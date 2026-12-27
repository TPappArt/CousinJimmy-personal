using UnityEngine;

/// <summary>
/// A grenade or a bottle of burning gin on its way to Jimmy. It flies in a high bow, slowly
/// enough to be shot out of the sky. There is no other way: if it lands, Jimmy is done.
/// </summary>
public class Thrown : MonoBehaviour
{
    private const float flightTime = 2.5f, bowHeight = 3.6f; // seconds, metres
    private const float size = 2f, clockAbove = 1.1f;
    private const float reach = 2.8f;       // metres around the place where it lands
    private const float warnBefore = 0.9f;  // seconds
    private const float holdTime = 0.35f;   // it waits for the bullet that is on its way
    private const float burnTime = 1.6f;

    private Vector3 from, to;
    private float flown, heldUntil;
    private bool hasWarned;
    private ShootTarget target;
    private ShotClock clock;
    private Transform bullseye;

    public static void Throw(Vector3 from, string model)
    {
        PlayerScript player = GameManager.Instance.RequestPlayerScript();
        GameObject obj = ModelLibrary.Prop(model, null);
        obj.transform.position = from;
        obj.transform.localScale = Vector3.one * size;
        Thrown thrown = obj.AddComponent<Thrown>();
        thrown.target = ShootTarget.Create(obj, Blueprints.ForThrown, ShootTarget.Kind.Thrown);
        thrown.from = from;
        thrown.to = player.transform.position + player.transform.forward * 0.8f;
        thrown.clock = GameManager.Instance.Hud.AddClock();

        // It is a target now, and has to look like one.
        thrown.bullseye = ModelLibrary.Prop("bullseye", null).transform;
        thrown.bullseye.localScale = Vector3.zero;

        // A little bigger than it looks, for thumbs.
        obj.GetComponent<BoxCollider>().size *= 1.5f;
    }

    /// <summary>A bullet is on its way to it.</summary>
    public void Hold()
    {
        heldUntil = Time.unscaledTime + holdTime;
    }

    private void Update()
    {
        if (target.IsBroken || GameManager.GameOver)
        {
            Destroy(gameObject);
            return;
        }

        if (Time.unscaledTime < heldUntil)
            return;

        flown += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / flightTime;
        transform.position = Vector3.Lerp(from, to, flown) + Vector3.up * bowHeight * 4f * flown * (1f - flown);
        transform.rotation = Quaternion.Euler(flown * 900f, flown * 200f, 0f);
        float left = (1f - flown) * flightTime;
        clock.Show(transform.position + Vector3.up * clockAbove, left, false);
        bullseye.position = transform.position;
        bullseye.rotation = CameraManager.Instance.MainCamera.transform.rotation;
        bullseye.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 12f) * 0.12f);

        if (!hasWarned && left < warnBefore)
        {
            hasWarned = true;
            GameManager.Instance.RequestPlayerScript().Alarm(left);
        }

        if (flown >= 1f)
            Land();
    }

    private void Land()
    {
        PlayerScript player = GameManager.Instance.RequestPlayerScript();
        ShootTarget.Boom(to + Vector3.up * 0.5f);

        if (name == "molotov")
        {
            GameObject fire = ModelLibrary.Prop("fire", null);
            fire.transform.position = to;
            Destroy(fire, burnTime);
        }

        if (!player.IsDead && !player.IsSafe && Vector3.Distance(player.transform.position, to) < reach)
        {
            GameManager.Instance.LoseBy(name == "molotov" ? "That one was on fire!" : "That one went off in your face!");
            player.ReturnHumanBodyPart(8).GetComponent<HumanBodyPartScript>().OnHumanDeath((player.transform.position - to + Vector3.up).normalized);

            if (!player.IsDead)
                GameManager.Instance.LoseBy(GameManager.ShotFirst);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (clock != null)
            Destroy(clock.gameObject);

        if (bullseye != null)
            Destroy(bullseye.gameObject);
    }
}
