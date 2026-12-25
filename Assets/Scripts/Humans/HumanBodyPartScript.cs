using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanBodyPartScript : MonoBehaviour
{
    public bool isEnemyHead;
    [HideInInspector] public HumanScript HumanParentScript;

    /// <summary>A hit. Only a boss, or Jimmy with an iron flask, survives one.</summary>
    public void OnHumanDeath(Vector3 hitVector, int damage = 1)
    {
        if (HumanParentScript != null && !HumanParentScript.IsDead)
        {
            if (!HumanParentScript.TakeHit(damage))
                return;

            if (isEnemyHead)
            {
                ++JobStats.Headshots;
                Blueprints.Earn(Blueprints.ForHeadshot);
            }

            HumanParentScript.OnDeath();
        }

        GetComponent<Rigidbody>().AddForce(hitVector * 50f, ForceMode.Impulse);

        if (isEnemyHead)
        {
            GameUiManager.Instance.InitHeadshotText(transform.position);
            isEnemyHead = false;
        }
    }
}
