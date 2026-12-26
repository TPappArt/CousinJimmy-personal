using System.Collections.Generic;
using Cinemachine;
using MoreMountains.NiceVibrations;
using UnityEngine;

/// <summary>
/// Jimmy's eye behind the scope. Dragging moves the aim, the rifle goes up and down with his
/// breath, and he can hold that for a few seconds. A good shot is shown in bullet time.
/// </summary>
public class SniperRifle : MonoBehaviour
{
    /// <summary>Between two dots of the scope, as a part of its radius.</summary>
    public const float DotApart = 0.17f;

    private const float eyeWide = 0.27f, scopeWide = 0.085f; // half of what is in view, one metre ahead
    private const float zoomTime = 0.22f, boltTime = 1.35f;  // seconds
    private const float breathSize = 0.0066f;                // half a metre up and down where the men stand
    private const float holdTime = 3.6f, refillTime = 2.8f, pantTime = 2.2f;
    private const float held = 0.1f, panting = 1.9f;         // of the breath
    private const float dragSpeed = 1.15f, weight = 0.07f;   // seconds that the rifle trails behind
    private const float nearTarget = 0.55f;                  // slower over somebody, to help the thumb
    private const float farthest = 130f, help = 0.13f;       // metres
    private const float sideways = 21f, highest = -1f, lowest = 27f; // degrees
    private const float gust = 9f;                           // seconds until the wind changes
    private const int power = 9;

    private Camera view;
    private ScopeHud hud;
    private SniperMission mission;
    private Vector3 eye;
    private int wind;
    private Vector2 aim = new Vector2(0f, 13f), wanted = new Vector2(0f, 13f), speed; // yaw and pitch in degrees
    private bool isScoped, isHolding, isPanting;
    private float zoom, air = 1f, sway = 1f, restUntil, kick, windUntil;
    private int windNow;
    private int aimFinger = -1, fireFinger = -1, breathFinger = -1;
    private Vector2 lastFinger, lastMouse;
    private bool mouseAims, mouseHolds, touchWasUsed;
    private float swayTime;
    private bool hasShown; // the first bullet in all its beauty

    /// <summary>He is in position. Before that somebody else moves the camera.</summary>
    public bool IsReady { get; set; }

    /// <summary>A bullet is on its way, and everything else waits.</summary>
    public bool IsBusy { get; private set; }

    public float Zoom { get { return zoom; } }
    public ScopeHud Hud { get { return hud; } }
    public Camera View { get { return view; } }

    public static SniperRifle Create(SniperMission mission, Vector3 eye, int wind)
    {
        SniperRifle rifle = mission.gameObject.AddComponent<SniperRifle>();
        rifle.mission = mission;
        rifle.eye = eye;
        rifle.wind = wind;
        rifle.view = CameraManager.Instance.MainCamera;
        rifle.view.GetComponent<CinemachineBrain>().enabled = false;
        rifle.hud = ScopeHud.Create(wind);
        rifle.hud.Show(false);
        return rifle;
    }

    /// <summary>For the last part of the way to the scope: how he sees it from there.</summary>
    public void LookThrough(float part, Vector3 from, Quaternion turn, float fromView)
    {
        view.transform.position = Vector3.Lerp(from, eye, part);
        view.transform.rotation = Quaternion.Slerp(turn, Turn(), part);
        view.fieldOfView = Mathf.Lerp(fromView, ViewFor(eyeWide), part);
    }

    private Quaternion Turn()
    {
        return Quaternion.Euler(aim.y, aim.x, 0f);
    }

    // So that a fixed width fits, on a phone that is held upright as well.
    private float ViewFor(float half)
    {
        return 2f * Mathf.Rad2Deg * Mathf.Atan(half / Mathf.Min(1f, view.aspect));
    }

    private float Wide { get { return eyeWide * Mathf.Pow(scopeWide / eyeWide, Mathf.SmoothStep(0f, 1f, zoom)); } }

    private void Update()
    {
        bool isOn = IsReady && !IsBusy && !GameManager.GameOver && !mission.IsOver;
        hud.Show(isOn);

        if (!isOn)
            return;

        float seconds = Mathf.Min(Time.unscaledDeltaTime, 0.1f);

        if (Preview.AutoAims)
            AimByItself(seconds);
        else
            ReadInput();

        zoom = Mathf.MoveTowards(zoom, isScoped ? 1f : 0f, seconds / zoomTime);
        Breathe(seconds);
        kick = Mathf.MoveTowards(kick, 0f, seconds * 5f);
        aim = Vector2.SmoothDamp(aim, wanted, ref speed, weight, Mathf.Infinity, Mathf.Max(seconds, 0.0001f));

        // The scope goes up and down, the bullet goes where it looks.
        view.transform.position = eye;
        view.transform.rotation = Turn() * Quaternion.Euler((Breath() * Mathf.Rad2Deg).y - kick * 0.9f, (Breath() * Mathf.Rad2Deg).x, 0f);
        view.fieldOfView = ViewFor(Wide);

        if (wind > 0 && Time.time > windUntil)
        {
            windUntil = Time.time + gust;
            windNow = Random.Range(-wind, wind + 1);
        }

        hud.ShowWind(windNow);
        hud.Draw(zoom, air, isHolding, isPanting, Rest);
    }

