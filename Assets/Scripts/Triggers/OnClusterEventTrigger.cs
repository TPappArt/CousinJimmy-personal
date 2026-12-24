using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnClusterEventTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            GameManager.Instance.OnClusterTriggerEnter();
            gameObject.SetActive(false);
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, GetComponent<BoxCollider>().size);
    }
#endif
}
