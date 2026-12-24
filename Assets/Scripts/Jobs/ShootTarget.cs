using System.Collections.Generic;
using UnityEngine;

/// <summary>Things that are worth a bullet: powder kegs and crates of the rival's whiskey.</summary>
public class ShootTarget : MonoBehaviour
{
    private const float kegRadius = 3.2f;

    public bool IsBroken { get; private set; }

    private bool explodes;

    public static ShootTarget Create(string model, Transform parent, Vector3 position, Vector3 size, bool explodes)
    {
        GameObject obj = ModelLibrary.Prop(model, parent);
        obj.transform.localPosition = position;
        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * size.y / 2f;

        ShootTarget target = obj.AddComponent<ShootTarget>();
        target.explodes = explodes;
        return target;
    }

    public void Break()
    {
        if (IsBroken)
            return;

        IsBroken = true;
        GetComponent<Collider>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;

        if (explodes)
            Explode(transform.position + Vector3.up * 0.5f, kegRadius, 4);
        else
            Splinter();

        GameManager.Instance.OnTargetBroken(explodes);
    }

    /// <summary>Hurts everybody near it, bystanders too, and sets off other kegs.</summary>
    public static void Explode(Vector3 center, float radius, int damage)
    {
        Destroy(Instantiate(Resources.Load<GameObject>("Pieces/Explosion"), center, Quaternion.identity), 4f);
        SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);

        HashSet<HumanScript> hurt = new HashSet<HumanScript>();

        foreach (Collider hit in Physics.OverlapSphere(center, radius, -1, QueryTriggerInteraction.Ignore))
        {
            ShootTarget target = hit.GetComponent<ShootTarget>();

            if (target != null)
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