    private float Rest { get { return Mathf.Clamp01((restUntil - Time.time) / boltTime); } }

    // Slowly up and down, a little to the sides, and hardly at all while he holds his breath.
    private void Breathe(float seconds)
    {
        if (isHolding && !isPanting)
        {
            air -= seconds / holdTime;
            isPanting = air <= 0f;
        }
        else
        {
            air += seconds / (isPanting ? pantTime : refillTime);

            if (air >= 1f)
                isPanting = false;
        }

        air = Mathf.Clamp01(air);
        float size = isPanting ? panting : isHolding ? held : 1f;
        sway = Mathf.Lerp(sway, size, seconds * 7f);
        swayTime += seconds * (isPanting ? 2.1f : 1f);
    }

    private Vector2 Breath()
    {
        float t = swayTime;
        return new Vector2(Mathf.Sin(t * 0.88f) * 0.5f + Mathf.Sin(t * 1.43f + 1f) * 0.2f, Mathf.Sin(t * 1.75f) * 0.85f + Mathf.Sin(t * 0.63f) * 0.2f) * breathSize * sway * Preview.Sway;
    }

    private void ReadInput()
    {
        bool holds = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (Input.GetKeyDown(KeyCode.Space))
            Fire();

        if (Input.GetMouseButtonDown(1))
            isScoped = !isScoped;

        if (Input.touchCount > 0)
            touchWasUsed = true;

        for (int i = 0; i < Input.touchCount; ++i)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Began)
                Press(touch.position, touch.fingerId);

            bool isUp = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;

            // The thumb that holds the breath may aim as well.
            if (touch.fingerId == aimFinger && !isUp)
            {
                Drag(touch.position - lastFinger);
                lastFinger = touch.position;
            }

            if (isUp && touch.fingerId == breathFinger)
                breathFinger = -1;

