using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Things that are worth a bullet: powder kegs, crates of the rival's whiskey, blueprints and
/// whatever stands along the way.
/// </summary>
public class ShootTarget : MonoBehaviour
{
    public enum Kind { Keg, Crate, Property, Blueprint }

    private const float kegRadius = 3.2f;
    private const int bigPoints = 30; // things that are worth this much go up in flames

    public bool IsBroken { get; private set; }

    public Kind Is { get; private set; }

    /// <summary>For the blueprints. A blueprint has the number of its gun instead.</summary>
    public int Points { get; private set; }

    public static ShootTarget Create(string model, Transform parent, Vector3 position, Vector3 size, Kind kind, int points)
    {
        GameObject obj = ModelLibrary.Prop(model, parent);
        obj.transform.localPosition = position;
        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * size.y / 2f;

        return Make(obj, kind, points);
    }

    /// <summary>Makes a piece of scenery breakable.</summary>
    public static ShootTarget Create(GameObject scenery, int points)
    {
        Bounds bounds = scenery.GetComponent<MeshFilter>().sharedMesh.bounds;
        BoxCollider box = scenery.AddComponent<BoxCollider>();
        box.size = bounds.size;
        box.center = bounds.center;
        return Make(scenery, Kind.Property, points);
    }

    private static ShootTarget Make(GameObject obj, Kind kind, int points)
    {
        ShootTarget target = obj.AddComponent<ShootTarget>();
        target.Is = kind;
        target.Points = points;
        return target;
    }

    // A blueprint sways in the air to be noticed.
    private void Update()
    {
        if (Is != Kind.Blueprint || IsBroken)
            return;

        transform.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.unscaledTime * 2.2f) * 28f, Mathf.Sin(Time.unscaledTime * 3.1f) * 5f);
        transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.05f);
    }

    public void Break()
    {
        if (IsBroken)
            return;

        IsBroken = true;
        GetComponent<Collider>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;

        Vector3 middle = GetComponent<BoxCollider>().center;

        if (Is == Kind.Keg)
            Explode(transform.position + Vector3.up * 0.5f, kegRadius, 4);
        else if (Is == Kind.Property && Points >= bigPoints)
            Boom(transform.TransformPoint(middle));

        if (Is == Kind.Crate || Is == Kind.Property)
            Splinter();

        GameManager.Instance.OnTargetBroken(this);
    }

    private static void Boom(Vector3 center)
    {
        Destroy(Instantiate(Resources.Load<GameObject>("Pieces/Explosion"), center, Quaternion.identity), 4f);
        SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
    }

    /// <summary>Hurts everybody near it, bystanders too, and sets off other kegs.</summary>
    public static void Explode(Vector3 center, float radius, int damage)
    {
        Boom(center);

        HashSet<HumanScript> hurt = new HashSet<HumanScript>();

        foreach (Collider hit in Physics.OverlapSphere(center, radius, -1, QueryTriggerInteraction.Ignore))
        {
            ShootTarget target = hit.GetComponent<ShootTarget>();

            if (target != null && target.Is != Kind.Blueprint)
                target.Break();

            HumanBodyPartScript part = hit.GetComponent<HumanBodyPartScript>();

            if (part == null || part.HumanParentScript == null || part.HumanParentScript is PlayerScript)
                continue;

            if (hurt.Add(part.HumanParentScript))
                part.OnHumanDeath((hit.transform.position - center + Vector3.up).normalized, damage);
        }
    }

    // A few planks fly off, and fade out of the way by falling through the floor.
    private void Splinter()
    {
        for (int i = 0; i < 9; ++i)
        {
            GameObject plank = ModelLibrary.Box(transform.parent, transform.localPosition + Random.insideUnitSphere * 0.3f + Vector3.up * 0.4f,
                new Vector3(0.12f, 0.05f, Random.Range(0.3f, 0.6f)), ModelLibrary.ParseColor(i % 3 == 0 ? "#2F7D5B" : "#B9804F"), false);
            plank.transform.localRotation = Random.rotation;
            Rigidbody body = plank.AddComponent<Rigidbody>();
            body.velocity = Random.insideUnitSphere * 5f + Vector3.up * 4f;
            body.angularVelocity = Random.insideUnitSphere * 12f;
            Destroy(plank, 2.5f);
        }
    }
}
