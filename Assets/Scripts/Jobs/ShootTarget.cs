using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Things that are worth a bullet: powder kegs, crates of the rival's whiskey, blueprints and
/// whatever stands along the way.
/// </summary>
public class ShootTarget : MonoBehaviour
{
    public enum Kind { Keg, Crate, Property, Blueprint, Load, Car, Thrown, Suitcase, Shield, Weak, Pigeon }

    private const float kegRadius = 3.2f, carRadius = 3.6f, loadRadius = 2.3f, airRadius = 2.2f;
    private const float fallTime = 0.4f;
    private const int bigPoints = 30; // things that are worth this much go up in flames

    public bool IsBroken { get; private set; }

    public Kind Is { get; private set; }

    /// <summary>For the blueprints. A prize has the number of its gun or outfit instead.</summary>
    public int Points { get; private set; }

    /// <summary>How much it takes: a car full of men does not go up at the first shot.</summary>
    public int Strength = 1;

    /// <summary>A blueprint or a suitcase: it hangs in the air, and nothing but a bullet gets it.</summary>
    public bool IsPrize { get { return Is == Kind.Blueprint || Is == Kind.Suitcase; } }

    /// <summary>The armour that this is the weak spot of.</summary>
    [HideInInspector] public BossArmour Armour;

    /// <summary>The bullets of the enemies fly through these.</summary>
    public bool IsOnlyForJimmy { get { return IsPrize || Is == Kind.Shield || Is == Kind.Weak || Is == Kind.Pigeon; } }

    private GameObject rope;
    private float fallsBy;

    public static ShootTarget Create(string model, Transform parent, Vector3 position, Vector3 size, Kind kind, int points)
    {
        GameObject obj = ModelLibrary.Prop(model, parent);
        obj.transform.localPosition = position;
        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * size.y / 2f;

        return Make(obj, kind, points);
    }

    /// <summary>Something heavy on a rope. It comes down on whoever stands below.</summary>
    public static void CreateLoad(string model, Transform parent, Vector3 below, float height, float ropeTop)
    {
        GameObject obj = ModelLibrary.Prop(model, parent);
        obj.transform.localPosition = below + Vector3.up * height;
        obj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ShootTarget load = Create(obj, Blueprints.ForKeg, Kind.Load);
        float top = obj.GetComponent<BoxCollider>().bounds.max.y - obj.transform.position.y;
        load.rope = ModelLibrary.Box(parent, below + Vector3.up * (height + top), new Vector3(0.07f, ropeTop - height - top, 0.07f), new Color32(94, 55, 34, 255), false);
        load.rope.name = JobBuilder.Rope;
        load.fallsBy = height;
    }

    /// <summary>Makes a piece of scenery breakable.</summary>
    public static ShootTarget Create(GameObject scenery, int points, Kind kind = Kind.Property)
    {
        Bounds bounds = scenery.GetComponent<MeshFilter>().sharedMesh.bounds;
        BoxCollider box = scenery.AddComponent<BoxCollider>();
        box.size = bounds.size;
        box.center = bounds.center;
        return Make(scenery, kind, points);
    }

    private static ShootTarget Make(GameObject obj, Kind kind, int points)
    {
        ShootTarget target = obj.AddComponent<ShootTarget>();
        target.Is = kind;
        target.Points = points;
        return target;
    }

    /// <summary>A blueprint or a suitcase, in front of a big bullseye that nobody can miss.</summary>
    public static void CreatePrize(Transform parent, Vector3 position, Kind kind, int number)
    {
        const float inFront = 0.42f, thick = 0.5f; // metres
        GameObject bullseye = ModelLibrary.Prop("prize_target", parent);
        bullseye.transform.localPosition = position;
        GameObject item = ModelLibrary.Prop(kind == Kind.Blueprint ? "blueprint" : "suitcase", bullseye.transform);
        item.transform.localPosition = new Vector3(0f, -item.GetComponent<MeshFilter>().sharedMesh.bounds.center.y, -inFront);
        BoxCollider box = bullseye.AddComponent<BoxCollider>();
        box.size = new Vector3(2f, 2f, thick);
        Make(bullseye, kind, number).floatsAt = position;
    }

    private Vector3 floatsAt;

