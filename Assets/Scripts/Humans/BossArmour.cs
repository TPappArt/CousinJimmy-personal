using UnityEngine;

/// <summary>
/// The second half of a boss fight. Bullets bounce off him now, and he throws grenades instead of
/// shooting. A bullseye goes round him: every hit on it makes him run, and after a few of them the
/// armour falls apart and he can be hurt again.
/// </summary>
public class BossArmour : MonoBehaviour
{
    private const float swingWide = 1.05f, swingHigh = 0.75f, middleHeight = 2.1f, inFront = 1.1f; // metres
    private const float speed = 1.05f;      // radians a second
    private const float size = 1.05f, forThumbs = 1.5f;
    private const float rest = 1f;          // seconds without a bullseye after a hit
    private const float holdTime = 0.35f;   // it waits for the bullet that is on its way

    private EnemyScript boss;
    private GameObject vest, helmet;
    private ShootTarget spot;
    private int left, all;
    private float angle, restsUntil, heldUntil, quietUntil;

    public static BossArmour Create(EnemyScript boss, int hits)
    {
        BossArmour armour = boss.gameObject.AddComponent<BossArmour>();
        armour.boss = boss;
        armour.left = armour.all = hits;
        armour.vest = EnemyLook.Wear(boss.transform, "iron_vest", EnemyLook.Chest);
        armour.helmet = EnemyLook.Wear(boss.transform, "hat_steel", EnemyLook.Head);
        GameObject obj = ModelLibrary.Prop("bullseye", null);
        armour.spot = ShootTarget.Create(obj, 0, ShootTarget.Kind.Weak);
        armour.spot.Armour = armour;
        obj.GetComponent<BoxCollider>().size *= forThumbs;
        obj.transform.localScale = Vector3.zero;
        armour.restsUntil = Time.unscaledTime + rest;
        armour.quietUntil = Time.unscaledTime + rest;
        GameManager.Instance.Hud.ShowArmour(hits, hits);
        GameManager.Instance.Hud.ShowGoal("He puts on armour!\nShoot the bullseye!");
        return armour;
    }

    public bool IsResting { get { return Time.unscaledTime < restsUntil; } }

    /// <summary>A bullet is on its way to the bullseye.</summary>
    public void Hold()
    {
        heldUntil = Time.unscaledTime + holdTime;
    }

    /// <summary>Somebody shot at the iron.</summary>
    public void Clank()
    {
        if (Time.unscaledTime < quietUntil)
            return;

        quietUntil = Time.unscaledTime + 1.2f;
        ShootTarget.Boom(transform.position + Vector3.up * middleHeight, 0.25f);
        GameManager.Instance.Hud.ShowGoal("CLANK!\nShoot the bullseye!");
    }

    /// <summary>One pull of the trigger counts once, however many bullets it has.</summary>
    public void Hit(int damage)
    {
        if (IsResting || left <= 0)
            return;

        restsUntil = quietUntil = Time.unscaledTime + rest;
        --left;
        ShootTarget.Boom(spot.transform.position, 0.4f);
        GameManager.Instance.Hud.ShowArmour(left, all);

        if (left > 0)
        {
            boss.RunAway();
            return;
        }

        ShootTarget.Boom(transform.position + Vector3.up * middleHeight, 0.9f);
        FallOff(vest);
        FallOff(helmet);
        GameManager.Instance.Hud.ShowGoal("His armour is gone!\nHit him now!");
        boss.OnArmourGone();
        Destroy(this);
    }

    private static void FallOff(GameObject piece)
    {
        if (piece == null)
            return;

        piece.transform.SetParent(null, true);
        Rigidbody body = piece.AddComponent<Rigidbody>();
        body.velocity = Random.insideUnitSphere * 3f + Vector3.up * 5f;
        body.angularVelocity = Random.insideUnitSphere * 10f;
        Destroy(piece, 2.5f);
    }

    private void Update()
    {
        if (GameManager.GameOver)
        {
            Destroy(this);
            return;
        }

        if (Time.unscaledTime >= heldUntil)
            angle += Mathf.Min(Time.unscaledDeltaTime, 0.05f) * speed;

        Transform view = CameraManager.Instance.MainCamera.transform;
        Vector3 aside = view.right * Mathf.Sin(angle) * swingWide + Vector3.up * Mathf.Sin(angle * 1.7f + 1f) * swingHigh;
        Vector3 middle = transform.position + Vector3.up * middleHeight;
        Vector3 towards = view.position - middle;
        towards.y = 0f;
        Vector3 at = middle + aside + towards.normalized * inFront;

        // Never off the screen.
        Camera eye = CameraManager.Instance.MainCamera;
        Vector3 onScreen = eye.WorldToViewportPoint(at);
        onScreen.x = Mathf.Clamp(onScreen.x, 0.14f, 0.86f);
        spot.transform.position = eye.ViewportToWorldPoint(onScreen);
        spot.transform.rotation = view.rotation;
        spot.transform.localScale = IsResting ? Vector3.zero : Vector3.one * size * (1f + Mathf.Sin(Time.unscaledTime * 9f) * 0.08f);
        spot.GetComponent<Collider>().enabled = !IsResting;
    }

    private void OnDestroy()
    {
        if (spot != null)
            Destroy(spot.gameObject);
    }
}
