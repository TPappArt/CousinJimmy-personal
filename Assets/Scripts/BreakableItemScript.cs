using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableItemScript : MonoBehaviour
{
    [SerializeField] private Collider wallTrigger;
    [SerializeField] private GameObject notBrokenCube;
    [SerializeField] private GameObject brokeCube;

    private const int points = 25, cash = 5;

    public bool IsBroken { get; private set; }

    /// <summary>Only what Jimmy breaks counts.</summary>
    public void OnBreak(bool byJimmy)
    {
        if (IsBroken)
            return;

        IsBroken = true;

        if (byJimmy)
            GameManager.Instance.Reward(transform.position + Vector3.up, points, cash);

        wallTrigger.enabled = false;
        notBrokenCube.SetActive(false);
        brokeCube.SetActive(true);

        Vector3 explosionPos = transform.position;
        Collider[] colliders = Physics.OverlapSphere(explosionPos, 3f);
        foreach (Collider hit in colliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();

            if (rb != null)
                rb.AddExplosionForce(800f, explosionPos, 10f);
        }
    }
}
