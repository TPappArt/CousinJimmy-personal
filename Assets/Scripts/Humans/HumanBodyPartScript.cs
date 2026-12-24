using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanBodyPartScript : MonoBehaviour
{
    public bool isEnemyHead;
    [HideInInspector] public HumanScript HumanParentScript;

    public void OnHumanDeath(Vector3 hitVector)
    {
        //Debug.LogError(transform.name);
        HumanParentScript?.OnDeath();

        GetComponent<Rigidbody>().AddForce(hitVector * 50f, ForceMode.Impulse);

        if (isEnemyHead)
        {
            GameUiManager.Instance.InitHeadshotText(transform.position);
            isEnemyHead = false;
        }
    }
}