    // A prize bobs up and down, sways and grows a little, to be noticed.
    private void Update()
    {
        const float up = 0.24f, sway = 20f, tilt = 4f, growth = 0.09f; // metres, degrees

        if (!IsPrize || IsBroken)
            return;

        float t = Time.unscaledTime;
        transform.localPosition = floatsAt + Vector3.up * Mathf.Sin(t * 2.4f) * up;
        transform.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 1.7f) * sway, Mathf.Sin(t * 2.9f) * tilt);
        transform.localScale = Vector3.one * (1f + Mathf.Sin(t * 3.6f) * growth);
    }

    /// <summary>One bullet of Jimmy.</summary>
    public void Hit(int damage)
    {
        if (Is == Kind.Weak)
        {
            Armour.Hit(damage);
            return;
        }

        Strength -= damage;

        if (Strength <= 0)
            Break();
        else
            Boom(transform.position + Vector3.up * 0.8f, 0.35f);
    }

    public void Break()
    {
        if (IsBroken)
            return;

        IsBroken = true;
        GetComponent<Collider>().enabled = false;

        if (Is == Kind.Load)
        {
            StartCoroutine(FallCo());
            return;
        }

        foreach (MeshRenderer part in GetComponentsInChildren<MeshRenderer>())
            part.enabled = false;

        Vector3 middle = GetComponent<BoxCollider>().center;

        if (Is == Kind.Keg)
            Explode(transform.position + Vector3.up * 0.5f, kegRadius, 4);
        else if (Is == Kind.Car)
            Explode(transform.position + Vector3.up * 0.5f, carRadius, 4);
        else if (Is == Kind.Thrown)
            ExplodeInTheAir();
        else if (Is == Kind.Property && Points >= bigPoints)
            Boom(transform.TransformPoint(middle));

        if (Is != Kind.Keg && Is != Kind.Thrown)
            Splinter();

        GameManager.Instance.OnTargetBroken(this);
    }

    private IEnumerator FallCo()
    {
        Destroy(rope);
        Vector3 from = transform.localPosition;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / fallTime)
        {
            transform.localPosition = from + Vector3.down * fallsBy * t * t;
            transform.localRotation = Quaternion.Euler(0f, 180f, t * t * 14f);
            yield return null;
        }

        transform.localPosition = from + Vector3.down * fallsBy;
        GetComponent<MeshRenderer>().enabled = false;
        SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
        Hurt(transform.position + Vector3.up * 0.8f, loadRadius, 4);
        Splinter();
        GameManager.Instance.OnTargetBroken(this);
    }

    public static void Boom(Vector3 center, float size = 1f)
    {
        GameObject explosion = Instantiate(Resources.Load<GameObject>("Pieces/Explosion"), center, Quaternion.identity);
        explosion.transform.localScale *= size;
        Destroy(explosion, 4f);
        SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
    }

    /// <summary>Hurts everybody near it, bystanders too, and sets off other kegs.</summary>
    public static void Explode(Vector3 center, float radius, int damage)
    {
        Boom(center);
        Hurt(center, radius, damage);
    }

    // Right after it was thrown it takes the thrower along. Bystanders are safe, because nobody
    // can see that coming.
    private void ExplodeInTheAir()
    {
        Boom(transform.position, 0.8f);
        Hurt(transform.position, airRadius, 2, true);
    }

    private static void Hurt(Vector3 center, float radius, int damage, bool onlyEnemies = false)
    {
        HashSet<HumanScript> hurt = new HashSet<HumanScript>();

        foreach (Collider hit in Physics.OverlapSphere(center, radius, -1, QueryTriggerInteraction.Ignore))
        {
            ShootTarget target = hit.GetComponent<ShootTarget>();

            if (target != null && !target.IsPrize && target.Is != Kind.Weak && !onlyEnemies)
                target.Break();

            HumanBodyPartScript part = hit.GetComponent<HumanBodyPartScript>();

            if (part == null || part.HumanParentScript == null || part.HumanParentScript is PlayerScript)
                continue;

            if (onlyEnemies && !(part.HumanParentScript is EnemyScript))
                continue;

            if (hurt.Add(part.HumanParentScript))
                part.OnHumanDeath((hit.transform.position - center + Vector3.up).normalized, damage);
        }
    }

    // A few planks in its own colours fly off, and fade out of the way by falling through the floor.
    private void Splinter()
    {
        Material[] colors = GetComponent<MeshRenderer>().sharedMaterials;

        for (int i = 0; i < 9; ++i)
        {
            GameObject plank = ModelLibrary.Box(transform.parent, transform.localPosition + Random.insideUnitSphere * 0.3f + Vector3.up * 0.4f,
                new Vector3(0.12f, 0.05f, Random.Range(0.3f, 0.6f)), Color.white, false);
            plank.GetComponent<MeshRenderer>().sharedMaterial = colors[i % colors.Length];
            plank.transform.localRotation = Random.rotation;
            Rigidbody body = plank.AddComponent<Rigidbody>();
            body.velocity = Random.insideUnitSphere * 5f + Vector3.up * 4f;
            body.angularVelocity = Random.insideUnitSphere * 12f;
            Destroy(plank, 2.5f);
        }
    }
}