            if (isUp && touch.fingerId == aimFinger)
                aimFinger = -1;
        }

        if (Input.touchCount == 0)
            aimFinger = breathFinger = fireFinger = -1;

        if (!touchWasUsed)
            ReadMouse();

        isHolding = (holds || breathFinger >= 0 || mouseHolds) && !isPanting;
    }

    private void Press(Vector2 at, int finger)
    {
        if (hud.IsOnFire(at))
        {
            fireFinger = finger;
            Fire();
            return;
        }

        if (hud.IsOnScope(at))
        {
            isScoped = !isScoped;
            return;
        }

        if (hud.IsOnBreath(at))
            breathFinger = finger;

        aimFinger = finger;
        lastFinger = at;
    }

    // A mouse drags too, or holds a button on the screen.
    private void ReadMouse()
    {
        Vector2 at = Input.mousePosition;

        if (Input.GetMouseButtonDown(0))
        {
            mouseHolds = hud.IsOnBreath(at);
            mouseAims = !hud.IsOnFire(at) && !hud.IsOnScope(at);

            if (hud.IsOnFire(at))
                Fire();
            else if (hud.IsOnScope(at))
                isScoped = !isScoped;
        }

        if (!Input.GetMouseButton(0))
            mouseAims = mouseHolds = false;

        if (mouseAims)
            Drag(at - lastMouse);

        lastMouse = at;
    }

    private void Drag(Vector2 pixels)
    {
        float half = Mathf.Min(Screen.width, Screen.height) * 0.5f;
        float degrees = Mathf.Atan(Wide) * Mathf.Rad2Deg * dragSpeed / half;
        RaycastHit hit;

        if (zoom > 0.5f && FindHit(out hit) && IsWorthIt(hit))
            degrees *= nearTarget;

        wanted += new Vector2(pixels.x, -pixels.y) * degrees;
        wanted.x = Mathf.Clamp(wanted.x, -sideways, sideways);
        wanted.y = Mathf.Clamp(wanted.y, highest, lowest);
    }

    private Vector3 Direction { get { return Quaternion.AngleAxis(WindAngle, Vector3.up) * view.transform.forward; } }

    private float WindAngle { get { return windNow * DotApart * Mathf.Atan(scopeWide) * Mathf.Rad2Deg; } }

    // What the bullet meets first. Beside somebody by a hand's width counts as well.
    private bool FindHit(out RaycastHit hit)
    {
        bool hasWall = First(Physics.RaycastAll(eye, Direction, farthest, -1, QueryTriggerInteraction.Ignore), out hit);

        if (hasWall && IsWorthIt(hit))
            return true;

        RaycastHit near;

        if (First(Physics.SphereCastAll(eye, help, Direction, hasWall ? hit.distance : farthest, -1, QueryTriggerInteraction.Ignore), out near) && IsWorthIt(near) && !IsFriend(near))
        {
            hit = near;
            return true;
        }

        return hasWall;
    }

    private static bool First(RaycastHit[] hits, out RaycastHit first)
    {
        first = default(RaycastHit);
        float best = float.MaxValue;

        foreach (RaycastHit hit in hits)
        {
            HumanBodyPartScript part = hit.collider.GetComponent<HumanBodyPartScript>();

            // Jimmy himself, and those who are down.
            if (part != null && (part.HumanParentScript == null || part.HumanParentScript is PlayerScript || part.HumanParentScript.IsDead))
                continue;

            if (hit.distance <= 0f || hit.distance >= best)
                continue;

            best = hit.distance;
            first = hit;
        }

        return best < float.MaxValue;
    }

    private static bool IsWorthIt(RaycastHit hit)
    {
        return hit.collider.GetComponent<HumanBodyPartScript>() != null || hit.collider.GetComponent<ShootTarget>() != null;
    }

    private static bool IsFriend(RaycastHit hit)
    {
        HumanBodyPartScript part = hit.collider.GetComponent<HumanBodyPartScript>();
        return part != null && part.HumanParentScript is FriendlyScript;
    }

    private void Fire()
    {
        // The first tap takes him to the scope.
        if (!isScoped)
        {
            isScoped = true;
            return;
        }

        if (Rest > 0f || zoom < 0.9f)
            return;

        restUntil = Time.time + boltTime;
        kick = 1f;
        ++JobStats.Shots;
        SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
        MMVibrationManager.Haptic(HapticTypes.HeavyImpact, true, false);
        RaycastHit hit;
        bool hits = FindHit(out hit);

        if (hits && IsWorthIt(hit) && !IsFriend(hit) && mission.Counts(hit))
        {
            ++JobStats.Hits;
            StartCoroutine(GoodShotCo(hit));
            return;
        }

        if (hits)
            Land(hit);

        mission.OnShot(false);
    }

    private System.Collections.IEnumerator GoodShotCo(RaycastHit hit)
    {
        IsBusy = true;
        HumanBodyPartScript part = hit.collider.GetComponent<HumanBodyPartScript>();
        bool isLong = !hasShown || part != null && part.isEnemyHead || mission.IsLast(hit);
        hasShown = true;
        yield return BulletTime.Play(view, eye, hit, isLong, () => Land(hit), hud);
        IsBusy = false;
        mission.OnShot(true);
    }

    // What the bullet does where it lands.
    private void Land(RaycastHit hit)
    {
        Vector3 way = (hit.point - eye).normalized;
        ShootTarget target = hit.collider.GetComponent<ShootTarget>();
        HumanBodyPartScript part = hit.collider.GetComponent<HumanBodyPartScript>();

        if (target != null)
        {
            target.Hit(power);
        }
        else if (part != null)
        {
            if (mission.Counts(hit) || IsFriend(hit))
            {
                GameManager.Instance.RequestPlayerScript().Splash(hit.point);
                part.OnHumanDeath(way, power);
            }
            else
            {
                mission.OnBounced();
                ShootTarget.Boom(hit.point, 0.3f);
            }
        }
        else
        {
            ShootTarget.Boom(hit.point, 0.22f);
        }
    }

    // --- the test player ---

    private float thinksUntil;
    private Vector3 thinksOf;

    private void AimByItself(float seconds)
    {
        Vector3 target;
        isScoped = true;
        isHolding = false;

        if (!mission.FindTarget(out target))
            return;

        if (Vector3.Distance(target, thinksOf) > 2f)
            thinksUntil = Time.time + Preview.Slow;

        thinksOf = target;

        if (Time.time < thinksUntil)
            return;

        Vector3 way = Quaternion.Euler(0f, -WindAngle, 0f) * (target - eye);
        Vector3 angles = Quaternion.LookRotation(way).eulerAngles;
        Vector2 there = new Vector2(Mathf.DeltaAngle(0f, angles.y), Mathf.DeltaAngle(0f, angles.x)) - new Vector2(Breath().x, Breath().y) * Mathf.Rad2Deg;
        wanted = Vector2.MoveTowards(wanted, there, seconds * 24f);
        isHolding = !isPanting && (wanted - there).magnitude < 0.5f;

        if (Vector3.Angle(Direction, target - eye) < 0.16f && mission.MayShoot)
            Fire();
    }

    private void OnDestroy()
    {
        if (hud != null)
            Destroy(hud.gameObject);
    }
}
