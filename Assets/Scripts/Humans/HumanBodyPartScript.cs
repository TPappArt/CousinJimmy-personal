using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanBodyPartScript : MonoBehaviour
{
    public bool isEnemyHead;
    [HideInInspector] public HumanScript HumanParentScript;

    private const int forHead = 1;

    /// <summary>
    /// A hit. Heads are so big here that a bullet often ends in one by luck, so whoever shoots
    /// says if it is a headshot. That hurts as much as one more bullet.
    /// </summary>
    public void OnHumanDeath(Vector3 hitVector, int damage = 1, bool isHeadshot = false)
    {
        if (HumanParentScript != null && !HumanParentScript.IsDead)
        {
            if (isHeadshot)
            {
                ++JobStats.Headshots;
                HumanParentScript.HitInTheHead = true;
                damage += forHead;
                GameUiManager.Instance.InitHeadshotText(transform.position);
            }

            if (!HumanParentScript.TakeHit(damage))
                return;

            HumanParentScript.OnDeath();
        }

        GetComponent<Rigidbody>().AddForce(hitVector * 50f, ForceMode.Impulse);
    }
}
